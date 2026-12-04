using Flecs.NET.Core;
using Godot;
using GodotEcsArch.sources.managers.Animations;
using GodotEcsArch.sources.managers.Collision;
using GodotEcsArch.sources.managers.Mods;
using GodotEcsArch.sources.utils;
using GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Character.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Materials;
using GodotFlecs.sources.Flecs.Components;
using LiteDB;
using SadRogue.Primitives;
using System.Collections.Generic;
using GodotEcsArch.sources.WindowsDataBase.Building.DataBase;

namespace GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase;
public enum UnitRoleType
{
    NINGUNO,               // Enemigos base o personajes sin rol de trabajo
    CONSTRUCTOR,
    GUERRERO,
    ARQUERO,
    RECOLECTOR_TRABAJADOR
}
public struct BuilderTemplateConfig
{
    public float BuildSpeedMultiplier { get; set; }
    public float BuildRange { get; set; }
    public long[] AllowedStructureIds { get; set; }
}

public struct WarriorTemplateConfig
{
    public float MeleeRange { get; set; }
    public float AttackCooldown { get; set; }
}

public struct ArcherTemplateConfig
{
    public int ProjectileId { get; set; }
    public float AttackRange { get; set; }
    public float MinAttackRange { get; set; }
}

public struct GathererTemplateConfig
{
    public int CarryCapacity { get; set; }
    public float GatherSpeedMultiplier { get; set; }
    public float GatherRange { get; set; }
    public long[] AllowedResourceIds { get; set; }
}
    public class UnitEggData : IdDataLong
    {
        public string eggName { get; set; }
        public string description { get; set; }
        public long idTileSpriteData { get; set; }

        // Referencia al CharacterModelBaseData que saldrá al eclosionar
        public long targetCharacterId { get; set; }

        // Reglas de creación / incubación
        public float hatchTimeSeconds { get; set; }
        public int populationCost { get; set; }
        public CostInput[] costInputs { get; set; }

        public UnitEggData()
        {
            id = EpochIdGenerator.NewId();
        }
    }
    
    public struct UnitMoveData
    {
        public float radiusMove { get; set; }
        public float radiusSearch { get; set; }
    }
    public class CharacterModelBaseData : IdDataLong
    {        
        [UiGroup("General")]
        public string description { get; set; }
        [UiSelector(typeof(TileSpriteData))]
        public long idTileSpriteData { get; set; }
        public UnitDirectionType unitDirectionType { get; set; }
        public string colorBase { get; set; }
        public float scale { get; set; } = 1f;
        public bool isPersist { get; set; }

        [UiGroup("Configuracion Personaje Y Rol")]
        // --- 2. Tipo, rol y movimiento ---
        public CharacterType characterType { get; set; } = CharacterType.MAIN;
        [UiGroup("Configuracion Personaje Y Rol", VisibleWhenProperty = nameof(characterType), VisibleWhenValues = new object[] { CharacterType.ALIADO, CharacterType.ENEMIGO })]
        public UnitRoleType unitRoleType { get; set; } = UnitRoleType.NINGUNO;
        public BehaviorType characterBehaviorType { get; set; } // revisar si aun se usa
        public UnitType unitType { get; set; } = UnitType.TERRESTRE;
        
        [UiGroup("Movimiento")]
        public UnitMoveType unitMoveType { get; set; }
        public UnitMoveData unitMoveData { get; set; }

        [UiGroup("Personaje Principal",ShowWhenProperty = nameof(characterType), ShowWhenValues = new object[] { CharacterType.MAIN})]
        public UnitAttackType unitAttackType { get; set; }
        public int idProjectile { get; set; } // Puedes mantenerlo aquí como fallback general o usar ArcherConfig
        
        // --- 3. Combate y stats generales ---
        [UiGroup("Stats y Bonus")]
        public BonusData[] bonusDataArray { get; set; }
        public ElementsData[] damageDataArray { get; set; }
        public ElementsData[] defenseDataArray { get; set; }
        public StatsData[] statsDataArray { get; set; }

        // --- 4. Parámetros específicos por rol (template) ---
        [UiGroup("Constructor",ShowWhenProperty = nameof(unitRoleType), ShowWhenValues = new object[] { UnitRoleType.CONSTRUCTOR })]
        public BuilderTemplateConfig BuilderConfig { get; set; }
        [UiGroup("Guerrero",ShowWhenProperty = nameof(unitRoleType), ShowWhenValues = new object[] { UnitRoleType.GUERRERO })]
        public WarriorTemplateConfig WarriorConfig { get; set; }
        [UiGroup("Arquero",ShowWhenProperty = nameof(unitRoleType), ShowWhenValues = new object[] { UnitRoleType.ARQUERO })]
        public ArcherTemplateConfig ArcherConfig { get; set; }
        
        [UiGroup("Recolector",ShowWhenProperty = nameof(unitRoleType), ShowWhenValues = new object[] { UnitRoleType.RECOLECTOR_TRABAJADOR })]
        public GathererTemplateConfig GathererConfig { get; set; }

        // --- 5. Runtime (no persistir directo en LiteDB) ---
        [UiIgnore]
        [BsonIgnore]
        public List<FastCollider> bodyColliders { get; set; }
        [UiIgnore]
        [BsonIgnore]
        public FastCollider colliderUmbralAtaque { get; set; }

        public CharacterModelBaseData()
        {
            id = EpochIdGenerator.NewId();
        }
        public void SetBodyCollider(GeometricShape2D shape2D)
        {
            FastCollider fastCollider = new FastCollider();            
            switch (shape2D)
            {
                case Circle circle:
                    fastCollider.Shape = ShapeType.Circle;
                    fastCollider.Width = circle.Radius;
                    fastCollider.Height = circle.Radius;
                    fastCollider.Offset = new Vector2(circle.OriginCurrent.X, circle.OriginCurrent.Y);
                    break;
                case managers.Collision.Rectangle rectangle:
                    fastCollider.Shape = ShapeType.Rect;
                    fastCollider.Width = rectangle.Width;
                    fastCollider.Height = rectangle.Height;
                    fastCollider.Offset = new Vector2(rectangle.OriginCurrent.X, rectangle.OriginCurrent.Y);
                    break;
                case Slope slope:
                    fastCollider.Shape = ShapeType.Slope;
                    fastCollider.Slope = slope.slopeType;
                    fastCollider.Width = slope.Width;
                    fastCollider.Height = slope.Height;
                    fastCollider.Offset = new Vector2(slope.OriginCurrent.X, slope.OriginCurrent.Y);
                    break;
                default:
                    break;
            }
            if (bodyColliders == null)
            {
                bodyColliders = new List<FastCollider>();
            }
            bodyColliders.Add(fastCollider);
        }
        [BsonCtor]
        public CharacterModelBaseData(long idTileSpriteData,float scale) : base()
        {
            if (idTileSpriteData!=0)
            {
                AtlasModsManager.GetSpriteUniqueId(idTileSpriteData, out var data);
                textureVisual = data.textureVisual;
                var MoveData = data.spriteMultipleAnimationDirection.animationsTypes[AnimationType.PARADO].animations[GodotEcsArch.sources.components.AnimationDirection.LEFT];
                foreach (var item in MoveData.collisionBodyArray)
                {
                    if (item.collisionUseType == CollisionUseType.CUERPO)
                    {
                        SetBodyCollider(item.Multiplicity(scale));
                    }
                }
                colliderUmbralAtaque = data.fastColliderUmbralAtaque;
            }            
        }
    }

