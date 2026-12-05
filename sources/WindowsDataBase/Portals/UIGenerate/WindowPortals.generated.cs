// AUTO-GENERATED FILE. DO NOT EDIT.
using Godot;
using System;

public partial class WindowPortals : Window
{
    public delegate void EventNotifyChangued(WindowPortals objectControl);
    public event EventNotifyChangued OnNotifyChangued;

    private VBoxContainer GeneratedFormRoot_43520;
    private TabContainer FormTabs;
    private ScrollContainer General;
    private VBoxContainer TabBody_76501;
    private GridContainer FieldsGrid_32385;
    private Label Lbl_name;
    private LineEdit Input_name;
    private Label Lbl_idTileSprite;
    private ControlSelectorGeneric Selector_idTileSprite;
    private Label Lbl_type;
    private OptionButton Opt_type;
    private Label Lbl_difficultyLevel;
    private SpinBox Spin_difficultyLevel;
    private VBoxContainer ListsContainer_82625;
    private HBoxContainer FormActionsBar;
    private Button BtnDeleteForm;
    private Button BtnSaveForm;

    public void InitializeUI()
    {
        CloseRequested += CloseRequestedWindow;
        GeneratedFormRoot_43520 = GetNode<VBoxContainer>("GeneratedFormRoot_43520");
        FormTabs = GetNode<TabContainer>("GeneratedFormRoot_43520/FormTabs");
        General = GetNode<ScrollContainer>("GeneratedFormRoot_43520/FormTabs/General");
        TabBody_76501 = GetNode<VBoxContainer>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501");
        FieldsGrid_32385 = GetNode<GridContainer>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385");
        Lbl_name = GetNode<Label>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Lbl_name");
        Input_name = GetNode<LineEdit>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Input_name");
        Lbl_idTileSprite = GetNode<Label>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Lbl_idTileSprite");
        Selector_idTileSprite = GetNode<ControlSelectorGeneric>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Selector_idTileSprite");
        Lbl_type = GetNode<Label>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Lbl_type");
        Opt_type = GetNode<OptionButton>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Opt_type");
        Opt_type.GetPopup().AlwaysOnTop = GetWindow().AlwaysOnTop;
        Lbl_difficultyLevel = GetNode<Label>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Lbl_difficultyLevel");
        Spin_difficultyLevel = GetNode<SpinBox>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/FieldsGrid_32385/Spin_difficultyLevel");
        ListsContainer_82625 = GetNode<VBoxContainer>("GeneratedFormRoot_43520/FormTabs/General/TabBody_76501/ListsContainer_82625");
        FormActionsBar = GetNode<HBoxContainer>("GeneratedFormRoot_43520/FormActionsBar");
        BtnDeleteForm = GetNode<Button>("GeneratedFormRoot_43520/FormActionsBar/BtnDeleteForm");
        BtnSaveForm = GetNode<Button>("GeneratedFormRoot_43520/FormActionsBar/BtnSaveForm");
    }

    private void CloseRequestedWindow()
    {
        QueueFree();
    }

}