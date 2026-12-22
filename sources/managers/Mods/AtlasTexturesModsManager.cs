using Flecs.NET.Core;
using Godot;
using GodotEcsArch.sources.managers.Bars;
using GodotEcsArch.sources.managers.Textures;
using GodotEcsArch.sources.utils;
using GodotEcsArch.sources.WindowsDataBase;
using GodotEcsArch.sources.WindowsDataBase.Materials;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using GodotEcsArch.sources.managers.GpuDriven;


namespace GodotEcsArch.sources.managers.Mods;


public static class PipelineBufferConfig
{
    private static readonly Dictionary<int, Dictionary<int, string>> _configs = new();

    static PipelineBufferConfig()
    {
        // 🔹 Pipeline Estático: Transform, StaticData y Flags
        _configs[(int)RenderPipelineType.Terrain] = new Dictionary<int, string>
        {
            { BufferSlot.Transform, "transform_texture" },
            { BufferSlot.StaticData, "static_data_texture" },
            { BufferSlot.Flags, "flags_texture" }
        };
        
        // 🔹 Pipeline Estático: Transform, StaticData y Flags
        _configs[(int)RenderPipelineType.Static] = new Dictionary<int, string>
        {
            { BufferSlot.Transform, "transform_texture" },
            { BufferSlot.StaticData, "static_data_texture" },
            { BufferSlot.Flags, "flags_texture" }
        };

        // 🔹 Pipeline Animado: Transform, AnimState y Flags
        _configs[(int)RenderPipelineType.AnimatedUnits] = new Dictionary<int, string>
        {
            { BufferSlot.Transform, "transform_texture" },
            { BufferSlot.AnimState, "anim_state_texture" },
            { BufferSlot.Flags, "flags_texture" }
        };
        // 🔹 Pipeline Animado: Transform, AnimState y Flags
        _configs[(int)RenderPipelineType.SimpleAnimation] = new Dictionary<int, string>
        {
            { BufferSlot.Transform, "transform_texture" },
            { BufferSlot.AnimState, "anim_state_texture" },
            { BufferSlot.Flags, "flags_texture" }
        };
    }

    public static void RegisterCustomPipeline(int pipelineId, Dictionary<int, string> requiredSlotUniforms)
    {
        _configs[pipelineId] = requiredSlotUniforms;
    }

    public static Dictionary<int, string> GetRequiredBuffers(int pipelineId)
    {
        if (_configs.TryGetValue(pipelineId, out var dict))
            return dict;

        return new Dictionary<int, string>
        {
            { BufferSlot.Transform, "transform_texture" },
            { BufferSlot.Flags, "flags_texture" }
        };
    }
}
/// <summary>
/// Aqui cargaremos todos las texturas de los mods, y crearemos los atlas. Tambien se encargara de crear las instancias de render para cada textura.
/// </summary>
/// 
public class AtlasTexturesModsManager: SingletonBase<AtlasTexturesModsManager> 
{
    private  string EditorWorldsPath = "D:\\GitKraken\\ModsGame\\Mods";
    private  Dictionary<string, ModInfo> mods = new();
    private  TextureArrayManager textureArrayManager;
    private  RenderManagerOptimized renderManager;

    private  Dictionary<MaterialType,List<MaterialData>> materialsByType = new Dictionary<MaterialType, List<MaterialData>>(); // esto solo es temporal para aglomerar por tipos
    private  Dictionary<string, MaterialModData> _textureLookup = new();
    private Dictionary<int, MaterialModData> materialsMods = new Dictionary<int, MaterialModData>(); // aqui se carga solo un material por mod
    private Dictionary<int, MaterialModData> subMaterialsModsGlobal = new Dictionary<int, MaterialModData>(); // aqui se carga todas las subtexturas y pertenencia

    private HealthBarManagerOptimized healthBarManager = new HealthBarManagerOptimized(widthPixels: 32f, heightPixels: 5f);

    private readonly SpriteAtlasGroupManager _atlasManager = new SpriteAtlasGroupManager();
    public GpuDrivenRenderManager DrivenRenderManager { get; private set; }

    //public void ForceChargue()
    //{
    //    GD.Print("🔄 Refreshing AtlasModsManager...");
    //    Initialize();
    //}
    protected override void Initialize()
    {
      
    }
    public void LoadCurrentMod()
    {
        
        string folderPath = FileHelper.GetPathGameDB("");
        string folderPathDb = FileHelper.GetPathGameDB("db/MiBaseDeDatos2.db");
        string modName = new DirectoryInfo(folderPath).Name;

        var modInfo = new ModInfo(modName, folderPathDb, folderPath);

        if (!mods.ContainsKey(modName))
        {
            mods.Add(modName, modInfo);
            TableMods.Instance.Registrar(modInfo);
            GD.Print($"Mod cargado: {modName}");
        }
        else
        {
            GD.PrintErr($"Mod duplicado: {modName}");
        }
                
    }
    public (Rid multimeshRid, int instanceId)CreateBarLife()
    {
      
       return healthBarManager.CreateInstance();
    }

    public void FreeLifeBar(Rid healthBarRid, int instanceId)
    {
        healthBarManager.FreeInstance(healthBarRid, instanceId);
    }

    private void PreparShaders()
    {
        // 1. Instanciar los materiales base con los shaders optimizados que creamos
        var staticMaterial = GD.Load<ShaderMaterial>("res://resources/Material/GpuStaticoSimple.tres");
        var terrainMaterial = GD.Load<ShaderMaterial>("res://resources/Material/GpuStaticoTerrain.tres");
        var animatedMaterial = GD.Load<ShaderMaterial>("res://resources/Material/GpuAnimado.tres");
        
        _atlasManager.RegisterPipelineMaterial((int)RenderPipelineType.Static, staticMaterial);
        _atlasManager.RegisterPipelineMaterial((int)RenderPipelineType.Terrain, terrainMaterial);
        _atlasManager.RegisterPipelineMaterial((int)RenderPipelineType.SimpleAnimation, animatedMaterial);
        _atlasManager.RegisterPipelineMaterial((int)RenderPipelineType.AnimatedUnits, animatedMaterial);
    }
    private void ChargueEditorMods()
    {
        // esta funcion se llama desde el editor, cada vez que se hace un cambio en los mods, para recargar todo y ver los cambios reflejados
        mods.Clear();
        materialsByType.Clear();
        _textureLookup.Clear();
        materialsMods.Clear();
        TableMods.Instance.Clear(); // limpio la tabla de mods para volver a cargar solo el mod actual, asi evito cargar mods que no estoy editando y tener que revisar cambios innecesarios
        textureArrayManager = new TextureArrayManager();
        PreparShaders();
        DrivenRenderManager = new GpuDrivenRenderManager(_atlasManager);
        renderManager = new RenderManagerOptimized(textureArrayManager);
        LoadCurrentMod();
        AtlasModsManager.Instance.ClearAll(); // limpio todos los manager de mods para volver a cargar solo el mod actual, asi evito cargar mods que no estoy editando y tener que revisar cambios innecesarios
        AtlasModsManager.Instance.FirstLoadMaterial(); // luego de que cargo la tabla de mods, genero todos los manager por mods
        CreateAllMaterials();
        CreateAtlasMaterial();
        CreateTexturesRendering();
        BuildRendering();
        AtlasModsManager.Instance.FirstLoad(); // luego de que cargo la tabla de mods, genero todos los manager por mods
    }
    private void ChargueAllMods()
    {
        mods.Clear();
        materialsByType.Clear();
        _textureLookup.Clear();
        materialsMods.Clear();

        textureArrayManager = new TextureArrayManager();
        PreparShaders();
        DrivenRenderManager = new GpuDrivenRenderManager(_atlasManager);
        renderManager = new RenderManagerOptimized(textureArrayManager);
        LoadAllMods();
        AtlasModsManager.Instance.FirstLoadMaterial(); // luego de que cargo la tabla de mods, genero todos los manager por mods
        CreateAllMaterials();

        bool needRebuildAtlas = ReviewDiferences();

        if (needRebuildAtlas)
        {
            GD.Print("🔄 Rebuilding atlas...");
            CreateAtlasMaterial();
        }
        else
        {
            GD.Print("Atlas Sin modifcacion");
        }
        CreateTexturesRendering();
        BuildRendering();
        AtlasModsManager.Instance.FirstLoad(); // luego de que cargo la tabla de mods, genero todos los manager por mods
        DrivenRenderManager.PostBuild();
    }
    private  bool ReviewDiferences()
    {
        foreach (var item in materialsByType)
        {
            foreach (var mat in item.Value)
            {
                var materialModData = MaterialModDbService.Instance.Obtener(mat.idNameMod);

                if (materialModData == null)
                    return true;

                if (mat.timeStamp != materialModData.timeStamp)
                {
                    return true; // 🔥 hubo cambios
                }
            }
        }

        return false; // no hubo cambios
    }
    internal IEnumerable<MaterialModData> GetAllMaterialsTextures()
    {
        return materialsMods.Values;
    }
    public MaterialModData GetMaterialTextureBySubId(int subTextureId)
    {
        return subMaterialsModsGlobal[subTextureId];
    }
    public MaterialModData GetMaterialTextureByAtlasId(int atlasId)
    {
        return materialsMods[atlasId];
    }
    public MaterialModData GetMaterialTexture(string textureIdMod)
    {
        if (!_textureLookup.TryGetValue(textureIdMod, out var idAtlasTexture))
        {
            GD.PrintErr($"❌ Texture no encontrada: {textureIdMod}");
            return null;
        }

        return idAtlasTexture;
    }
    public (Rid rid, int instance,int layerTexture) CreateInstanceRender(string textureIdMod)
    {

        if (!_textureLookup.TryGetValue(textureIdMod, out var idAtlasTexture))
        {
            GD.PrintErr($"❌ Texture no encontrada: {textureIdMod}");
            return (default, -1, -1);
        }

        var (multimeshRid, instanceId, layer) = renderManager.CreateInstance(idAtlasTexture.idTextureAtlas);
        if (instanceId == -1)
        {
            GD.PrintErr($"No se pudo crear instancia para textureId: {textureIdMod}");
            
        }
        return (multimeshRid, instanceId,layer);
    }
    public (Rid multimeshRid, int gpuDataIndex, int instanceId, int layer, int pipelineId) CreateInstanceRenderGpu(string textureIdMod)
    {

        if (!_textureLookup.TryGetValue(textureIdMod, out var idAtlasTexture))
        {
            GD.PrintErr($"❌ Texture no encontrada: {textureIdMod}");
            return (default,-1, -1, -1,-1);
        }

        (Rid multimeshRid, int gpuDataIndex, int instanceId, int layer, int pipelineId) instanceRender;
        instanceRender = DrivenRenderManager.CreateInstance(idAtlasTexture.idTextureAtlas);
        if (instanceRender.instanceId == -1)
        {
            GD.PrintErr($"No se pudo crear instancia para textureId: {textureIdMod}");
            
        }
        return instanceRender;
    }
    
    public  void FreeInstance(Rid Multimesh, int instanceId)
    {
        renderManager.FreeInstance(Multimesh, instanceId);
    }
    private  void BuildRendering()
    {
        if (_textureLookup.Count == 0)
        {
            GD.PrintErr("❌ No hay texturas para construir");
            return;
        }
        textureArrayManager.BuildAll();
        renderManager.Build();
        _atlasManager.BuildAll();
        DrivenRenderManager.Build();
    }
    private void CreateTexturesRendering()
    {
        // aqui se crean las texturas en el render manager, y se asignan los atlas a cada material para que luego puedan ser usados en el shader
        List<MaterialModData> data = MaterialModDbService.Instance.ObtenerTodos();

        HashSet<int> processed = new HashSet<int>();

        foreach (var item in data)
        {
            _textureLookup[item.idNameMod] = item;
            var pathComplete = FileHelper.GetPathGameDB(item.pathTextureAtlas);
            item.CreateTexture(pathComplete);
            subMaterialsModsGlobal.Add(item.idSubTexture, item);
            if (!processed.Add(item.idTextureAtlas))
                continue; // ya existe → lo saltamos
            materialsMods.Add(item.idTextureAtlas, item);            
            textureArrayManager.SetTexture(item.idTextureAtlas, pathComplete);
            // gato
            switch (item.materialType)
            {
                case MaterialType.INTERFACE:
                    _atlasManager.RegisterTexture(item.idTextureAtlas, pathComplete, (int)RenderPipelineType.Static);
                    break;
                case MaterialType.TERRENO:
                    _atlasManager.RegisterTexture(item.idTextureAtlas, pathComplete,(int)RenderPipelineType.Terrain);
                    break;
                case MaterialType.PERSONAJES:
                    _atlasManager.RegisterTexture(item.idTextureAtlas, pathComplete,(int)RenderPipelineType.AnimatedUnits);
                    break;
                case MaterialType.ESTRUCTURAS:
                    _atlasManager.RegisterTexture(item.idTextureAtlas, pathComplete,(int)RenderPipelineType.Static);
                    break;
                case MaterialType.ANIMACION_SIMPLE:
                    _atlasManager.RegisterTexture(item.idTextureAtlas, pathComplete,(int)RenderPipelineType.SimpleAnimation);
                    break;
                case MaterialType.ACCESORIOS_ANIMADOS:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
        }

       
    }

    private  void CreateAtlasMaterial()
    {
        foreach (var item in materialsByType)
        {
            AtlasTextureGenerator.Instance.GenerateMasterAtlas(item.Value, item.Key);
        }
    }

    public  void  CreateAllMaterials()
    {
        foreach (var item in mods)
        {
            var info = item.Value;

            var data = AtlasModsManager.GetAll<MaterialData>(info.Name);
            LoadMaterials(info,data);
        }
    }

    private  void LoadMaterials(ModInfo info, IEnumerable<MaterialData> data)
    {
        foreach (var item in data)
        {
            
            if (item.type != MaterialType.ACCESORIOS_ANIMADOS)
            {
                if (!materialsByType.ContainsKey((MaterialType)item.type))
                {// crear la lista
                    materialsByType.Add((MaterialType)item.type, new List<MaterialData>());
                }
                item.idNameMod = info.Name + ":" + item.id;
                materialsByType[(MaterialType)item.type].Add(item);
            }
            else
            {
                // si es un accesorio animado, lo cargamos directamente en el render manager
                // esto me queda pendiente de como hacerlo // REVISAR LUEGO OJO
            }
        }
    }
    public void LoadAllMods()
    {
        var basePath = ProjectSettings.GlobalizePath(EditorWorldsPath);
        var files = GetDatabaseFiles(basePath, "db");

        foreach (var file in files)
        {
            // carpeta donde está el db
            string dbFolder = Path.GetDirectoryName(file);

            // carpeta superior = carpeta real del mod
            DirectoryInfo parentFolder = Directory.GetParent(dbFolder);

            if (parentFolder == null)
            {
                GD.PrintErr($"No se pudo resolver carpeta padre para: {file}");
                continue;
            }

            string folderPath = parentFolder.FullName;
            string modName = parentFolder.Name;

            if (modName == "Orquestador")
                continue;

            var modInfo = new ModInfo(modName, file, folderPath);

            if (!mods.ContainsKey(modName))
            {
                mods.Add(modName, modInfo);
                TableMods.Instance.Registrar(modInfo);
                GD.Print($"Mod cargado: {modName}");
            }
            else
            {
                GD.PrintErr($"Mod duplicado: {modName}");
            }
        }

        TableMods.Instance.FinalizarCarga();
    }
    public  List<string> GetDatabaseFiles(string folderPath, params string[] extensions)
    {
        var result = new List<string>();

        if (!Directory.Exists(folderPath))
        {
            GD.PrintErr($"Carpeta no existe: {folderPath}");
            return result;
        }

        foreach (var ext in extensions)
        {
            var files = Directory.GetFiles(folderPath, $"*.{ext}", SearchOption.AllDirectories);
            result.AddRange(files);
        }

        return result;
    }

    internal void FirstLoad(bool AllMods=true)
    {
        if (AllMods)
        {
            ChargueAllMods();
        }
        else
        {
            ChargueEditorMods(); 
        }
        
    }


}
