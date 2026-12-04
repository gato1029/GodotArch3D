// AUTO-GENERATED FILE. DO NOT EDIT.
using Godot;
using System;

public partial class ControlSelectorGeneric : PanelContainer
{
    public delegate void EventNotifyChangued(ControlSelectorGeneric objectControl);
    public event EventNotifyChangued OnNotifyChangued;

    private HBoxContainer HBoxContainerTexture;
    private Label LabelId;
    private TextureRect Textura;

    public void InitializeUI()
    {
        HBoxContainerTexture = GetNode<HBoxContainer>("HBoxContainerTexture");
        LabelId = GetNode<Label>("HBoxContainerTexture/LabelId");
        Textura = GetNode<TextureRect>("HBoxContainerTexture/Textura");
    }
}