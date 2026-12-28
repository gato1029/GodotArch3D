using GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase;

namespace GodotEcsArch.sources.BlackyEngine.Generation.Territory;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodotEcsArch.sources.WindowsDataBase.Biomas;
using GodotEcsArch.sources.WindowsDataBase.WorldGameProfile;

public partial class BlackyWorldBiomes
{
    private readonly Dictionary<ResourceSourceType, Func<int, int, byte, float, float, float, int, bool>> resourceEvaluators = new();

    private void InitializeResourceStrategies()
    {
        resourceEvaluators.Clear();

        // 0. Arbol: comportamiento original (mancha de ruido + raleo por densidad)
        resourceEvaluators[ResourceSourceType.Arbol] = (wx, wy, level, noiseVal, threshold, density, seed) =>
            noiseVal > threshold && Hash01(wx, wy, seed) < density;

        // 1. MinaOro: conservado por compatibilidad, desactivado por defecto mientras no se use
        resourceEvaluators[ResourceSourceType.MinaOro] = (wx, wy, level, noiseVal, threshold, density, seed) =>
            false;

        // 2. Piedras: grupos concentrados en celdas agrupadas (cuadrícula de 2x2)
        resourceEvaluators[ResourceSourceType.Piedras] = (wx, wy, level, noiseVal, threshold, density, seed) =>
        {
            float stoneThreshold = Math.Clamp(threshold + 0.04f, 0f, 0.99f);
            if (noiseVal <= stoneThreshold) return false;
            int clusterX = FloorDiv(wx, 2);
            int clusterY = FloorDiv(wy, 2);
            return Hash01(clusterX, clusterY, seed ^ unchecked((int)0x517CC1B7)) < Math.Clamp(density * 0.75f, 0f, 1f);
        };

        // 3. Yacimiento_Mineral: vetas puntuales más exigentes en umbral y favorecidas en alturas >= 1
        resourceEvaluators[ResourceSourceType.Yacimiento_Mineral] = (wx, wy, level, noiseVal, threshold, density, seed) =>
        {
            float oreThreshold = Math.Clamp(threshold + 0.12f, 0f, 0.99f);
            if (noiseVal <= oreThreshold) return false;

            float heightFactor = level >= 2 ? 1.2f : (level == 1 ? 1.0f : 0.4f);
            int veinX = FloorDiv(wx, 3);
            int veinY = FloorDiv(wy, 3);
            float chance = Math.Clamp(density * 0.25f * heightFactor, 0f, 1f);
            return Hash01(veinX, veinY, seed ^ unchecked((int)0x27D4EB2F)) < chance;
        };

        // 4. Yacimiento_MateriaPrima: pozos de arcilla/yeso en manchas de tamaño medio (celdas 3x3)
        resourceEvaluators[ResourceSourceType.Yacimiento_MateriaPrima] = (wx, wy, level, noiseVal, threshold, density, seed) =>
        {
            float rawThreshold = Math.Clamp(threshold + 0.06f, 0f, 0.99f);
            if (noiseVal <= rawThreshold) return false;

            int patchX = FloorDiv(wx, 3);
            int patchY = FloorDiv(wy, 3);
            float chance = Math.Clamp(density * 0.40f, 0f, 1f);
            return Hash01(patchX, patchY, seed ^ unchecked((int)0x165667B1)) < chance;
        };

        // 5. FuenteAgua: puntos de agua localizados, preferentemente en cotas bajas (0..1)
        resourceEvaluators[ResourceSourceType.FuenteAgua] = (wx, wy, level, noiseVal, threshold, density, seed) =>
        {
            if (level > 1) return false;
            float waterThreshold = Math.Clamp(threshold + 0.08f, 0f, 0.99f);
            if (noiseVal <= waterThreshold) return false;

            int cellX = FloorDiv(wx, 5);
            int cellY = FloorDiv(wy, 5);
            float chance = Math.Clamp(density * 0.18f, 0f, 1f);
            return Hash01(cellX, cellY, seed ^ unchecked((int)0x85EBCA6B)) < chance;
        };
    }



    private bool TryEvaluateResource(
        int worldX,
        int worldY,
        byte heightLevel,
        float noiseVal,
        float threshold,
        float density,
        int seed,
        out ResourceSourceType matchedType)
    {
        // Orden de prioridad: primero tipos específicos/escasos, luego cúmulos/árboles, y al final legacy/fallback
        ResourceSourceType[] evaluationOrder =
        {
            ResourceSourceType.FuenteAgua,
            ResourceSourceType.Yacimiento_Mineral,
            ResourceSourceType.Yacimiento_MateriaPrima,
            ResourceSourceType.Piedras,
            ResourceSourceType.Arbol,
            ResourceSourceType.MinaOro
        };

        for (int i = 0; i < evaluationOrder.Length; i++)
        {
            var type = evaluationOrder[i];
            if (resourceEvaluators.TryGetValue(type, out var eval)
                && eval(worldX, worldY, heightLevel, noiseVal, threshold, density, seed))
            {
                matchedType = type;
                return true;
            }
        }

        matchedType = default;
        return false;
    }
    public void RegisterResourceEvaluator(ResourceSourceType type, Func<int, int, byte, float, float, float, int, bool> evaluator)
    {
        resourceEvaluators[type] = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
    }
    private static bool SameBiome(BiomaData a, BiomaData b) => ReferenceEquals(a, b) || a.id == b.id;
    private static string BiomeLabel(BiomaData b) => $"bioma #{b.id} (terreno {b.idTerreno}, superficie {b.idSuperficie})";

    private void BuildLevelRules()
    {
        var rules = template.reglasBiomas ?? new List<BiomePlacementRuleData>();
        int reachable = new ConfiguracionGeograficaData(template.perfilGeografico).AlturaMaxima;

        var valid = new bool[rules.Count];
        for (int i = 0; i < rules.Count; i++)
        {
            var r = rules[i];
            if (r == null || r.bioma == null) { warnings.Add($"Regla #{i}: sin bioma, se ignora."); continue; }
            if (r.peso <= 0f) { warnings.Add($"Regla #{i}: peso {r.peso} <= 0, se ignora."); continue; }
            if (r.alturaMinima > r.alturaMaxima) { warnings.Add($"Regla #{i}: alturaMinima {r.alturaMinima} > alturaMaxima {r.alturaMaxima}, se ignora."); continue; }
            valid[i] = true;
        }

        for (int level = 0; level < LevelCount; level++)
        {
            var entries = new List<(int biome, float weight)>();
            for (int i = 0; i < rules.Count; i++)
            {
                if (!valid[i]) continue;
                var r = rules[i];
                if (level < r.alturaMinima || level > r.alturaMaxima) continue;

                int b = GetBiomeIndex(r.bioma);
                int existing = entries.FindIndex(e => e.biome == b);
                if (existing >= 0) entries[existing] = (b, entries[existing].weight + r.peso);
                else entries.Add((b, r.peso));
            }

            if (entries.Count == 0)
            {
                if (level == 0)
                    throw new InvalidOperationException("El template no tiene ninguna regla válida para la altura 0. Siempre debe existir una.");

                levelBiomeIdx[level] = levelBiomeIdx[level - 1];
                levelWeights[level] = levelWeights[level - 1];
                if (level <= reachable)
                    warnings.Add($"Nivel {level}: ninguna regla lo cubre; se usan las reglas del nivel {level - 1}.");
                continue;
            }

            float sum = 0f;
            foreach (var e in entries) sum += e.weight;

            levelBiomeIdx[level] = new int[entries.Count];
            levelWeights[level] = new float[entries.Count];
            for (int k = 0; k < entries.Count; k++)
            {
                levelBiomeIdx[level][k] = entries[k].biome;
                levelWeights[level][k] = entries[k].weight / sum;
            }
        }
    }

    private static bool HasDecorationCandidates(BiomaData bioma)
    {
        var entries = bioma.idDecoraciones;
        if (entries == null) return false;
        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            if (entry != null && entry.idDecoracion > 0 && entry.Probability > 0f)
                return true;
        }
        return false;
    }

    private int GetBiomeIndex(BiomaData bioma)
    {
        for (int i = 0; i < biomes.Count; i++)
            if (SameBiome(biomes[i], bioma)) return i;
        biomes.Add(bioma);
        return biomes.Count - 1;
    }

    private static void RunRows(int rows, int cols, Action<int> body, bool parallel, int threshold)
    {
        if (parallel && (long)rows * cols >= threshold) Parallel.For(0, rows, body);
        else for (int y = 0; y < rows; y++) body(y);
    }

    private void FillLevels(byte[] levels, int ex0, int ey0, int ew, int eh, bool parallel)
    {
        Action<int> row = ey =>
        {
            int wy = ey0 + ey;
            long o = (long)ey * ew;
            for (int ex = 0; ex < ew; ex++)
            {
                int wx = ex0 + ex;
                levels[o + ex] = InsideWorld(wx, wy) ? ReadLevel(wx, wy) : NoLevel;
            }
        };

        if (HeightReadsAreThreadSafe) RunRows(eh, ew, row, parallel, ParallelRowsThreshold);
        else lock (heightLock) for (int ey = 0; ey < eh; ey++) row(ey);
    }

    private float NodeNoise(int worldX, int worldY) => noise.Fbm(worldX * biomeFrequency, worldY * biomeFrequency, 3);
    private float DecorationNodeNoise(int worldX, int worldY) => decorationNoise.Fbm(worldX * decorationFrequency, worldY * decorationFrequency, 2);
    private float ResourceNodeNoise(int worldX, int worldY) => resourceNoise.Fbm(worldX * resourceFrequency, worldY * resourceFrequency, 2);

    private static float Hash01(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663) ^ (uint)(seed * 83492791);
            h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }

    private float NoiseAt(int worldX, int worldY, int g)
    {
        if (g <= 1) return NodeNoise(worldX, worldY);
        int gx = FloorDiv(worldX, g), gy = FloorDiv(worldY, g);
        float fx = (worldX - gx * g) / (float)g;
        float fy = (worldY - gy * g) / (float)g;

        float a = NodeNoise(gx * g, gy * g);
        float b = NodeNoise((gx + 1) * g, gy * g);
        float c = NodeNoise(gx * g, (gy + 1) * g);
        float d = NodeNoise((gx + 1) * g, (gy + 1) * g);

        float top = a + (b - a) * fx;
        float bot = c + (d - c) * fx;
        return top + (bot - top) * fy;
    }

    private float[] ComputeNoiseBlock(int ex0, int ey0, int ew, int eh, int g, bool parallel, Func<int, int, float> nodeNoise = null)
    {
        nodeNoise ??= NodeNoise;
        float[] block = new float[(long)ew * eh];

        if (g <= 1)
        {
            RunRows(eh, ew, ey =>
            {
                int wy = ey0 + ey;
                long o = (long)ey * ew;
                for (int ex = 0; ex < ew; ex++) block[o + ex] = nodeNoise(ex0 + ex, wy);
            }, parallel, ParallelRowsThreshold);
            return block;
        }

        int gx0 = FloorDiv(ex0, g), gx1 = FloorDiv(ex0 + ew - 1, g) + 1;
        int gy0 = FloorDiv(ey0, g), gy1 = FloorDiv(ey0 + eh - 1, g) + 1;
        int gw = gx1 - gx0 + 1, gh = gy1 - gy0 + 1;

        float[] nodes = new float[(long)gw * gh];
        RunRows(gh, gw, j =>
        {
            int ny = (gy0 + j) * g;
            long o = (long)j * gw;
            for (int i = 0; i < gw; i++) nodes[o + i] = nodeNoise((gx0 + i) * g, ny);
        }, parallel, ParallelRowsThreshold / 4);

        int[] colNode = new int[ew];
        float[] colFrac = new float[ew];
        for (int ex = 0; ex < ew; ex++)
        {
            int wx = ex0 + ex;
            int gx = FloorDiv(wx, g);
            colNode[ex] = gx - gx0;
            colFrac[ex] = (wx - gx * g) / (float)g;
        }

        RunRows(eh, ew, ey =>
        {
            int wy = ey0 + ey;
            int gy = FloorDiv(wy, g);
            float fy = (wy - gy * g) / (float)g;

            long n0 = (long)(gy - gy0) * gw, n1 = n0 + gw;
            long o = (long)ey * ew;

            for (int ex = 0; ex < ew; ex++)
            {
                int i = colNode[ex];
                float fx = colFrac[ex];
                float a = nodes[n0 + i], b = nodes[n0 + i + 1], c = nodes[n1 + i], d = nodes[n1 + i + 1];
                float top = a + (b - a) * fx;
                float bot = c + (d - c) * fx;
                block[o + ex] = top + (bot - top) * fy;
            }
        }, parallel, ParallelRowsThreshold);

        return block;
    }

    private void EnsurePrepared()
    {
        if (prepared) return;

        lock (sync)
        {
            if (prepared) return;
            if (biomeFrequency <= 0f) throw new InvalidOperationException("BiomeFrequency debe ser mayor que 0");

            noise = new PerlinNoise(worldSeed.GetRng("biomes").Next());
            decorationNoise = new PerlinNoise(worldSeed.GetRng("decorations").Next());
            resourceSeed = worldSeed.GetRng("resources").Next();
            resourceNoise = new PerlinNoise(resourceSeed);
            int g = noiseGridStep;

            var size = worldConfig.MapSize;
            int w = size.X, h = size.Y;
            int minX = MinX, minY = MinY;
            long total = (long)w * h;
            int s = Math.Max(1, (int)Math.Ceiling(Math.Sqrt((double)total / CdfSamples)));
            int sw = (w + s - 1) / s, sh = (h + s - 1) / s;

            byte[] sampleLevel = new byte[(long)sw * sh];
            Action<int> readRow = j =>
            {
                for (int i = 0; i < sw; i++)
                    sampleLevel[j * sw + i] = ReadLevel(minX + i * s, minY + j * s);
            };
            if (HeightReadsAreThreadSafe) Parallel.For(0, sh, readRow);
            else lock (heightLock) for (int j = 0; j < sh; j++) readRow(j);

            float[] sample = new float[(long)sw * sh];
            Parallel.For(0, sh, j =>
            {
                for (int i = 0; i < sw; i++)
                    sample[j * sw + i] = NoiseAt(minX + i * s, minY + j * s, g);
            });

            var perLevel = new float[LevelCount][];
            for (int level = 0; level < LevelCount; level++)
            {
                int count = 0;
                foreach (byte lv in sampleLevel) if (lv == level) count++;

                var arr = new float[count];
                int k = 0;
                for (int i = 0; i < sample.Length; i++) if (sampleLevel[i] == level) arr[k++] = sample[i];
                Array.Sort(arr);
                perLevel[level] = arr;
            }
            Array.Sort(sample);

            var cuts = new float[LevelCount][];
            for (int level = 0; level < LevelCount; level++)
            {
                float[] src = perLevel[level].Length >= MinLevelSamples ? perLevel[level] : sample;
                float[] wts = levelWeights[level];

                cuts[level] = new float[wts.Length - 1];
                float cum = 0f;
                for (int k = 0; k < wts.Length - 1; k++)
                {
                    cum += wts[k];
                    cuts[level][k] = src[Math.Min(src.Length - 1, (int)(cum * src.Length))];
                }
            }

            levelCuts = cuts;
            prepared = true;
        }
    }

    private ushort BiomeFromNoise(float v, int level)
    {
        float[] cuts = levelCuts[level];
        int r = 0;
        while (r < cuts.Length && v >= cuts[r]) r++;
        return (ushort)levelBiomeIdx[level][r];
    }

    private bool InsideWorld(int x, int y) => x >= MinX && x <= MaxX && y >= MinY && y <= MaxY;

    private byte ReadLevel(int x, int y)
    {
        int v = (int)heightMapWorld.GetTopHeight(x, y);
        return (byte)Math.Clamp(v, 0, LevelCount - 1);
    }

    private static int[] BuildChangeSat<T>(T[] a, int ew, int eh, T noValue) where T : struct, IEquatable<T>
    {
        int S = ew + 1;
        int[] sat = new int[(long)S * (eh + 1)];

        for (int y = 0; y < eh; y++)
        {
            int rowSum = 0;
            long row = (long)y * ew;
            for (int x = 0; x < ew; x++)
            {
                T v = a[row + x];
                bool change = v.Equals(noValue)
                    || (x + 1 < ew && !v.Equals(a[row + x + 1]))
                    || (y + 1 < eh && !v.Equals(a[row + ew + x]));

                if (change) rowSum++;
                sat[(long)(y + 1) * S + (x + 1)] = sat[(long)y * S + (x + 1)] + rowSum;
            }
        }
        return sat;
    }

    private static int WindowChanges(int[] sat, int ew, int cx, int cy, int r)
    {
        int S = ew + 1;
        int x0 = cx - r, x1 = cx + r + 1, y0 = cy - r, y1 = cy + r + 1;
        return sat[(long)y1 * S + x1] - sat[(long)y0 * S + x1] - sat[(long)y1 * S + x0] + sat[(long)y0 * S + x0];
    }

    private static int FloorDiv(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);

    private (int dx, int dy, int d2)[] GetRingOffsets(int m)
    {
        lock (ringOffsetsCache)
        {
            if (ringOffsetsCache.TryGetValue(m, out var cached)) return cached;

            var list = new List<(int dx, int dy, int d2)>();
            for (int dy = -m; dy <= m; dy++)
                for (int dx = -m; dx <= m; dx++)
                {
                    int d2 = dx * dx + dy * dy;
                    if (d2 > 0 && d2 <= m * m) list.Add((dx, dy, d2));
                }

            list.Sort((a, b) => a.d2 != b.d2 ? a.d2.CompareTo(b.d2) : a.dy != b.dy ? a.dy.CompareTo(b.dy) : a.dx.CompareTo(b.dx));
            var arr = list.ToArray();
            ringOffsetsCache[m] = arr;
            return arr;
        }
    }

    private sealed class PerlinNoise
    {
        private readonly int[] _p = new int[512];

        public PerlinNoise(int seed)
        {
            var rng = new Random(seed);
            int[] perm = new int[256];
            for (int i = 0; i < 256; i++) perm[i] = i;
            for (int i = 255; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (perm[i], perm[j]) = (perm[j], perm[i]);
            }
            for (int i = 0; i < 512; i++) _p[i] = perm[i & 255];
        }

        public float Fbm(float x, float y, int octaves = 4, float lacunarity = 2f, float gain = 0.5f)
        {
            float sum = 0f, amp = 1f, freq = 1f, norm = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += Perlin(x * freq, y * freq) * amp;
                norm += amp;
                amp *= gain;
                freq *= lacunarity;
            }
            return Math.Clamp((sum / norm / 0.7071f + 1f) * 0.5f, 0f, 1f);
        }

        private float Perlin(float x, float y)
        {
            int xi = (int)MathF.Floor(x) & 255;
            int yi = (int)MathF.Floor(y) & 255;
            float xf = x - MathF.Floor(x);
            float yf = y - MathF.Floor(y);
            float u = Fade(xf), v = Fade(yf);
            int aa = _p[_p[xi] + yi];
            int ab = _p[_p[xi] + yi + 1];
            int ba = _p[_p[xi + 1] + yi];
            int bb = _p[_p[xi + 1] + yi + 1];
            float x1 = Lerp(Grad(aa, xf, yf), Grad(ba, xf - 1, yf), u);
            float x2 = Lerp(Grad(ab, xf, yf - 1), Grad(bb, xf - 1, yf - 1), u);
            return Lerp(x1, x2, v);
        }

        private static float Fade(float t) => t * t * t * (t * (t * 6 - 15) + 10);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;

        private static float Grad(int hash, float x, float y)
        {
            switch (hash & 7)
            {
                case 0: return x + y;
                case 1: return -x + y;
                case 2: return x - y;
                case 3: return -x - y;
                case 4: return x;
                case 5: return -x;
                case 6: return y;
                default: return -y;
            }
        }
    }
}