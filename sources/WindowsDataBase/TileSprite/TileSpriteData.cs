using Flecs.NET.Core;
using Godot;
using GodotEcsArch.sources.components;
using GodotEcsArch.sources.managers.Characters;
using GodotEcsArch.sources.managers.Collision;
using GodotEcsArch.sources.utils;
using GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase;
using GodotFlecs.sources.Flecs.Components;
using LiteDB;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
public class IdDataLong
{
    [BsonId]
    [UiGroup("General", Order = 1, Hidden = true)]
    public long id { get; set; }
    [UiIgnore]
    public ushort idSave { get; set; }
    [UiGroup("General", Order = 2)]
    public string name { get; set; }
    [UiIgnore]
    public long idGrouping { get; set; }
    [UiIgnore]
    public ushort idGroupingSave { get; set; }

    [BsonIgnore]
    [UiIgnore]
    public AtlasTexture textureVisual { get; set; }

    [UiIgnore]
    [BsonIgnore]
    public string nameMod { get; set; }
    [BsonIgnore]
    [UiIgnore]
    public ushort idMod { get; set; }
    [BsonIgnore]
    [UiIgnore]
    public int idPallete { get; set; }
    
    public void ReGerenateId()
    {
        id = EpochIdGenerator.NewId();
    }
    public virtual void RefreshTextureVisual()
    {
        // implementación por defecto
    }

}
public struct TileInfoKuro
{
    public int idMaterial;
    public int index;
    public int x;
    public int y;
    public int width;
    public int height;
    public Texture2D texture;
}

public enum TileSpriteType
{
    Static = 0,
    Animated = 1,
    AnimatedDirectionMultiple = 2,
    AnimatedMultiple = 3,
    DualStatic = 4,
    DualAnimated = 5,

}

public class SpriteAnimationMultiple
{
    public Dictionary<string, SpriteAnimationData> animations { get; set; }
}
public class SpriteMultipleAnimationDirection
{
    public DirectionAnimationType directionAnimationType { get; set; }
    public Dictionary<string, SpriteAnimationDirection> animations { get; set; } = new Dictionary<string, SpriteAnimationDirection>(); // esto deberiamos quitarlo luego y usar el otro diccionario que es mas eficiente, pero por ahora lo dejamos para no romper la compatibilidad
    public Dictionary<AnimationType, SpriteAnimationDirection> animationsTypes { get; set; } = new Dictionary<AnimationType, SpriteAnimationDirection>();

}
public class SpriteAnimationDirection
{
    public DirectionAnimationType directionAnimationType { get; set; }
    public string name { get; set; }
    public AnimationType animationType { get; set; }
    public Dictionary<AnimationDirection, SpriteAnimationData> animations {get; set;}

    public SpriteAnimationDirection()
    {

    }
    public SpriteAnimationDirection(DirectionAnimationType directionAnimationType,string name)
    {
        animations = new Dictionary<AnimationDirection, SpriteAnimationData>();
        this.directionAnimationType = directionAnimationType;
        this.name = name;   
        switch (directionAnimationType)
        {
            case DirectionAnimationType.NINGUNO:
                break;
            case DirectionAnimationType.DOS:
                animations.Add(AnimationDirection.LEFT, new SpriteAnimationData());
                animations.Add(AnimationDirection.RIGHT, new SpriteAnimationData());
                break;
            case DirectionAnimationType.CUATRO:
                animations.Add(AnimationDirection.LEFT, new SpriteAnimationData());
                animations.Add(AnimationDirection.RIGHT, new SpriteAnimationData());
                animations.Add(AnimationDirection.UP, new SpriteAnimationData());
                animations.Add(AnimationDirection.DOWN, new SpriteAnimationData());
                break;
            case DirectionAnimationType.OCHO:
                animations.Add(AnimationDirection.LEFT, new SpriteAnimationData());
                animations.Add(AnimationDirection.RIGHT, new SpriteAnimationData());
                animations.Add(AnimationDirection.UP, new SpriteAnimationData());
                animations.Add(AnimationDirection.DOWN, new SpriteAnimationData());
                animations.Add(AnimationDirection.LEFTDOWN, new SpriteAnimationData());
                animations.Add(AnimationDirection.RIGHTDOWN, new SpriteAnimationData());
                animations.Add(AnimationDirection.LEFTUP, new SpriteAnimationData());
                animations.Add(AnimationDirection.RIGHTUP, new SpriteAnimationData());
                break;
            default:
                break;
        }
    }

}
public class TileSpriteData:IdDataLong
{


    public int tileIndex { get; set; }  // solo cuando es dual  
    public int idMaterial { get; set; } // solo cuando es dual
    public bool nivelarBase { get; set; }
    public float offsetLifeBarY { get; set; }
    public bool enableLifeBar { get; set; }
    public TileSpriteType tileSpriteType { get; set; }
    public SpriteData spriteData { get; set; }
    public SpriteAnimationData animationData { set; get; }

    public SpriteAnimationMultiple spriteAnimationMultiple { get; set; } // aun no se usa

    public SpriteMultipleAnimationDirection spriteMultipleAnimationDirection { get; set; }
    public List<KuroTile> tilesOcupancy { get; set; } = new List<KuroTile>();
    public List<KuroTile> tilesPathBlocked { get; set; } = new List<KuroTile>();

    [BsonIgnore]
     public List<FastCollider> fastCollidersBody { get; } = new List<FastCollider>();

    [BsonIgnore]
    public FastCollider fastColliderUmbralAtaque { get; set; }
    [BsonIgnore]
    public FastCollider fastColliderBasePies { get; set; }
    
    [BsonIgnore]
    public float offsetLifeBarYFormat { get; set; }
    public TileSpriteData()
    {
        id = EpochIdGenerator.NewId();
    }

    public string CreateUniqueId()
    {
        string raw = "";
        switch (tileSpriteType)
        {
            case TileSpriteType.Static:
            case TileSpriteType.DualStatic:
                raw = $"{tileSpriteType}-" +
                    $"{spriteData.idMaterial}-" +
                    $"{spriteData.x:F3}-" +
                    $"{spriteData.y:F3}-" +
                    $"{spriteData.widht:F3}-" +
                    $"{spriteData.height:F3}-" +
                    $"{spriteData.mirrorX}-" +
                    $"{spriteData.mirrorY}";
                break;
            case TileSpriteType.Animated:
            case TileSpriteType.DualAnimated:
                raw = $"{tileSpriteType}-" +
                    $"{animationData.idMaterial}-" +
                    $"{animationData.framesArray[0].x:F3}-" +
                    $"{animationData.framesArray[0].y:F3}-" +
                    $"{animationData.framesArray[0].widht:F3}-" +
                    $"{animationData.framesArray[0].height:F3}-" +
                    $"{animationData.mirrorX}-" +
                    $"{animationData.mirrorY}-";

                break;
            case TileSpriteType.AnimatedDirectionMultiple:
                string temp = "";
                foreach (var item in spriteMultipleAnimationDirection.animations)
                {
                    if (item.Value.animations[AnimationDirection.LEFT].framesArray[0]!=null)
                    {
                        temp = temp + item.Value.animations[AnimationDirection.LEFT].framesArray[0].x.ToString();
                    }
                    
                }
                raw = $"{tileSpriteType}-" +
                    $"{spriteMultipleAnimationDirection.animations}"+temp;
                break;
            case TileSpriteType.AnimatedMultiple:
                break;
            default:
                break;
        }


        name = Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
        return name;
    }

    [BsonCtor]
    public TileSpriteData(SpriteData spriteData, TileSpriteType tileSpriteType, SpriteAnimationData animationData, SpriteMultipleAnimationDirection spriteMultipleAnimationDirection, float offsetLifeBarY) : base()
    {

        offsetLifeBarYFormat = MeshCreator.PixelsToUnits(offsetLifeBarY);

        switch (tileSpriteType)
        {
            case TileSpriteType.Static:
            case TileSpriteType.DualStatic:
                textureVisual = MaterialManager.Instance.GetAtlasTextureInternal(spriteData);
                CrearFastCollider(spriteData);
                break;
            case TileSpriteType.Animated:
            case TileSpriteType.DualAnimated:
                textureVisual = MaterialManager.Instance.GetAtlasTextureInternal(
                    animationData.idMaterial,
                    animationData.framesArray[0].x,
                    animationData.framesArray[0].y,
                    animationData.framesArray[0].widht,
                    animationData.framesArray[0].height);
                CrearFastCollider(animationData);
                break;
            case TileSpriteType.AnimatedDirectionMultiple:
                SpriteAnimationData data =null;
                foreach (var item in spriteMultipleAnimationDirection.animations)
                {
                    data = item.Value.animations[AnimationDirection.LEFT];
                }
                if (data!=null)
                {
                    textureVisual = MaterialManager.Instance.GetAtlasTextureInternal(
                      data.idMaterial,
                      data.framesArray[0].x,
                      data.framesArray[0].y,
                      data.framesArray[0].widht,
                      data.framesArray[0].height);
                      CrearFastCollider(data);
                }
                
                break;
            case TileSpriteType.AnimatedMultiple:
                break;
            default:
                break;
        }

    }

    private void CrearFastCollider(SpriteAnimationData animationData)
    {
        if (!animationData.haveCollider)
        {
            return;
        }
        foreach (var item in animationData.collisionBodyArray)
        {
            FastCollider fastCollider = new FastCollider();
            GeometricShape2D shape = item.Multiplicity(animationData.scale);
            switch (shape)
            {
                case Circle circle:
                    fastCollider.Shape = ShapeType.Circle;
                    fastCollider.Width = circle.Radius;
                    fastCollider.Height = circle.Radius;
                    fastCollider.Offset = new Vector2(circle.OriginCurrent.X, circle.OriginCurrent.Y);
                    break;
                case Rectangle rectangle:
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

            if (item.collisionUseType == CollisionUseType.BASE_PIES)
            {
                fastColliderBasePies = fastCollider;
            }
            if (item.collisionUseType == CollisionUseType.CUERPO)
            {
              
                fastCollidersBody.Add(fastCollider);
            }
            if (item.collisionUseType == CollisionUseType.UMBRAL_LLEGADA_ATAQUE_CUERPO)
            {
                fastColliderUmbralAtaque = fastCollider;
            }
        }
    }

    private void CrearFastCollider(SpriteData spriteData)
    {
        if (!spriteData.haveCollider)
        {
            return;
        }
        foreach (var item in spriteData.listCollisionBody)
        {
            GeometricShape2D shape = item.Multiplicity(spriteData.scale);
            FastCollider fastCollider = new FastCollider();
            switch (shape)
            {
                case Circle circle:
                    fastCollider.Shape = ShapeType.Circle;
                    fastCollider.Width = circle.Radius;
                    fastCollider.Height = circle.Radius;
                    fastCollider.Offset = new Vector2(circle.OriginCurrent.X, circle.OriginCurrent.Y);
                    break;
                case Rectangle rectangle:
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
            if (item.collisionUseType == CollisionUseType.BASE_PIES)
            {
                fastColliderBasePies = fastCollider;
            }
            if (item.collisionUseType == CollisionUseType.CUERPO)
            {
               
                fastCollidersBody.Add(fastCollider);
            }
            if (item.collisionUseType == CollisionUseType.UMBRAL_LLEGADA_ATAQUE_CUERPO)
            {
                fastColliderUmbralAtaque = fastCollider;
            }
        }
        
    }
}

public class GroupingData : IdDataLong
{
    public int idMaterial { get; set; }
    public int x { get; set; }
    public int y { get; set; }
    public int width { get; set; }
    public int height { get; set; }

    public GroupingData()
    {
        id = EpochIdGenerator.NewId();
    }

    [BsonCtor]
    public GroupingData(int idMaterial, int x, int y, int width, int height)
    {
        textureVisual = MaterialManager.Instance.GetAtlasTextureInternal(idMaterial, x, y, width, height);
    }
}

