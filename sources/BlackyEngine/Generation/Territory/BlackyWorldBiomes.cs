namespace GodotEcsArch.sources.BlackyEngine.Generation.Territory;

using GodotEcsArch.sources.BlackyEngine.Core;
using GodotEcsArch.sources.BlackyEngine.Generation.Procedural;
using GodotEcsArch.sources.BlackyEngine.Services.Paint;
using GodotEcsArch.sources.WindowsDataBase.Biomas;
using GodotEcsArch.sources.WindowsDataBase.WorldGameProfile;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodotEcsArch.sources.BlackyEngine.Generation.Territory;

public partial class BlackyWorldBiomes
{
    private readonly BlackyWorldConfig worldConfig;
    private readonly BlackyWorldSeed worldSeed;
    private readonly BlackyWorldHeight heightMapWorld;
    private readonly TemplateWorldProfileData template;

    private const int LevelCount = 5;
    private const ushort NoBiome = ushort.MaxValue;
    private const byte NoLevel = 255;
    private const long CdfSamples = 1_000_000;
    private const int MinLevelSamples = 200;
    private const int ParallelRowsThreshold = 20_000;
    private const int ParallelCellsThreshold = 4_096;

    private readonly List<BiomaData> biomes = new();
    private readonly int[][] levelBiomeIdx = new int[LevelCount][];
    private readonly float[][] levelWeights = new float[LevelCount][];
    private readonly bool[] isWaterBiome;
    private readonly List<string> warnings = new();
    private long globalMinBiomeId = long.MaxValue;

    private readonly object sync = new();
    private readonly object heightLock = new();
    private volatile bool prepared;

    private PerlinNoise noise;
    private PerlinNoise decorationNoise;
    private float decorationFrequency = 0.15f;
    private int decorationGridStep = 3;
    private float decorationThreshold = 0.45f;

    private int minHeightDistDecorations = 4;
    private int minHeightDistResources = 4;

    private PerlinNoise resourceNoise;          // Generador Perlin 2D para las zonas/manchas de recursos (bosques, etc.)
    private int resourceSeed;                   // Semilla derivada de "resources" para que el patrón sea reproducible pero distinto a biomas/decoraciones
    private float resourceFrequency = 0.02f;   // 0.02 Ciclos por tile (~66 tiles por ciclo): más bajo = manchas de bosque más grandes y continuas
    private int resourceGridStep = 3;           // Evalúa el ruido cada 3 tiles e interpola: buen rendimiento sin perder forma de mancha
    private float resourceThreshold = 0.12f;    // 0.5 Umbral (0..1, centrado ~0.5): bajarlo a ~0.40-0.45 hace que el bosque ocupe mucha más superficie
    private float resourceDensity = 1f;         // Densidad dentro de la zona (0..1): 1f = sin raleo extra aquí; la probabilidad final la dicta cada bioma
    

    private float[][] levelCuts;
    private float biomeFrequency = 0.004f;
    private int noiseGridStep = 4;
    private int transitionWidth = 4;
    private int heightTransitionWidth = 2;
    private readonly Dictionary<int, (int dx, int dy, int d2)[]> ringOffsetsCache = new();

    public float BiomeFrequency { get => biomeFrequency; set { biomeFrequency = value; prepared = false; } }
    public int NoiseGridStep { get => noiseGridStep; set { noiseGridStep = Math.Clamp(value, 1, 16); prepared = false; } }
    public float DecorationFrequency { get => decorationFrequency; set => decorationFrequency = Math.Max(0.0001f, value); }
    public int DecorationGridStep { get => decorationGridStep; set => decorationGridStep = Math.Clamp(value, 1, 16); }
    public float DecorationThreshold { get => decorationThreshold; set => decorationThreshold = Math.Clamp(value, -1f, 1f); }
    public float ResourceFrequency { get => resourceFrequency; set => resourceFrequency = Math.Max(0.0001f, value); }
    public int ResourceGridStep { get => resourceGridStep; set => resourceGridStep = Math.Clamp(value, 1, 16); }
    public float ResourceThreshold { get => resourceThreshold; set => resourceThreshold = Math.Clamp(value, 0f, 1f); }
    public float ResourceDensity { get => resourceDensity; set => resourceDensity = Math.Clamp(value, 0f, 1f); }
    public bool HeightReadsAreThreadSafe { get; set; } = false;
    public int TransitionWidth { get => transitionWidth; set => transitionWidth = Math.Clamp(value, 0, 16); }
    public int HeightTransitionWidth { get => heightTransitionWidth; set => heightTransitionWidth = Math.Clamp(value, 0, 16); }
    public bool DebugYAxisUp { get; set; } = true;
    public IReadOnlyList<string> Warnings => warnings;

    public int MinX => -(worldConfig.MapSize.X / 2);
    public int MinY => -(worldConfig.MapSize.Y / 2);
    public int MaxX => MinX + worldConfig.MapSize.X - 1;
    public int MaxY => MinY + worldConfig.MapSize.Y - 1;

    public BlackyWorldBiomes(BlackyWorldConfig worldConfig, BlackyWorldSeed worldSeed, BlackyWorldHeight heightMapWorld, TemplateWorldProfileData template)
    {
        this.worldConfig = worldConfig;
        this.worldSeed = worldSeed;
        this.heightMapWorld = heightMapWorld;
        this.template = template ?? throw new ArgumentNullException(nameof(template));

        BuildLevelRules();
        InitializeResourceStrategies();

        isWaterBiome = new bool[biomes.Count];
        foreach (int b in levelBiomeIdx[0]) isWaterBiome[b] = true;

        globalMinBiomeId = long.MaxValue;
        foreach (var b in biomes)
            if (b.id < globalMinBiomeId) globalMinBiomeId = b.id;
    }

    public void RefreshFromGeography() => prepared = false;

    public BiomaData GetBiome(int worldX, int worldY)
    {
        if (!InsideWorld(worldX, worldY)) return null;
        EnsurePrepared();

        byte level;
        if (HeightReadsAreThreadSafe) level = ReadLevel(worldX, worldY);
        else lock (heightLock) level = ReadLevel(worldX, worldY);

        return biomes[BiomeFromNoise(NoiseAt(worldX, worldY, noiseGridStep), level)];
    }

    public BiomeCell GetCell(int worldX, int worldY) => GenerateRegion(worldX, worldY, 1, 1)[worldX, worldY];

    public BiomeRegion GenerateRegion(int minX, int minY, int width, int height)
        => GenerateRegionCore(minX, minY, width, height, parallel: true);

    private BiomeRegion GenerateRegionCore(int minX, int minY, int width, int height, bool parallel)
    {
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width), "El tamaño de la región debe ser positivo.");
        EnsurePrepared();

        int tw = transitionWidth, hw = heightTransitionWidth;
        int g = noiseGridStep;
        int m = Math.Max(tw, hw);
        int ew = width + 2 * m, eh = height + 2 * m;
        int ex0 = minX - m, ey0 = minY - m;

        float decThreshold = decorationThreshold;
        float resThreshold = resourceThreshold;
        float resDensity = resourceDensity;
        int resSeed = resourceSeed;

        byte[] levels = new byte[(long)ew * eh];
        FillLevels(levels, ex0, ey0, ew, eh, parallel);

        float[] noiseBlock = ComputeNoiseBlock(ex0, ey0, ew, eh, g, parallel);
        float[] decorationBlock = ComputeNoiseBlock(ex0, ey0, ew, eh, decorationGridStep, parallel, DecorationNodeNoise);
        float[] resourceBlock = ComputeNoiseBlock(ex0, ey0, ew, eh, resourceGridStep, parallel, ResourceNodeNoise);
        ushort[] ids = new ushort[(long)ew * eh];

        RunRows(eh, ew, ey =>
        {
            long row = (long)ey * ew;
            for (int ex = 0; ex < ew; ex++)
            {
                byte lv = levels[row + ex];
                ids[row + ex] = lv == NoLevel ? NoBiome : BiomeFromNoise(noiseBlock[row + ex], lv);
            }
        }, parallel, ParallelRowsThreshold);

        int[] idSat = tw > 0 ? BuildChangeSat(ids, ew, eh, NoBiome) : null;
        int[] lvSat = hw > 0 ? BuildChangeSat(levels, ew, eh, NoLevel) : null;

        var region = new BiomeRegion(minX, minY, width, height);
        var offsets = GetRingOffsets(tw);
        var heightOffsets = GetRingOffsets(hw);

        Action<int> doCells = y =>
        {
            for (int x = 0; x < width; x++)
            {
                long center = (long)(y + m) * ew + (x + m);
                ushort id = ids[center];
                if (id == NoBiome) continue;

                var bioma = biomes[id];
                var cell = new BiomeCell
                {
                    Bioma = bioma,
                    IdTerreno = bioma.idTerreno,
                    HeightLevel = levels[center]
                };

                bool maybeBiome = tw > 0 && WindowChanges(idSat, ew, x + m, y + m, tw) != 0;
                bool maybeHeight = hw > 0 && WindowChanges(lvSat, ew, x + m, y + m, hw) != 0;

                if (maybeBiome)
                {
                    byte ownLevel = cell.HeightLevel;
                    long ownSurface = bioma.idSuperficie;
                    long ownId = bioma.id;

                    int bestBiome = -1;
                    long bestD2 = long.MaxValue;
                    long bestPriority = long.MaxValue;
                    long bestOtherId = long.MaxValue;

                    for (int k = 0; k < offsets.Length; k++)
                    {
                        long neighbor = center + (long)offsets[k].dy * ew + offsets[k].dx;
                        ushort other = ids[neighbor];
                        if (other == NoBiome || other == id) continue;
                        if (levels[neighbor] != ownLevel) continue;

                        long otherSurface = biomes[other].idSuperficie;
                        if (otherSurface == ownSurface) continue;

                        long otherId = biomes[other].id;
                        long priority = ownId < otherId ? ownId : otherId;
                        long d2 = offsets[k].d2;

                        if (priority < bestPriority
                            || (priority == bestPriority && (d2 < bestD2 || (d2 == bestD2 && otherId < bestOtherId))))
                        {
                            bestPriority = priority;
                            bestBiome = other;
                            bestD2 = d2;
                            bestOtherId = otherId;
                        }

                        if (bestPriority == globalMinBiomeId && bestD2 == 1) break;
                    }

                    if (bestBiome >= 0)
                    {
                        var partner = biomes[bestBiome];
                        var owner = ownId <= partner.id ? bioma : partner;

                        cell.SurfaceBioma = owner;
                        cell.IdSuperficie = owner.idSuperficie;
                        cell.TransitionBioma = partner;
                        cell.TransitionDistance = (byte)Math.Ceiling(Math.Sqrt(bestD2));
                    }
                }

                if (maybeHeight)
                {
                    for (int k = 0; k < heightOffsets.Length; k++)
                    {
                        byte other = levels[center + (long)heightOffsets[k].dy * ew + heightOffsets[k].dx];
                        if (other != NoLevel && other != cell.HeightLevel)
                        {
                            cell.HeightNeighborLevel = other;
                            cell.HeightTransitionDistance = (byte)Math.Ceiling(Math.Sqrt(heightOffsets[k].d2));

                            long neighbor = center + (long)heightOffsets[k].dy * ew + heightOffsets[k].dx;
                            ushort neighborBiomeId = ids[neighbor];

                            cell.HeightLowerTerrainId = other < cell.HeightLevel
                                ? biomes[neighborBiomeId].idTerreno
                                : cell.IdTerreno;
                            break;
                        }
                    }
                }

                int worldX = minX + x;
                int worldY = minY + y;
                if (worldX == MinX || worldX == MaxX || worldY == MinY || worldY == MaxY)
                    cell.BorderType |= BiomeCellBorderType.Map;
                if (cell.IsTransition)
                    cell.BorderType |= BiomeCellBorderType.Biome;
                if (cell.IsHeightTransition && cell.HeightTransitionDistance == 1)
                    cell.BorderType |= BiomeCellBorderType.Height;

                bool biomeTransitionEdge = cell.IsTransition
                                           && (cell.TransitionDistance <= 1 || cell.TransitionDistance >= tw);

                bool heightBlockedDec = cell.IsHeightTransition && cell.HeightTransitionDistance <= minHeightDistDecorations;
                bool heightBlockedRes = cell.IsHeightTransition && cell.HeightTransitionDistance <= minHeightDistResources;

                bool interiorDec = !cell.IsMapBorder && !biomeTransitionEdge && !heightBlockedDec;
                bool interiorRes = !cell.IsMapBorder && !biomeTransitionEdge && !heightBlockedRes;

                if (interiorDec && HasDecorationCandidates(bioma) && decorationBlock[center] > decThreshold)
                    cell.HasDecoration = true;

                if (interiorRes && TryEvaluateResource(worldX, worldY, cell.HeightLevel, resourceBlock[center], resThreshold, resDensity, resSeed, out var resType))
                {
                    cell.HasResource = true;
                    cell.ResourceType = resType;
                }

                region.Cells[(long)y * width + x] = cell;
            }
        };

        if (parallel && (long)width * height >= ParallelCellsThreshold) Parallel.For(0, height, doCells);
        else for (int y = 0; y < height; y++) doCells(y);

        return region;
    }

    public BiomeRegion GenerateChunk(int chunkX, int chunkY, int chunkSize)
    {
        if (chunkSize <= 0) throw new ArgumentOutOfRangeException(nameof(chunkSize));
        return GenerateRegionCore(chunkX * chunkSize, chunkY * chunkSize, chunkSize, chunkSize, parallel: true);
    }

    public BiomeRegion GenerateChunkSerial(int chunkX, int chunkY, int chunkSize)
    {
        if (chunkSize <= 0) throw new ArgumentOutOfRangeException(nameof(chunkSize));
        EnsurePrepared();
        return GenerateRegionCore(chunkX * chunkSize, chunkY * chunkSize, chunkSize, chunkSize, parallel: false);
    }

    public void GetChunkRange(int chunkSize, out int minChunkX, out int maxChunkX, out int minChunkY, out int maxChunkY)
    {
        if (chunkSize <= 0) throw new ArgumentOutOfRangeException(nameof(chunkSize));
        minChunkX = FloorDiv(MinX, chunkSize); maxChunkX = FloorDiv(MaxX, chunkSize);
        minChunkY = FloorDiv(MinY, chunkSize); maxChunkY = FloorDiv(MaxY, chunkSize);
    }

    public IEnumerable<(int chunkX, int chunkY, BiomeRegion region)> EnumerateChunks(int chunkSize)
    {
        GetChunkRange(chunkSize, out int minCx, out int maxCx, out int minCy, out int maxCy);
        for (int cy = minCy; cy <= maxCy; cy++)
            for (int cx = minCx; cx <= maxCx; cx++)
                yield return (cx, cy, GenerateChunk(cx, cy, chunkSize));
    }

    public void ForEachChunkParallel(int chunkSize, Action<int, int, BiomeRegion> onChunk,
        int maxDegreeOfParallelism = -1, CancellationToken cancellationToken = default)
    {
        if (chunkSize <= 0) throw new ArgumentOutOfRangeException(nameof(chunkSize));
        if (onChunk == null) throw new ArgumentNullException(nameof(onChunk));

        GetChunkRange(chunkSize, out int minCx, out int maxCx, out int minCy, out int maxCy);
        EnsurePrepared();

        int cw = maxCx - minCx + 1, ch = maxCy - minCy + 1;
        long totalChunks = (long)cw * ch;

        var options = new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism, CancellationToken = cancellationToken };
        Parallel.For(0L, totalChunks, options, i =>
        {
            int cx = minCx + (int)(i % cw);
            int cy = minCy + (int)(i / cw);
            var region = GenerateRegionCore(cx * chunkSize, cy * chunkSize, chunkSize, chunkSize, parallel: false);
            onChunk(cx, cy, region);
        });
    }
}