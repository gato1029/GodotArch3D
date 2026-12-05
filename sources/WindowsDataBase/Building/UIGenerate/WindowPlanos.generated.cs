// AUTO-GENERATED FILE. DO NOT EDIT.
using Godot;
using System;

public partial class WindowPlanos : Window
{
    public delegate void EventNotifyChangued(WindowPlanos objectControl);
    public event EventNotifyChangued OnNotifyChangued;

    private VBoxContainer GeneratedFormRoot_13537;
    private TabContainer FormTabs;
    private ScrollContainer General;
    private VBoxContainer TabBody_44141;
    private GridContainer FieldsGrid_52837;
    private Label Lbl_name;
    private LineEdit Input_name;
    private Label Lbl_IdTileSpriteIcon;
    private ControlSelectorGeneric Selector_IdTileSpriteIcon;
    private Label Lbl_Description;
    private TextEdit Text_Description;
    private Label Lbl_Rarity;
    private OptionButton Opt_Rarity;
    private Label Lbl_TargetBuildingId;
    private ControlSelectorGeneric Selector_TargetBuildingId;
    private Label Lbl_DropWeight;
    private SpinBox Spin_DropWeight;
    private Label Lbl_CanDropFromMonsters;
    private CheckBox Chk_CanDropFromMonsters;
    private Label Lbl_CanDropFromChests;
    private CheckBox Chk_CanDropFromChests;
    private VBoxContainer ListsContainer_99840;
    private HBoxContainer FormActionsBar;
    private Button BtnDeleteForm;
    private Button BtnSaveForm;

    public void InitializeUI()
    {
        CloseRequested += CloseRequestedWindow;
        GeneratedFormRoot_13537 = GetNode<VBoxContainer>("GeneratedFormRoot_13537");
        FormTabs = GetNode<TabContainer>("GeneratedFormRoot_13537/FormTabs");
        General = GetNode<ScrollContainer>("GeneratedFormRoot_13537/FormTabs/General");
        TabBody_44141 = GetNode<VBoxContainer>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141");
        FieldsGrid_52837 = GetNode<GridContainer>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837");
        Lbl_name = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_name");
        Input_name = GetNode<LineEdit>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Input_name");
        Lbl_IdTileSpriteIcon = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_IdTileSpriteIcon");
        Selector_IdTileSpriteIcon = GetNode<ControlSelectorGeneric>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Selector_IdTileSpriteIcon");
        Lbl_Description = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_Description");
        Text_Description = GetNode<TextEdit>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Text_Description");
        Lbl_Rarity = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_Rarity");
        Opt_Rarity = GetNode<OptionButton>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Opt_Rarity");
        Opt_Rarity.GetPopup().AlwaysOnTop = GetWindow().AlwaysOnTop;
        Lbl_TargetBuildingId = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_TargetBuildingId");
        Selector_TargetBuildingId = GetNode<ControlSelectorGeneric>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Selector_TargetBuildingId");
        Lbl_DropWeight = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_DropWeight");
        Spin_DropWeight = GetNode<SpinBox>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Spin_DropWeight");
        Lbl_CanDropFromMonsters = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_CanDropFromMonsters");
        Chk_CanDropFromMonsters = GetNode<CheckBox>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Chk_CanDropFromMonsters");
        Lbl_CanDropFromChests = GetNode<Label>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Lbl_CanDropFromChests");
        Chk_CanDropFromChests = GetNode<CheckBox>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/FieldsGrid_52837/Chk_CanDropFromChests");
        ListsContainer_99840 = GetNode<VBoxContainer>("GeneratedFormRoot_13537/FormTabs/General/TabBody_44141/ListsContainer_99840");
        FormActionsBar = GetNode<HBoxContainer>("GeneratedFormRoot_13537/FormActionsBar");
        BtnDeleteForm = GetNode<Button>("GeneratedFormRoot_13537/FormActionsBar/BtnDeleteForm");
        BtnSaveForm = GetNode<Button>("GeneratedFormRoot_13537/FormActionsBar/BtnSaveForm");
    }

    private void CloseRequestedWindow()
    {
        QueueFree();
    }

}