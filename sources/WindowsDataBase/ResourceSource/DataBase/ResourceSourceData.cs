using GodotEcsArch.sources.utils;
using GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Building.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Character.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Materials;
using LiteDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase;
public enum ResourceType
{
    Recurso,   // Ej: oro, comida, energía
    Material    // Ej: lingote, tablón, ladrillo
}

public enum ResourceSourceType
{
    Arbol = 0,
    MinaOro = 1, // esto ya no lo usare por el momento pero lo dejamos para no romper nada
    Piedras = 2,
    Yacimiento_Mineral = 3, // ejemplo de piedra, minerales
    Yacimiento_MateriaPrima = 4, // ejemplo pozos de arcilla, poso de yeso
    FuenteAgua = 5
}


public class ResourceSourceData:IdDataLong
{
    [UiGroup("General", Multiline = true)]
    public string description { get; set; }
    [UiSelector(typeof(TileSpriteData))]
    public long IdtileSpriteData { get; set; } // sprite del Recurso
    public ResourceType resourceType { get; set; } = ResourceType.Material; // si es material o recurso
    
    [UiGroup("Fuente Recurso",ShowWhenProperty = nameof(resourceType), ShowWhenValues = new object[] { ResourceType.Recurso})]
    public ResourceSourceType resourceSourceType { get; set; } 
    public int amount { get; set; }  // Cuánto puede dar en total (ej. 3 de madera)        
    public int health { get; set; } // Salud de la fuente de recurso (ej. 100 de salud)
    public bool isExploitable { get; set; } = false; // Indica si la fuente de recurso se puede explotar o no
    //public List<long> listIdTileSpriteData { get; set; } = null; // Datos de los sprites asociados a la fuente de recurso ya no se usara
    
    public ResourceSourceData()
    {
        id = EpochIdGenerator.NewId();
    }

    [BsonCtor]
    public ResourceSourceData(long IdtileSpriteData)
    {
        if (IdtileSpriteData != null && IdtileSpriteData!=0)
        {
            textureVisual = MasterDataManager.GetData<TileSpriteData>(IdtileSpriteData).textureVisual;
        }
    }
}
