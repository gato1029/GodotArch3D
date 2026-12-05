using Godot;
using GodotEcsArch.sources.managers.Tilemap;
using GodotEcsArch.sources.utils;
using GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Biomas;
using GodotEcsArch.sources.WindowsDataBase.Building.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Character.DataBase;
using GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Group;
using GodotEcsArch.sources.WindowsDataBase.Info;
using GodotEcsArch.sources.WindowsDataBase.Materials;
using GodotEcsArch.sources.WindowsDataBase.Portals;
using GodotEcsArch.sources.WindowsDataBase.Projectile.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Resources.DataBase;
using GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Terrain.DataBase;
using GodotEcsArch.sources.WindowsDataBase.TerrainBase;
using GodotEcsArch.sources.WindowsDataBase.TileCreator.DataBase;
using GodotEcsArch.sources.WindowsDataBase.TileSprite;
using GodotEcsArch.sources.WindowsDataBase.TilesTexture;
using GodotEcsArch.sources.WindowsDataBase.Weapons;
using GodotEcsArch.sources.WindowsDataBase.WorldGameProfile;
using LiteDB;
using RVO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase;
using TileData = GodotEcsArch.sources.WindowsDataBase.TileCreator.DataBase.TileData;

namespace GodotEcsArch.sources.WindowsDataBase
{
    public class DataBaseFree
    {
        [BsonId]
        public string id { get; set; }
        public List<int> freeIds { get; set; }
    }

    internal class DataBaseManager : SingletonBase<DataBaseManager>
    {
        LiteDatabase db;
        string dataBasePath = "";
        private Dictionary<Type, string> collectionNameMap = new Dictionary<Type, string>();

        public BsonMapper ConfigMapper()
        {
            BsonMapper mapper = BsonMapper.Global;

            mapper.RegisterType<Godot.Vector2>(
                serialize: v => new BsonDocument { ["x"] = v.X, ["y"] = v.Y },
                deserialize: doc => new Vector2(
                    (float)doc["x"].AsDouble, // double → float
                    (float)doc["y"].AsDouble
                )
            );
            return mapper;
        }
        internal void CloseDataBase()
        {
            if (db != null)
            {
                db.Dispose();
            }
        }
        public void LoadCurrentDataBase()
        {
            if (db != null)
            {
                db.Dispose();
            }
            dataBasePath = FileHelper.GetPathGameDB("db/MiBaseDeDatos2.db");
            CargarDB();
        }

        public void LoadCustomDataBase(string path)
        {
            if (db != null)
            {
                db.Dispose();
            }
            dataBasePath = path;
            CargarDB();
        }

        protected override void Initialize() { }
        private  void CargarDB()
        {
            var mapper = ConfigMapper();
            db = new LiteDatabase(dataBasePath, mapper);

            collectionNameMap[typeof(MaterialSimpleData)] = "Materiales";

            collectionNameMap[typeof(MaterialData)] = "Materiales";
            collectionNameMap[typeof(TileData)] = "Tiles";
            collectionNameMap[typeof(AutoTileData)] = "AutoTiles";
            collectionNameMap[typeof(AnimationCharacterBaseData)] = "AnimationCharacterBaseData";
            collectionNameMap[typeof(TerrainData)] = "Terrain";
            collectionNameMap[typeof(AnimationBaseData)] = "AnimationBase";
            collectionNameMap[typeof(AccessoryData)] = "AccessoryData";
            collectionNameMap[typeof(CharacterModelBaseData)] = "CharacterModelBaseData";
            collectionNameMap[typeof(AccesoryAnimationBodyData)] = "AccesoryAnimationBodyData";
            collectionNameMap[typeof(ResourceData)] = "ResourceData";
            collectionNameMap[typeof(BuildingData)] = "BuildingData";
            collectionNameMap[typeof(DataBaseFree)] = "DataBaseFree";
            collectionNameMap[typeof(TextureMasterData)] = "TextureMasterData";
            collectionNameMap[typeof(ResourceSourceData)] = "ResourceSourceData";
            collectionNameMap[typeof(BulletData)] = "BulletData";

            RegisterCollection<GroupData>("GroupData");
            RegisterCollection<TileSpriteData>("TileSpriteData");
            RegisterCollection<GroupingData>("GroupingData");
            RegisterCollection<AutoTileSpriteData>("AutoTileSpriteData");
            RegisterCollection<TerrainDataTransition>("TerrainDataTransition");
            RegisterCollection<InfoModData>("InfoModData");
            RegisterCollection<AutomapperData>("AutomapperData");
            RegisterCollection<TileTextureData>("TileTextureData");
            RegisterCollection<DualTileTemplate>("DualTileTemplate");
            RegisterCollection<TerrainBaseData>("TerrainBaseData");
            RegisterCollection<DecorationData>("DecorationData");
            RegisterCollection<RampsData>("RampsData");
            RegisterCollection<CaminosData>("CaminosData");
            RegisterCollection<SuperficieData>("SuperficieData");
            RegisterCollection<BiomaData>("BiomaData");
            RegisterCollection<TemplateWorldProfileData>("TemplateWorldProfileData");
            RegisterCollection<PortalConfigData>("PortalConfigData");
            RegisterCollection<BlueprintData>("BlueprintData");
            RegisterCollection<BlueprintSynthesisRecipe>("BlueprintSynthesisRecipeData");


            ILiteCollection<TextureMasterData> TextureMasterDataCollection =
                db.GetCollection<TextureMasterData>("TextureMasterData");
            TextureMasterDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<DataBaseFree> DataBaseFreeCollection = db.GetCollection<DataBaseFree>(
                "DataBaseFree"
            );
            DataBaseFreeCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<MaterialData> MaterialDataCollection = db.GetCollection<MaterialData>(
                "Materiales"
            );
            MaterialDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<ResourceSourceData> ResourceSourceDataCollection =
                db.GetCollection<ResourceSourceData>("ResourceSourceData");
            ResourceSourceDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<TileData> TileDataCollection = db.GetCollection<TileData>("Tiles");
            TileDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<AutoTileData> AutoTileDataCollection = db.GetCollection<AutoTileData>(
                "AutoTiles"
            );
            AutoTileDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<AnimationCharacterBaseData> AnimationCharacterBaseDataCollection =
                db.GetCollection<AnimationCharacterBaseData>("AnimationCharacterBaseData");
            AnimationCharacterBaseDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<TerrainData> TerrainDataCollection = db.GetCollection<TerrainData>(
                "Terrain"
            );
            TerrainDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<AnimationBaseData> WeaponBaseDataCollection =
                db.GetCollection<AnimationBaseData>("AnimationBase");
            WeaponBaseDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<AccessoryData> AccessoryDataCollection =
                db.GetCollection<AccessoryData>("AccessoryData");
            AccessoryDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<CharacterModelBaseData> CharacterModelBaseDataCollection =
                db.GetCollection<CharacterModelBaseData>("CharacterModelBaseData");
            CharacterModelBaseDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<AccesoryAnimationBodyData> AccesoryAnimationBodyDataCollection =
                db.GetCollection<AccesoryAnimationBodyData>("AccesoryAnimationBodyData");
            AccesoryAnimationBodyDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<ResourceData> ResourceDataCollection = db.GetCollection<ResourceData>(
                "ResourceData"
            );
            ResourceDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<BuildingData> BuildingDataCollection = db.GetCollection<BuildingData>(
                "BuildingData"
            );
            BuildingDataCollection.EnsureIndex(x => x.id, unique: true);

            ILiteCollection<BulletData> BulletDataCollection = db.GetCollection<BulletData>(
                "BulletData"
            );
            BulletDataCollection.EnsureIndex(x => x.id, unique: true);
        }

        public void RegisterCollection<T>(string collectionName)
            where T : class
        {
            if (!collectionNameMap.ContainsKey(typeof(T)))
            {
                collectionNameMap.Add(typeof(T), collectionName);
                ILiteCollection<T> BuildingDataCollection = db.GetCollection<T>(collectionName);
                BuildingDataCollection.EnsureIndex("_id", unique: true);
                //BuildingDataCollection.EnsureIndex("idSave",true);
            }
            else
            {
                collectionNameMap[typeof(T)] = collectionName;
            }
        }

        public int NextID<T>()
        {
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<BsonDocument>(collectionName);

            int id = 0;
            var FreeData = FindById<DataBaseFree>(collectionName);
            if (FreeData != null)
            {
                if (FreeData.freeIds.Count > 0)
                {
                    var freeid = FreeData.freeIds.Min();
                    id = freeid;
                    return id;
                }
            }

            // Obtener el último ID de la colección
            var lastItem = collection
                .FindAll()
                .OrderByDescending(item => item["_id"])
                .FirstOrDefault();
            if (lastItem == default)
            {
                return 1;
            }
            else
            {
                int aa = lastItem["_id"].AsInt32;
                return aa + 1;
            }
        }

        /// <summary>
        /// Método genérico para insertar datos en una colección específica
        /// </summary>
        /// <typeparam name="T">Tipo del dato que se insertará</typeparam>
        /// <param name="data">Instancia del objeto a insertar</param>
        public void Insert<T>(T data)
        {
            // Obtener el tipo base de T
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<T>(collectionName);
            collection.Insert(data);
        }

        public bool InsertUpdateGeneric<T>(T data, int id = -1)
        {
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<T>(collectionName);
            bool resultado = false;
            if (id == -1)
            {
                resultado = collection.Upsert(data);
            }
            else
            {
                resultado = collection.Upsert(id, data);
            }
            return resultado;
        }

        public bool InsertUpdate<T>(T data, long id = -1)
        {
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<T>(collectionName);

            long idlongTemp = 0;
            // 🔥 Generación automática de idSave
            if (data is IdDataLong entity)
            {
                idlongTemp = entity.id;
                // 1️⃣ Resolver grouping primero
                if (entity.idGrouping != 0 && entity.idGroupingSave == 0)
                {
                    var parent = MasterDataManager.GetData<GroupingData>(entity.idGrouping);

                    if (parent == null)
                        throw new InvalidOperationException(
                            $"No se encontró GroupingData con id {entity.idGrouping}"
                        );

                    entity.idGroupingSave = parent.idSave;
                }

                // 2️⃣ Generar idSave por grupo
                if (entity.idSave == 0)
                {
                    entity.idSave = GenerateIdSave(collectionName, entity.idGroupingSave);
                }
            }

            bool resultado = false;
            if (id == -1)
            {
                resultado = collection.Upsert(data);
            }
            else
            {
                resultado = collection.Upsert(id, data);
            }

            return resultado;
        }

        private string GetBucketId(string collectionName, ushort groupingSave)
        {
            return $"{collectionName}_{groupingSave}";
        }

        private ushort GenerateIdSave(string collectionName, ushort groupingSave)
        {
            var bucketCollection = db.GetCollection<FreeIdBucket>("free_id_buckets");
            var mainCollection = db.GetCollection<BsonDocument>(collectionName);

            db.BeginTrans();

            try
            {
                var bucketId = GetBucketId(collectionName, groupingSave);
                var bucket = bucketCollection.FindById(bucketId);

                // 🔥 1️⃣ Reutilizar libre por grupo
                if (bucket != null && bucket.FreeValues.Count > 0)
                {
                    var value = bucket.FreeValues[0];
                    bucket.FreeValues.RemoveAt(0);

                    bucketCollection.Update(bucket);
                    db.Commit();

                    return value;
                }

                // 🔥 2️⃣ Generar incremental SOLO dentro del grupo
                var last = mainCollection
                    .Query()
                    .Where(x => x["idGroupingSave"] == (int)groupingSave)
                    .OrderByDescending("idSave")
                    .FirstOrDefault();

                ushort newValue = last == null ? (ushort)1 : (ushort)(last["idSave"].AsInt32 + 1);

                db.Commit();
                return newValue;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public bool InsertUpdateLog<T>(T data, int id = -1)
        {
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }
            if (id == -1)
            {
                var FreeData = FindById<DataBaseFree>(collectionName);
                if (FreeData != null)
                {
                    if (FreeData.freeIds.Count > 0)
                    {
                        var freeid = FreeData.freeIds.Min();
                        FreeData.freeIds.Remove(freeid);
                        id = freeid;
                        InsertUpdateGeneric(FreeData);
                    }
                }
            }

            var collection = db.GetCollection<T>(collectionName);
            bool resultado = false;
            if (id == -1)
            {
                resultado = collection.Upsert(data);
            }
            else
            {
                resultado = collection.Upsert(id, data);
            }
            return resultado;
        }

        protected override void Destroy()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Método genérico para encontrar un documento por su ID
        /// </summary>
        /// <typeparam name="T">Tipo del dato que se buscará</typeparam>
        /// <param name="id">El ID del documento que se quiere encontrar</param>
        /// <returns>El documento si se encuentra, o null si no</returns>
        public T FindById<T>(long id)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
                else
                {
                    // Obtén la colección correspondiente
                    var collectionBson = db.GetCollection<BsonDocument>(collectionName);
                    var filteredDocuments = collectionBson
                        .Query()
                        .Where(x => x["_id"] == id && x["type"] == currentType.Name)
                        .ToList();

                    var result = filteredDocuments
                        .Select(BsonMapper.Global.ToObject<T>)
                        .FirstOrDefault();
                    // Busca el documento por ID
                    return result; // Devuelve el documento o null si no se encuentra
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<T>(collectionName);

            // Busca el documento por ID
            return collection.FindById(id); // Devuelve el documento o null si no se encuentra
        }

        public T FindById<T>(int id)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
                else
                {
                    // Obtén la colección correspondiente
                    var collectionBson = db.GetCollection<BsonDocument>(collectionName);
                    var filteredDocuments = collectionBson
                        .Query()
                        .Where(x => x["_id"] == id && x["type"] == currentType.Name)
                        .ToList();

                    var result = filteredDocuments
                        .Select(BsonMapper.Global.ToObject<T>)
                        .FirstOrDefault();
                    // Busca el documento por ID
                    return result; // Devuelve el documento o null si no se encuentra
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<T>(collectionName);

            // Busca el documento por ID
            return collection.FindById(id); // Devuelve el documento o null si no se encuentra
        }

        public T FindBySaveIds<T>(int idGroupingSave, int idSave)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = currentType.BaseType;

            string collectionName;

            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );

                // 🔥 Buscar en colección base usando BsonDocument
                var collectionBson = db.GetCollection<BsonDocument>(collectionName);

                var filteredDocuments = collectionBson
                    .Query()
                    .Where(x =>
                        x["idGroupingSave"] == idGroupingSave
                        && x["idSave"] == idSave
                        && x["type"] == currentType.Name
                    )
                    .ToList();

                return filteredDocuments.Select(BsonMapper.Global.ToObject<T>).FirstOrDefault();
            }
            else
            {
                if (!collectionNameMap.TryGetValue(currentType, out collectionName))
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {currentType.Name}"
                    );
            }

            // 🔥 Caso sin herencia
            var collection = db.GetCollection<BsonDocument>(collectionName);

            var doc = collection
                .Query()
                .Where(x => x["idGroupingSave"] == idGroupingSave && x["idSave"] == idSave)
                .FirstOrDefault();

            return doc == null ? null : BsonMapper.Global.ToObject<T>(doc);
        }

        public T FindByIdGlobal<T>(object id)
            where T : class
        {
            if (id.GetType() == typeof(int))
            {
                int ids = (int)id;
                return FindById<T>(ids);
            }
            if (id.GetType() == typeof(long))
            {
                long ids = (long)id;
                return FindById<T>(ids);
            }
            if (id.GetType() == typeof(string))
            {
                string ids = (string)id;
                return FindById<T>(ids);
            }
            return default;
        }

        public T FindById<T>(string id)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
                else
                {
                    // Obtén la colección correspondiente
                    var collectionBson = db.GetCollection<BsonDocument>(collectionName);
                    var filteredDocuments = collectionBson
                        .Query()
                        .Where(x => x["_id"] == id && x["type"] == currentType.Name)
                        .ToList();

                    var result = filteredDocuments
                        .Select(BsonMapper.Global.ToObject<T>)
                        .FirstOrDefault();
                    // Busca el documento por ID
                    return result; // Devuelve el documento o null si no se encuentra
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<T>(collectionName);

            // Busca el documento por ID
            return collection.FindById(id); // Devuelve el documento o null si no se encuentra
        }

        public bool ExistTile(int idMaterial, int idInternal)
        {
            string collectionName;

            if (!collectionNameMap.TryGetValue(typeof(TileData), out collectionName))
            {
                throw new InvalidOperationException(
                    $"No se ha configurado un nombre de colección para el tipo"
                );
            }

            var collectionBson = db.GetCollection<BsonDocument>(collectionName);
            var filteredDocuments = collectionBson
                .Query()
                .Where(x => x["idMaterial"] == idMaterial && x["idInternalPosition"] == idInternal);
            bool result = filteredDocuments.ToArray().Any();
            return result; // Devuelve el documento o null si no se encuentra
        }

        public List<T> FindAllByMaterial<T>(int idMaterial)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
                else
                {
                    // Obtén la colección correspondiente
                    var collectionBson = db.GetCollection<BsonDocument>(collectionName);
                    var filteredDocuments = collectionBson
                        .Query()
                        .Where(x => x["type"] == currentType.Name && x["idMaterial"] == idMaterial)
                        .ToList();

                    var result2 = filteredDocuments.Select(BsonMapper.Global.ToObject<T>);
                    // Busca el documento por ID
                    return result2.ToList(); // Devuelve el documento o null si no se encuentra
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<BsonDocument>(collectionName);
            var filteredDocuments2 = collection
                .Query()
                .Where(x => x["idMaterial"] == idMaterial)
                .ToList();
            var result = filteredDocuments2.Select(BsonMapper.Global.ToObject<T>);
            // Busca el documento por ID
            return result.ToList(); // Devuelve el documento o null si no se encuentra
        }
        public List<T> FindAllByField<T>(string fieldName, BsonValue value)
    where T : class
        {
            var currentType = typeof(T);
            var baseType = currentType.BaseType;
            string collectionName;

            // 1. Lógica de selección de colección (Mantenida de tu ejemplo)
            var typeToMap = (baseType != null &&
                             baseType != typeof(object) &&
                             baseType != typeof(IdData) &&
                             baseType != typeof(IdDataLong))
                             ? baseType : currentType;

            if (!collectionNameMap.TryGetValue(typeToMap, out collectionName))
            {
                throw new InvalidOperationException(
                    $"No se ha configurado un nombre de colección para el tipo {typeToMap.Name}"
                );
            }

            // 2. Obtener la colección como BsonDocument
            var collection = db.GetCollection<BsonDocument>(collectionName);
            var query = collection.Query();

            // 3. Si es un subtipo, filtramos primero por el discriminador "type"
            if (typeToMap != currentType)
            {
                query = query.Where(x => x["type"] == currentType.Name);
            }

            // 4. Filtro genérico por campo y valor
            // LiteDB se encarga de comparar el BsonValue correctamente según su tipo
            var filteredDocuments = query
                .Where(x => x[fieldName] == value)
                .ToList();

            // 5. Mapeo y retorno
            return filteredDocuments
                .Select(BsonMapper.Global.ToObject<T>)
                .ToList();
        }

        public List<T> FindAllByName<T>(string name)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
                else
                {
                    // Obtén la colección correspondiente
                    var collectionBson = db.GetCollection<BsonDocument>(collectionName);
                    var filteredDocuments = collectionBson
                        .Query()
                        .Where(x =>
                            x["type"] == currentType.Name && x["name"].AsString.Contains(name)
                        )
                        .ToList();

                    var result2 = filteredDocuments.Select(BsonMapper.Global.ToObject<T>);
                    // Busca el documento por ID
                    return result2.ToList(); // Devuelve el documento o null si no se encuentra
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }
            var regex = new System.Text.RegularExpressions.Regex(name, RegexOptions.IgnoreCase);

            var collection = db.GetCollection<BsonDocument>(collectionName);
            var filteredDocuments2 = collection
                .Query()
                .Where(x => x["name"].AsString.Contains(name))
                .ToList();
            var result = filteredDocuments2.Select(BsonMapper.Global.ToObject<T>);
            // Busca el documento por ID
            return result.ToList(); // Devuelve el documento o null si no se encuentra
        }

        public List<T> FindAllByGroupName<T>(long idGroup, string name)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;

            bool filterByName = !string.IsNullOrWhiteSpace(name);

            string collectionName;

            // ------------------------
            // Caso: T tiene colección padre
            // ------------------------
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );

                var collectionBson = db.GetCollection<BsonDocument>(collectionName);

                var query = collectionBson
                    .Query()
                    .Where(x =>
                        x["type"] == currentType.Name && x["idGrouping"].AsInt64 == idGroup
                    );

                // Agregar filtro por name solo si corresponde
                if (filterByName)
                {
                    query = query.Where(x => x["name"].AsString.Contains(name));
                }

                return query.ToList().Select(BsonMapper.Global.ToObject<T>).ToList();
            }

            // ------------------------
            // Caso: colección normal
            // ------------------------
            if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                throw new InvalidOperationException(
                    $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                );

            var collection = db.GetCollection<BsonDocument>(collectionName);

            var query2 = collection.Query().Where(x => x["idGrouping"].AsInt64 == idGroup);

            if (filterByName)
            {
                query2 = query2.Where(x => x["name"].AsString.Contains(name));
            }

            return query2.ToList().Select(BsonMapper.Global.ToObject<T>).ToList();
            ;
        }

        public bool FindByName<T>(string name)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
                else
                {
                    // Obtén la colección correspondiente
                    var collectionBson = db.GetCollection<BsonDocument>(collectionName);
                    var filteredDocuments = collectionBson
                        .Query()
                        .Where(x =>
                            x["type"] == currentType.Name && x["name"].AsString.Contains(name)
                        )
                        .ToList();

                    var result2 = filteredDocuments.Select(BsonMapper.Global.ToObject<T>);
                    // Busca el documento por ID
                    return result2.Count() > 0;
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }
            var regex = new System.Text.RegularExpressions.Regex(name, RegexOptions.IgnoreCase);

            var collection = db.GetCollection<BsonDocument>(collectionName);
            var filteredDocuments2 = collection
                .Query()
                .Where(x => x["name"].AsString.Contains(name))
                .ToList();
            var result = filteredDocuments2.Select(BsonMapper.Global.ToObject<T>);
            // Busca el documento por ID
            return result.Count() > 0; // Devuelve el documento o null si no se encuentra
        }

        public List<T> FindAll<T>()
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
                else
                {
                    // Obtén la colección correspondiente
                    var collectionBson = db.GetCollection<BsonDocument>(collectionName);
                    var filteredDocuments = collectionBson
                        .Query()
                        .Where(x => x["type"] == currentType.Name)
                        .ToList();

                    var result = filteredDocuments.Select(BsonMapper.Global.ToObject<T>);
                    // Busca el documento por ID
                    return result.ToList(); // Devuelve el documento o null si no se encuentra
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<T>(collectionName);

            // Busca el documento por ID
            return collection.FindAll().ToList(); // Devuelve el documento o null si no se encuentra
        }

        public List<T> FindAllFilter<T>(BsonExpression bsonExpression)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<BsonDocument>(collectionName);
            var filteredDocuments2 = collection.Query().Where(bsonExpression).ToList();
            var result = filteredDocuments2.Select(BsonMapper.Global.ToObject<T>);

            // Busca el documento por ID
            return result.ToList(); // Devuelve el documento o null si no se encuentra
        }

        public bool RemoveById<T>(int id)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;
            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
                }
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                {
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
                }
            }

            var collection = db.GetCollection<BsonDocument>(collectionName);

            var FreeData = FindById<DataBaseFree>(collectionName);
            if (FreeData == null)
            {
                FreeData = new DataBaseFree();
                FreeData.id = collectionName;
                FreeData.freeIds = new List<int>();
            }
            FreeData.freeIds.Add(id);
            InsertUpdateGeneric(FreeData);
            return collection.Delete(id);
        }

        public bool RemoveDirectById<T>(long id)
            where T : class
        {
            var currentType = typeof(T);
            var baseType = typeof(T).BaseType;
            string collectionName;

            if (
                baseType != null
                && baseType != typeof(object)
                && baseType != typeof(IdData)
                && baseType != typeof(IdDataLong)
            )
            {
                if (!collectionNameMap.TryGetValue(baseType, out collectionName))
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección Padre para el tipo {baseType.Name}"
                    );
            }
            else
            {
                if (!collectionNameMap.TryGetValue(typeof(T), out collectionName))
                    throw new InvalidOperationException(
                        $"No se ha configurado un nombre de colección para el tipo {typeof(T).Name}"
                    );
            }

            var collection = db.GetCollection<BsonDocument>(collectionName);
            var bucketCollection = db.GetCollection<FreeIdBucket>("free_id_buckets");

            db.BeginTrans();

            try
            {
                var doc = collection.FindById(id);

                if (doc == null)
                {
                    db.Rollback();
                    return false;
                }

                // 🔥 Solo si tiene idSave e idGroupingSave
                if (doc.ContainsKey("idSave") && doc.ContainsKey("idGroupingSave"))
                {
                    ushort idSave = (ushort)doc["idSave"].AsInt32;
                    ushort groupingSave = (ushort)doc["idGroupingSave"].AsInt32;

                    string bucketId = $"{collectionName}_{groupingSave}";

                    var bucket = bucketCollection.FindById(bucketId);

                    if (bucket == null)
                    {
                        bucket = new FreeIdBucket
                        {
                            Id = bucketId,
                            CollectionName = collectionName,
                            GroupingSave = groupingSave,
                        };
                    }

                    // evitar duplicados
                    if (!bucket.FreeValues.Contains(idSave))
                    {
                        bucket.FreeValues.Add(idSave);

                        // 🔥 AQUÍ VA
                        bucket.FreeValues.Sort();
                    }
                    bucketCollection.Upsert(bucket);
                }

                bool result = collection.Delete(id);

                db.Commit();
                return result;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void MigrateRegenerateIdSavePerGroup<T>()
            where T : IdDataLong
        {
            if (!collectionNameMap.TryGetValue(typeof(T), out string collectionName))
                throw new InvalidOperationException(
                    $"Colección no configurada para {typeof(T).Name}"
                );

            var collection = db.GetCollection<T>(collectionName);

            db.BeginTrans();

            try
            {
                var all = collection.FindAll().ToList();

                // 🔥 1️⃣ Nivelar idGroupingSave primero
                var groupingCollection = db.GetCollection<GroupingData>(
                    collectionNameMap[typeof(GroupingData)]
                );

                var groupingLookup = groupingCollection
                    .FindAll()
                    .ToDictionary(x => x.id, x => x.idSave);

                foreach (var item in all)
                {
                    if (item.idGrouping != 0)
                    {
                        if (!groupingLookup.TryGetValue(item.idGrouping, out var parentIdSave))
                            throw new InvalidOperationException(
                                $"No se encontró GroupingData con id {item.idGrouping}"
                            );

                        item.idGroupingSave = parentIdSave;
                    }
                }

                // 🔥 2️⃣ Agrupar por idGroupingSave
                var grouped = all.GroupBy(x => x.idGroupingSave);

                foreach (var group in grouped)
                {
                    ushort newId = 1;

                    // ⚠️ Orden opcional para estabilidad
                    foreach (var item in group.OrderBy(x => x.id))
                    {
                        item.idSave = newId;
                        newId++;
                    }
                }

                // 🔥 3️⃣ Guardar todos de una vez
                collection.Update(all);

                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }


    }
}
