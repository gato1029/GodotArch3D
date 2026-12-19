using Godot;
using GodotEcsArch.sources.managers.Mods;
using GodotEcsArch.sources.WindowsDataBase.Materials;
using GodotEcsArch.sources.WindowsDataBase.TilesTexture;
using System;

public partial class ControlTileDual : PanelContainer
{
	ControlBlackyAtlasTexture commonBlackyAtlasTexture; 
    DualTilePart dualTilePart;

    public event Action<ControlTileDual> OnDualTilePartRemoved;
    private TileTextureData tileTextureData;
	private bool isAnimated => tileTextureData != null;
	private AtlasTexture[] atlasTextures;
    public override void _Ready()
	{
        InitializeUI(); // Insertado por el generador de UI		
        ControlTileSprite.OnNotifyChangued += ControlTileSprite_OnNotifyChangued;
        ButtonRemove.Pressed += ButtonRemove_Pressed;
    }
    private ConfirmationDialog _confirmDialog;
    private void ButtonRemove_Pressed()
    {
	    if (_confirmDialog == null)
	    {
		    _confirmDialog = new ConfirmationDialog();
		    _confirmDialog.Title = "Confirmar eliminación";
		    _confirmDialog.DialogText = "¿Estás seguro de que deseas eliminar este elemento?";
		    _confirmDialog.OkButtonText = "Eliminar";
		    _confirmDialog.CancelButtonText = "Cancelar";
		    _confirmDialog.Confirmed += OnDeleteConfirmed;

		    AddChild(_confirmDialog);
	    }

	    _confirmDialog.PopupCentered();
    }
    private void OnDeleteConfirmed()
    {
	    _dualTileData.RemovePart(dualTilePart);
	    this.QueueFree();
    }
    private void ControlTileSprite_OnNotifyChangued(ControlListTileSprite objectControl)
    {
        if (dualTilePart!=null)
        {            
            dualTilePart.IdTileSpriteData = objectControl.GetidTile();
        }
        
    }


    public void SetCommonBlackyAtlasTexture( ControlBlackyAtlasTexture common )
	{
		this.commonBlackyAtlasTexture = common;
    }
	public DualTilePart GetDualTilePart()
	{
		return dualTilePart;
    }

   
    public void SetDualTilePart(DualTileData dualTileData, DualTilePart dualTilePart)
	{
		_dualTileData = dualTileData;
        ControlTileSprite.SetIdTile(dualTilePart.IdTileSpriteData);
        this.dualTilePart = dualTilePart;
        if (dualTilePart.IdMod=="")
        {
            // aun sin asignar, no hacemos nada
            return;
        }

    }

	int currentFrame = 0;

	private DualTileData _dualTileData;

	// Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
        
    }
}
