using GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase;

namespace GodotEcsArch.sources.BlackyEngine.Generation.Territory;

using System;
using GodotEcsArch.sources.WindowsDataBase.Biomas;

[Flags]
public enum BiomeCellBorderType : byte
{
    None = 0,
    Height = 1 << 0,
    Map = 1 << 1,
    Biome = 1 << 2
}

/// <summary>Resultado de la capa de biomas para una celda (coordenadas de mundo).</summary>
public struct BiomeCell
{
    public BiomaData Bioma;
    public long IdTerreno;
    public long IdSuperficie;
    public BiomaData SurfaceBioma;
    public BiomaData TransitionBioma;
    public byte HeightLevel;
    public byte TransitionDistance;
    public byte HeightTransitionDistance;
    public byte HeightNeighborLevel;
    public long HeightLowerTerrainId;
    public BiomeCellBorderType BorderType;
    public bool HasDecoration;
    public bool HasResource;
    public ResourceSourceType? ResourceType;

    public bool IsMapBorder => (BorderType & BiomeCellBorderType.Map) != 0;
    public bool IsBiomeBorder => (BorderType & BiomeCellBorderType.Biome) != 0;
    public bool IsHeightBorder => (BorderType & BiomeCellBorderType.Height) != 0;
    public bool IsTransition => TransitionBioma != null;
    public bool IsHeightTransition => HeightTransitionDistance != 0;
    public bool HeightNeighborIsHigher => HeightTransitionDistance != 0 && HeightNeighborLevel > HeightLevel;
}

/// <summary>Bloque rectangular de celdas de bioma, indexable por coordenadas de MUNDO.</summary>
public sealed class BiomeRegion
{
    public int MinX { get; }
    public int MinY { get; }
    public int Width { get; }
    public int Height { get; }
    public BiomeCell[] Cells { get; }

    public BiomeRegion(int minX, int minY, int width, int height)
    {
        MinX = minX; MinY = minY; Width = width; Height = height;
        Cells = new BiomeCell[(long)width * height];
    }

    public bool Contains(int worldX, int worldY)
        => worldX >= MinX && worldX < MinX + Width && worldY >= MinY && worldY < MinY + Height;

    public BiomeCell this[int worldX, int worldY] => Cells[(long)(worldY - MinY) * Width + (worldX - MinX)];
}