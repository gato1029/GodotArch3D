namespace GodotEcsArch.sources.BlackyEngine.Generation.Territory;

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using GodotEcsArch.sources.WindowsDataBase.Biomas;

public partial class BlackyWorldBiomes
{
    public void ExportDebugPng(string path, int pixelsPerTile = 0, bool markTransitions = true, bool markHeightTransitions = true)
    {
        EnsurePrepared();

        var size = worldConfig.MapSize;
        int w = size.X, h = size.Y;
        int minX = MinX, minY = MinY;

        int maxSide = Math.Max(w, h);
        const int MaxImageSide = 8192;
        int scale = pixelsPerTile > 0 ? pixelsPerTile : Math.Max(1, 2048 / maxSide);
        scale = Math.Clamp(scale, 1, Math.Max(1, MaxImageSide / maxSide));
        int iw = w * scale, ih = h * scale;

        byte[] palette = new byte[256 * 3];
        int waterCount = 0, landCount = 0;
        var colors = new (byte r, byte g, byte b)[biomes.Count];
        for (int b = 0; b < biomes.Count; b++)
        {
            double hue, sat, val;
            if (isWaterBiome[b]) { hue = 0.56 + 0.05 * (waterCount % 3); sat = 0.65; val = 0.55 + 0.12 * (waterCount % 2); waterCount++; }
            else { hue = (landCount * 0.61803398875 + 0.08) % 1.0; sat = 0.50 + 0.25 * (landCount % 3) / 2.0; val = 0.78 - 0.14 * (landCount % 2); landCount++; }
            colors[b] = HsvToRgb(hue, sat, val);
        }

        for (int i = 0; i < 64; i++)
        {
            (byte r, byte g, byte b) c = colors.Length > 0 ? colors[i % colors.Length] : ((byte)0, (byte)0, (byte)0);
            palette[i * 3] = c.r; palette[i * 3 + 1] = c.g; palette[i * 3 + 2] = c.b;
            palette[(64 + i) * 3] = (byte)(c.r + (255 - c.r) * 55 / 100);
            palette[(64 + i) * 3 + 1] = (byte)(c.g + (255 - c.g) * 55 / 100);
            palette[(64 + i) * 3 + 2] = (byte)(c.b + (255 - c.b) * 55 / 100);
            palette[(128 + i) * 3] = (byte)(c.r * 40 / 100);
            palette[(128 + i) * 3 + 1] = (byte)(c.g * 40 / 100);
            palette[(128 + i) * 3 + 2] = (byte)(c.b * 40 / 100);
        }

        string dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        long[,] perLevel = new long[LevelCount, biomes.Count];
        long[] transitions = new long[biomes.Count];
        long[,] heightPairs = new long[LevelCount, LevelCount];
        long[] decorations = new long[biomes.Count];
        long[] resources = new long[biomes.Count];

        const int StripRows = 64;
        BiomeRegion strip = null;
        int stripStart = -1, stripRows = 0;
        byte[] cache = new byte[iw];
        int cachedTy = -1;

        var indexOf = new Dictionary<BiomaData, int>(ReferenceEqualityComparer.Instance);
        for (int i = 0; i < biomes.Count; i++) indexOf[biomes[i]] = i;

        BlackyDebugPng.WriteIndexed(path, iw, ih, palette, (py, row) =>
        {
            int ty = py / scale;
            if (ty != cachedTy)
            {
                int iy = DebugYAxisUp ? h - 1 - ty : ty;

                if (strip == null || iy < stripStart || iy >= stripStart + stripRows)
                {
                    stripStart = DebugYAxisUp ? Math.Max(0, iy - StripRows + 1) : iy;
                    stripRows = Math.Min(StripRows, h - stripStart);
                    strip = GenerateRegion(minX, minY + stripStart, w, stripRows);
                }

                int sy = iy - stripStart;
                for (int tx = 0; tx < w; tx++)
                {
                    var cell = strip.Cells[(long)sy * w + tx];
                    int b = indexOf[cell.Bioma];
                    bool trans = markTransitions && cell.IsTransition;
                    bool hTrans = markHeightTransitions && cell.IsHeightTransition;
                    byte idx = (byte)((b % 64) + (hTrans ? 128 : trans ? 64 : 0));
                    for (int k = 0; k < scale; k++) cache[tx * scale + k] = idx;

                    perLevel[cell.HeightLevel, b]++;
                    if (cell.IsHeightTransition) heightPairs[cell.HeightLevel, cell.HeightNeighborLevel]++;
                    if (cell.IsTransition) transitions[b]++;
                    if (cell.HasDecoration) decorations[b]++;
                    if (cell.HasResource) resources[b]++;
                }
                cachedTy = ty;
            }

            Buffer.BlockCopy(cache, 0, row, 1, iw);
        });

        var inv = System.Globalization.CultureInfo.InvariantCulture;
        using var sw = new StreamWriter(Path.ChangeExtension(path, ".leyenda.txt"), false, new UTF8Encoding(false));

        sw.WriteLine("# LEYENDA DE BIOMAS (debug)");
        sw.WriteLine($"# Perfil geográfico: {template.perfilGeografico}   Mundo: {w}x{h}   BiomeFrequency: {biomeFrequency.ToString(inv)}   NoiseGridStep: {noiseGridStep}   TransitionWidth: {transitionWidth}   HeightTransitionWidth: {heightTransitionWidth}");
        sw.WriteLine($"# Decoraciones: frecuencia {decorationFrequency.ToString(inv)}  umbral {decorationThreshold.ToString(inv)}   Recursos: frecuencia {resourceFrequency.ToString(inv)}  umbral {resourceThreshold.ToString(inv)}  densidad {resourceDensity.ToString(inv)}");
        foreach (string wmsg in warnings) sw.WriteLine("# AVISO: " + wmsg);
        sw.WriteLine("#");
        sw.WriteLine("# Por nivel de altura: bioma | color | esperado | obtenido");
        for (int level = 0; level < LevelCount; level++)
        {
            long levelTotal = 0;
            for (int b = 0; b < biomes.Count; b++) levelTotal += perLevel[level, b];
            if (levelTotal == 0) continue;

            sw.WriteLine($"Nivel {level}  ({levelTotal} celdas)");
            for (int k = 0; k < levelBiomeIdx[level].Length; k++)
            {
                int b = levelBiomeIdx[level][k];
                var c = colors[b];
                sw.WriteLine($"   {BiomeLabel(biomes[b])}  | #{c.r:X2}{c.g:X2}{c.b:X2}{(isWaterBiome[b] ? " (agua)" : "")} | esperado {levelWeights[level][k] * 100,5:0.0}% | obtenido {perLevel[level, b] * 100.0 / levelTotal,5:0.0}%");
            }
        }
    }

    public void ExportHeightTransitionDistanceTxt(
        string outputPath,
        bool dotForZero = true,
        bool includeLevelSummary = true,
        bool yAxisUp = true)
    {
        if (string.IsNullOrWhiteSpace(outputPath))
            throw new ArgumentException("La ruta de salida no puede estar vacía.", nameof(outputPath));

        EnsurePrepared();

        var size = worldConfig.MapSize;
        int w = size.X;
        int h = size.Y;
        int minX = MinX;
        int minY = MinY;

        string dir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        const int StripRows = 64;
        BiomeRegion strip = null;
        int stripStart = -1;
        int stripRows = 0;
        long[] distCounts = new long[17];

        var inv = System.Globalization.CultureInfo.InvariantCulture;
        using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false));

        writer.WriteLine("# HEIGHT TRANSITION DISTANCE (en tiles hasta cambio de nivel de altura)");
        writer.WriteLine($"# Mundo: {w}x{h} | X: {minX}..{MaxX} | Y: {minY}..{MaxY}");
        writer.WriteLine($"# HeightTransitionWidth: {heightTransitionWidth} | Orientación filas: {(yAxisUp ? "arriba = MaxY" : "arriba = MinY")}");
        writer.WriteLine();

        char[] lineBuffer = new char[w];

        for (int rowIdx = 0; rowIdx < h; rowIdx++)
        {
            int iy = yAxisUp ? (h - 1 - rowIdx) : rowIdx;
            int worldY = minY + iy;

            if (strip == null || iy < stripStart || iy >= stripStart + stripRows)
            {
                stripStart = yAxisUp ? Math.Max(0, iy - StripRows + 1) : iy;
                stripRows = Math.Min(StripRows, h - stripStart);
                strip = GenerateRegion(minX, minY + stripStart, w, stripRows);
            }

            int sy = iy - stripStart;
            for (int tx = 0; tx < w; tx++)
            {
                byte d = strip.Cells[(long)sy * w + tx].HeightTransitionDistance;
                if (d < distCounts.Length) distCounts[d]++;

                lineBuffer[tx] = d == 0
                    ? (dotForZero ? '.' : '0')
                    : d < 10 ? (char)('0' + d) : '+';
            }

            writer.WriteLine($"Y={worldY.ToString(inv),5}: {new string(lineBuffer)}");
        }

        if (includeLevelSummary)
        {
            long totalCells = (long)w * h;
            writer.WriteLine();
            writer.WriteLine("# RESUMEN DE CELDAS POR DISTANCIA:");
            for (int d = 0; d < distCounts.Length; d++)
            {
                if (distCounts[d] == 0 && d > heightTransitionWidth) continue;
                double pct = totalCells > 0 ? distCounts[d] * 100.0 / totalCells : 0.0;
                writer.WriteLine($"#   dist {d,2}: {distCounts[d],10} celdas ({pct.ToString("0.00", inv)}%)");
            }
        }
    }

    private static (byte r, byte g, byte b) HsvToRgb(double h, double s, double v)
    {
        double c = v * s, hp = h * 6.0, x = c * (1 - Math.Abs(hp % 2 - 1)), m = v - c;
        double r = 0, g = 0, b = 0;
        switch ((int)hp % 6)
        {
            case 0: r = c; g = x; break;
            case 1: r = x; g = c; break;
            case 2: g = c; b = x; break;
            case 3: g = x; b = c; break;
            case 4: r = x; b = c; break;
            default: r = c; b = x; break;
        }
        return ((byte)((r + m) * 255), (byte)((g + m) * 255), (byte)((b + m) * 255));
    }
}

internal static class BlackyDebugPng
{
    public static void WriteIndexed(string path, int width, int height, byte[] paletteRgb, Action<int, byte[]> fillRow)
    {
        using var compressed = new MemoryStream();
        using (var z = new ZLibStream(compressed, CompressionLevel.Fastest, leaveOpen: true))
        {
            byte[] row = new byte[width + 1];
            for (int y = 0; y < height; y++)
            {
                row[0] = 0;
                fillRow(y, row);
                z.Write(row, 0, row.Length);
            }
        }

        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        fs.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);

        byte[] ihdr = new byte[13];
        WriteBigEndian(ihdr, 0, width);
        WriteBigEndian(ihdr, 4, height);
        ihdr[8] = 8;
        ihdr[9] = 3;
        WriteChunk(fs, "IHDR", ihdr, ihdr.Length);
        WriteChunk(fs, "PLTE", paletteRgb, paletteRgb.Length);
        WriteChunk(fs, "IDAT", compressed.GetBuffer(), (int)compressed.Length);
        WriteChunk(fs, "IEND", Array.Empty<byte>(), 0);
    }

    private static void WriteBigEndian(byte[] buf, int offset, int value)
    {
        buf[offset] = (byte)(value >> 24);
        buf[offset + 1] = (byte)(value >> 16);
        buf[offset + 2] = (byte)(value >> 8);
        buf[offset + 3] = (byte)value;
    }

    private static void WriteChunk(Stream s, string type, byte[] data, int length)
    {
        byte[] head = new byte[8];
        WriteBigEndian(head, 0, length);
        for (int i = 0; i < 4; i++) head[4 + i] = (byte)type[i];
        s.Write(head, 0, 8);
        s.Write(data, 0, length);

        uint crc = 0xFFFFFFFFu;
        crc = Crc32Update(crc, head, 4, 4);
        crc = Crc32Update(crc, data, 0, length);
        crc ^= 0xFFFFFFFFu;

        byte[] tail = new byte[4];
        WriteBigEndian(tail, 0, unchecked((int)crc));
        s.Write(tail, 0, 4);
    }

    private static readonly uint[] CrcTable = BuildCrcTable();

    private static uint[] BuildCrcTable()
    {
        var t = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++)
                c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            t[n] = c;
        }
        return t;
    }

    private static uint Crc32Update(uint crc, byte[] buf, int offset, int len)
    {
        for (int i = 0; i < len; i++)
            crc = CrcTable[(crc ^ buf[offset + i]) & 0xFF] ^ (crc >> 8);
        return crc;
    }
}