// AUTO-GENERATED FILE. DO NOT EDIT.
using Godot;
using System;

public partial class WindowResourceMaterial : Window
{
    public delegate void EventNotifyChangued(WindowResourceMaterial objectControl);
    public event EventNotifyChangued OnNotifyChangued;

    private VBoxContainer GeneratedFormRoot_10932;
    private TabContainer FormTabs;
    private ScrollContainer General;
    private VBoxContainer TabBody_85509;
    private GridContainer FieldsGrid_74014;
    private Label Lbl_name;
    private LineEdit Input_name;
    private Label Lbl_description;
    private TextEdit Text_description;
    private Label Lbl_IdtileSpriteData;
    private ControlSelectorGeneric Selector_IdtileSpriteData;
    private Label Lbl_resourceType;
    private OptionButton Opt_resourceType;
    private VBoxContainer ListsContainer_35330;
    private ScrollContainer Fuente_Recurso;
    private VBoxContainer TabBody_58439;
    private GridContainer FieldsGrid_26614;
    private Label Lbl_resourceSourceType;
    private OptionButton Opt_resourceSourceType;
    private Label Lbl_amount;
    private SpinBox Spin_amount;
    private Label Lbl_health;
    private SpinBox Spin_health;
    private Label Lbl_isExploitable;
    private CheckBox Chk_isExploitable;
    private VBoxContainer ListsContainer_59534;
    private HBoxContainer FormActionsBar;
    private Button BtnDeleteForm;
    private Button BtnSaveForm;

    public void InitializeUI()
    {
        CloseRequested += CloseRequestedWindow;
        GeneratedFormRoot_10932 = GetNode<VBoxContainer>("GeneratedFormRoot_10932");
        FormTabs = GetNode<TabContainer>("GeneratedFormRoot_10932/FormTabs");
        General = GetNode<ScrollContainer>("GeneratedFormRoot_10932/FormTabs/General");
        TabBody_85509 = GetNode<VBoxContainer>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509");
        FieldsGrid_74014 = GetNode<GridContainer>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014");
        Lbl_name = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Lbl_name");
        Input_name = GetNode<LineEdit>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Input_name");
        Lbl_description = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Lbl_description");
        Text_description = GetNode<TextEdit>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Text_description");
        Lbl_IdtileSpriteData = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Lbl_IdtileSpriteData");
        Selector_IdtileSpriteData = GetNode<ControlSelectorGeneric>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Selector_IdtileSpriteData");
        Lbl_resourceType = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Lbl_resourceType");
        Opt_resourceType = GetNode<OptionButton>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/FieldsGrid_74014/Opt_resourceType");
        Opt_resourceType.GetPopup().AlwaysOnTop = GetWindow().AlwaysOnTop;
        ListsContainer_35330 = GetNode<VBoxContainer>("GeneratedFormRoot_10932/FormTabs/General/TabBody_85509/ListsContainer_35330");
        Fuente_Recurso = GetNode<ScrollContainer>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso");
        TabBody_58439 = GetNode<VBoxContainer>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439");
        FieldsGrid_26614 = GetNode<GridContainer>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614");
        Lbl_resourceSourceType = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Lbl_resourceSourceType");
        Opt_resourceSourceType = GetNode<OptionButton>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Opt_resourceSourceType");
        Opt_resourceSourceType.GetPopup().AlwaysOnTop = GetWindow().AlwaysOnTop;
        Lbl_amount = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Lbl_amount");
        Spin_amount = GetNode<SpinBox>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Spin_amount");
        Lbl_health = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Lbl_health");
        Spin_health = GetNode<SpinBox>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Spin_health");
        Lbl_isExploitable = GetNode<Label>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Lbl_isExploitable");
        Chk_isExploitable = GetNode<CheckBox>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/FieldsGrid_26614/Chk_isExploitable");
        ListsContainer_59534 = GetNode<VBoxContainer>("GeneratedFormRoot_10932/FormTabs/Fuente Recurso/TabBody_58439/ListsContainer_59534");
        FormActionsBar = GetNode<HBoxContainer>("GeneratedFormRoot_10932/FormActionsBar");
        BtnDeleteForm = GetNode<Button>("GeneratedFormRoot_10932/FormActionsBar/BtnDeleteForm");
        BtnSaveForm = GetNode<Button>("GeneratedFormRoot_10932/FormActionsBar/BtnSaveForm");
    }

    private void CloseRequestedWindow()
    {
        QueueFree();
    }

}