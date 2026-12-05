using Godot;
using GodotEcsArch.sources.CustomWidgets.Internals;
using GodotEcsArch.sources.managers.Maps;
using GodotEcsArch.sources.utils;
using GodotEcsArch.sources.WindowsDataBase;
using GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Building.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Character.DataBase;
using GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Generic.Facade;
using GodotEcsArch.sources.WindowsDataBase.Group;
using GodotEcsArch.sources.WindowsDataBase.Materials;
using GodotEcsArch.sources.WindowsDataBase.Projectile.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Resources.DataBase;
using GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Terrain.DataBase;
using GodotEcsArch.sources.WindowsDataBase.TileCreator.DataBase;
using GodotEcsArch.sources.WindowsDataBase.TileSprite;
using GodotEcsArch.sources.WindowsDataBase.TilesTexture;
using System;
using System.Collections.Generic;
using GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase;
using GodotEcsArch.sources.WindowsDataBase.Portals;

public sealed record MenuEntry(
    string Label,
    int Id,
    Action OnPressed,
    bool IsCheckable = false,
    bool InitialChecked = false
);
public partial class HerramientaMenuBar : MenuBar
{
    
    private PopupMenu menuEditorMundo;
    private Dictionary<long, Action> editorMundoActions = new();
    
    [Export]
    public SubViewport viewportMainEditor;
    PopupMenu editor;
    Window positionWindow = null;
    Window editorWindow = null;
    bool positionCheck;
    bool editorCheck;
    Vector2I editorPosition;


    PopupMenu tileCreator;
    PopupMenu atlasCreator;
    PopupMenu menuComponentes;
    PopupMenu menuArmamento;
    PopupMenu menuMapas;
    
    public override void _Ready()
	{
        editor = GetNode<PopupMenu>("Editor");
        editorPosition = new Vector2I(250,250);                       
        editor.IdPressed += Editor_IdPressed;

        tileCreator = GetNode<PopupMenu>("Creador Tiles");
        tileCreator.IdPressed += TileCreator_IdPressed;

        atlasCreator = GetNode<PopupMenu>("Atlas");
        atlasCreator.IdPressed += AtlasCreator_IdPressed;

        menuComponentes = GetNode<PopupMenu>("Componentes");
        menuComponentes.IdPressed += MenuComponentes_IdPressed;

        menuArmamento = GetNode<PopupMenu>("Armamento");
        menuArmamento.IdPressed += MenuArmamento_IdPressed;

        menuMapas = GetNode<PopupMenu>("Mapas");
        menuMapas.IdPressed += MenuMapas_IdPressed;
        
       SetupMenuEditorMundo();
    }

 

    private void MenuMapas_IdPressed(long id)
    {

    }

    private void SetupMenuEditorMundo()
    {
        // Si el nodo "EditorMundo" ya existe como hijo del MenuBar en la escena:
        menuEditorMundo = new PopupMenu { Name = "EditorMundo" };
        AddChild(menuEditorMundo);

        var entries = new List<MenuEntry>
        {
            new("Portales", 0, () => OpenSearchWindow<PortalConfigData>(RuntimeServices.NodeRegistry.GetPath<WindowPortals>())),
            new("Planos", 1, () => OpenSearchWindow<BlueprintData>(RuntimeServices.NodeRegistry.GetPath<WindowPlanos>())),
          //  new("Materiales de recursos", 2, () => OpenSearchWindow<ResourceSourceData>(RuntimeServices.NodeRegistry.GetPath<WindowResourceMaterial>())),
        };

        editorMundoActions = BuildPopupMenu(menuEditorMundo, entries);
        menuEditorMundo.IdPressed += MenuEditorMundo_IdPressed;
    }

    private void MenuEditorMundo_IdPressed(long id)
    {
        if (editorMundoActions.TryGetValue(id, out var action))
        {
            action?.Invoke();
        }
    }

    private void OpenSearchWindow<T>(string scenePath, Action<FacadeWindowDataSearch<T>> configure = null)
        where T : class
    {
        var window = new FacadeWindowDataSearch<T>(scenePath, this);
        configure?.Invoke(window);
    }
    private Dictionary<long, Action> BuildPopupMenu(PopupMenu popup, IEnumerable<MenuEntry> entries)
    {
        var actions = new Dictionary<long, Action>();

        foreach (var entry in entries)
        {
            if (entry.IsCheckable)
            {
                popup.AddCheckItem(entry.Label, entry.Id);
                int idx = popup.GetItemIndex(entry.Id);
                popup.SetItemChecked(idx, entry.InitialChecked);
            }
            else
            {
                popup.AddItem(entry.Label, entry.Id);
            }

            actions[entry.Id] = entry.OnPressed;
        }

        return actions;
    }

    

    private void MenuArmamento_IdPressed(long id)
    {
        switch (id)
        {
            case 0:
                FacadeWindowDataSearch<AccesoryAnimationBodyData> windowQueryModelData = new FacadeWindowDataSearch<AccesoryAnimationBodyData>("res://sources/WindowsDataBase/Accesories/WindowAccesoryAnimation.tscn", this);
                break;
            case 1:
                var winInternal = GD.Load<PackedScene>("res://sources/WindowsDataBase/Accesories/WindowAccessory.tscn").Instantiate<WindowAccessory>();
                AddChild(winInternal);
                winInternal.PopupCentered();
                break;
            default:
                break;
        }
    }

    private void MenuComponentes_IdPressed(long id)
    {
        switch (id)
        {
            case 0:
                FacadeWindowDataSearch<ResourceData> winResources = new FacadeWindowDataSearch<ResourceData>("res://sources/WindowsDataBase/Resources/WindowResources.tscn", this);
                break;
            case 1:
                FacadeWindowDataSearch<TerrainData> winTerrain = new FacadeWindowDataSearch<TerrainData>("res://sources/WindowsDataBase/Terrain/windowTerrain.tscn", this);            
                break;
            case 2:
                FacadeWindowDataSearch<BuildingData> winBuilding = new FacadeWindowDataSearch<BuildingData>(RuntimeServices.NodeRegistry.GetPath<WindowCustomBuilding>(), this);
                break;                        
            case 3:
                FacadeWindowDataSearch<AnimationCharacterBaseData> windowQuery = new FacadeWindowDataSearch<AnimationCharacterBaseData>("res://sources/WindowsDataBase/Character/WindowAnimationCharacterRefact.tscn", this);
                break;
            case 4:
               
                FacadeWindowDataSearch<CharacterModelBaseData> windowQueryModelData = new FacadeWindowDataSearch<CharacterModelBaseData>(RuntimeServices.NodeRegistry.GetPath<WindowCustomCharacter>(), this);
                break;
            case 5:
                FacadeWindowDataSearch<ResourceSourceData> windowResourcesSource = new FacadeWindowDataSearch<ResourceSourceData>(RuntimeServices.NodeRegistry.GetPath<WindowResourceMaterial>(), this);
                break;
            case 6:
                FacadeWindowDataSearch<BulletData> windowprojectile = new FacadeWindowDataSearch<BulletData>("res://sources/WindowsDataBase/Projectile/WindowProjectile.tscn", this);
                break;
            case 7:
                FacadeWindowDataSearch<TerrainDataTransition> windowTerrainDataTransition = new FacadeWindowDataSearch<TerrainDataTransition>(KuroWindowFactory.GetPath<WindowTerrainTransition>(), this);
                break;
        }
    }

    private void AtlasCreator_IdPressed(long id)
    {
        switch (id)
        {
            case 0:
                FacadeWindowDataSearch<MaterialData> windowQuery = new FacadeWindowDataSearch<MaterialData>("res://sources/WindowsDataBase/Materials/windowNewMaterial.tscn", this);             
                break;
            case 1:
                FacadeWindowDataSearch<GroupData> windowGroup = new FacadeWindowDataSearch<GroupData>("res://sources/WindowsDataBase/Group/WindowGroup.tscn", this);
                break;
            case 2:
                FacadeWindowDataSearch<GroupingData> windowGrouping = new FacadeWindowDataSearch<GroupingData>("res://sources/WindowsDataBase/Group/WindowGrouping.tscn", this);
                break;
            default:
                break;
        }
    }

    private void TileCreator_IdPressed(long id)
    {

        switch (id)
        {
            case 0:
                FacadeWindowDataSearch<TileSpriteData> windowTile = new FacadeWindowDataSearch<TileSpriteData>("res://sources/WindowsDataBase/TileSprite/WindowTileSprite.tscn", this
                    , WindowType.CREATOR,false,true);

                windowTile.EnableFilterGrouping(true);
                break;            
            case 1:
                FacadeWindowDataSearch<AutoTileSpriteData> wa = new FacadeWindowDataSearch<AutoTileSpriteData>(KuroWindowFactory.GetPath<WindowAutoTileSprite>(), this);
                break;
            case 2:
                FacadeWindowDataSearch<AutomapperData> wauto = new FacadeWindowDataSearch<AutomapperData>(KuroWindowFactory.GetPath<WindowAutomapper>(), this);
                break;
            case 3:
                FacadeWindowDataSearch<TileTextureData> wtco = new FacadeWindowDataSearch<TileTextureData>(KuroWindowFactory.GetPath<TileTextureConfigControl>(), this);
                break;
            default:
            case 4:
                WindowMaterialTiles wmt = RuntimeServices.NodeRegistry.Create<WindowMaterialTiles>();                
                this.AddChild(wmt);
                wmt.EnableEditionMode();
                wmt.Show();
                break;
        }
    }

    private void Editor_IdPressed(long id)
    {
        int index = editor.GetItemIndex((int)id);
        switch (index)
        {
            case 0:
                positionCheck = !positionCheck;
                editor.SetItemChecked(index, positionCheck);
                
                if (positionWindow==null)
                {
                    positionWindow = GD.Load<PackedScene>("res://sources/WindowsDataBase/Positions/window_positions.tscn").Instantiate<Window>();
                    positionWindow.Position = editorPosition;
                    positionWindow.Show();                    
                    viewportMainEditor.AddChild(positionWindow); 
                }
                if (positionCheck)
                {
                    positionWindow.Position = editorPosition;
                }
                else
                {
                    editorPosition = positionWindow.Position;
                }
                positionWindow.Visible = positionCheck;
                break;
            case 1:
                editorCheck = !editorCheck;
                editor.SetItemChecked(index, editorCheck);
                if (editorWindow == null)
                {
                    editorWindow = GD.Load<PackedScene>("res://sources/Editor/Scenes/EditorWindow.tscn").Instantiate<Window>();                   
                    editorWindow.Show();
                    AddChild(editorWindow);
                }
                if (editor.IsItemChecked(index))
                {
                    editorWindow.Visible = true;
                }
                else { editorWindow.Visible = false; }
                break;
            default:
                break;
            
        }
        
        
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
	}
}
