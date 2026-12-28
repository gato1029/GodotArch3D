// AUTO-GENERATED FILE. DO NOT EDIT.
using Godot;
using System;

public partial class WindowResourceMaterial : Window
{
    public delegate void EventNotifyChangued(WindowResourceMaterial objectControl);
    public event EventNotifyChangued OnNotifyChangued;

    private VBoxContainer GeneratedFormRoot_95142;
    private TabContainer FormTabs;
    private ScrollContainer General;
    private VBoxContainer TabBody_79394;
    private GridContainer FieldsGrid_56110;
    private Label Lbl_name;
    private LineEdit Input_name;
    private Label Lbl_description;
    private TextEdit Text_description;
    private Label Lbl_IdtileSpriteData;
    private ControlSelectorGeneric Selector_IdtileSpriteData;
    private Label Lbl_resourceType;
    private OptionButton Opt_resourceType;
    private VBoxContainer ListsContainer_53047;
    private ScrollContainer Fuente_Recurso;
    private VBoxContainer TabBody_47169;
    private GridContainer FieldsGrid_89188;
    private Label Lbl_resourceSourceType;
    private OptionButton Opt_resourceSourceType;
    private Label Lbl_amount;
    private SpinBox Spin_amount;
    private Label Lbl_health;
    private SpinBox Spin_health;
    private Label Lbl_isExploitable;
    private CheckBox Chk_isExploitable;
    private VBoxContainer ListsContainer_94585;
    private HBoxContainer FormActionsBar;
    private Button BtnDeleteForm;
    private Button BtnSaveForm;

    public void InitializeUI()
    {
        CloseRequested += CloseRequestedWindow;
        GeneratedFormRoot_95142 = GetNode<VBoxContainer>("GeneratedFormRoot_95142");
        FormTabs = GetNode<TabContainer>("GeneratedFormRoot_95142/FormTabs");
        General = GetNode<ScrollContainer>("GeneratedFormRoot_95142/FormTabs/General");
        TabBody_79394 = GetNode<VBoxContainer>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394");
        FieldsGrid_56110 = GetNode<GridContainer>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110");
        Lbl_name = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Lbl_name");
        Input_name = GetNode<LineEdit>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Input_name");
        Lbl_description = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Lbl_description");
        Text_description = GetNode<TextEdit>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Text_description");
        Lbl_IdtileSpriteData = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Lbl_IdtileSpriteData");
        Selector_IdtileSpriteData = GetNode<ControlSelectorGeneric>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Selector_IdtileSpriteData");
        Lbl_resourceType = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Lbl_resourceType");
        Opt_resourceType = GetNode<OptionButton>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/FieldsGrid_56110/Opt_resourceType");
        Opt_resourceType.GetPopup().AlwaysOnTop = GetWindow().AlwaysOnTop;
        ListsContainer_53047 = GetNode<VBoxContainer>("GeneratedFormRoot_95142/FormTabs/General/TabBody_79394/ListsContainer_53047");
        Fuente_Recurso = GetNode<ScrollContainer>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso");
        TabBody_47169 = GetNode<VBoxContainer>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169");
        FieldsGrid_89188 = GetNode<GridContainer>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188");
        Lbl_resourceSourceType = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Lbl_resourceSourceType");
        Opt_resourceSourceType = GetNode<OptionButton>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Opt_resourceSourceType");
        Opt_resourceSourceType.GetPopup().AlwaysOnTop = GetWindow().AlwaysOnTop;
        Lbl_amount = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Lbl_amount");
        Spin_amount = GetNode<SpinBox>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Spin_amount");
        Lbl_health = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Lbl_health");
        Spin_health = GetNode<SpinBox>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Spin_health");
        Lbl_isExploitable = GetNode<Label>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Lbl_isExploitable");
        Chk_isExploitable = GetNode<CheckBox>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/FieldsGrid_89188/Chk_isExploitable");
        ListsContainer_94585 = GetNode<VBoxContainer>("GeneratedFormRoot_95142/FormTabs/Fuente Recurso/TabBody_47169/ListsContainer_94585");
        FormActionsBar = GetNode<HBoxContainer>("GeneratedFormRoot_95142/FormActionsBar");
        BtnDeleteForm = GetNode<Button>("GeneratedFormRoot_95142/FormActionsBar/BtnDeleteForm");
        BtnSaveForm = GetNode<Button>("GeneratedFormRoot_95142/FormActionsBar/BtnSaveForm");
    }

    private void CloseRequestedWindow()
    {
        QueueFree();
    }

}