// AUTO-GENERATED FILE. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using GodotEcsArch.sources.WindowsDataBase;
using Environment = System.Environment;

public partial class WindowCustomCharacter : Window, IGeneratedDataWindow<GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData>
{
    private GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData _currentData = new GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData();
    public GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData CurrentData => _currentData;
    public event Action<GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData> DataSaved;
    public event Action<GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData> DataDeleted;
    private readonly List<HBoxContainer> _listRows_bonusDataArray = new();
    private readonly List<HBoxContainer> _listRows_damageDataArray = new();
    private readonly List<HBoxContainer> _listRows_defenseDataArray = new();
    private readonly List<HBoxContainer> _listRows_statsDataArray = new();

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Enlaza cada ControlSelectorGeneric con su tipo de dato mediante BindType.
    /// </summary>
    public void InitializeSelectors() // Generado de forma automatica
    {
        {
            var sel_idTileSpriteData = FindNodeByName<ControlSelectorGeneric>(this, "Selector_idTileSpriteData");
            if (sel_idTileSpriteData != null)
                sel_idTileSpriteData.BindType<TileSpriteData>();
        }
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Carga los datos de GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData en los controles de la interfaz y refresca visibilidad.
    /// </summary>
    public void SetData(GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData data) // Generado de forma automatica
    {
        _currentData = data ?? new GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData();
        {
            var ctrl_description = FindNodeByName<LineEdit>(this, "Input_description");
            if (ctrl_description != null)
            {
                ctrl_description.Text = _currentData.description?.ToString() ?? string.Empty;
            }
        }
        {
            var ctrl_idTileSpriteData = FindNodeByName<ControlSelectorGeneric>(this, "Selector_idTileSpriteData");
            if (ctrl_idTileSpriteData != null)
            {
                ctrl_idTileSpriteData.SetId(_currentData.idTileSpriteData);
            }
        }
        {
            var ctrl_unitDirectionType = FindNodeByName<OptionButton>(this, "Opt_unitDirectionType");
            if (ctrl_unitDirectionType != null)
            {
                { int idx = ctrl_unitDirectionType.GetItemIndex((int)_currentData.unitDirectionType); if (idx >= 0) ctrl_unitDirectionType.Select(idx); }
            }
        }
        {
            var ctrl_colorBase = FindNodeByName<LineEdit>(this, "Input_colorBase");
            if (ctrl_colorBase != null)
            {
                ctrl_colorBase.Text = _currentData.colorBase?.ToString() ?? string.Empty;
            }
        }
        {
            var ctrl_scale = FindNodeByName<SpinBox>(this, "Spin_scale");
            if (ctrl_scale != null)
            {
                ctrl_scale.Value = Convert.ToDouble(_currentData.scale, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_isPersist = FindNodeByName<CheckBox>(this, "Chk_isPersist");
            if (ctrl_isPersist != null)
            {
                ctrl_isPersist.ButtonPressed = _currentData.isPersist;
            }
        }
        {
            var ctrl_characterType = FindNodeByName<OptionButton>(this, "Opt_characterType");
            if (ctrl_characterType != null)
            {
                { int idx = ctrl_characterType.GetItemIndex((int)_currentData.characterType); if (idx >= 0) ctrl_characterType.Select(idx); }
            }
        }
        {
            var ctrl_unitRoleType = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
            if (ctrl_unitRoleType != null)
            {
                { int idx = ctrl_unitRoleType.GetItemIndex((int)_currentData.unitRoleType); if (idx >= 0) ctrl_unitRoleType.Select(idx); }
            }
        }
        {
            var ctrl_characterBehaviorType = FindNodeByName<OptionButton>(this, "Opt_characterBehaviorType");
            if (ctrl_characterBehaviorType != null)
            {
                { int idx = ctrl_characterBehaviorType.GetItemIndex((int)_currentData.characterBehaviorType); if (idx >= 0) ctrl_characterBehaviorType.Select(idx); }
            }
        }
        {
            var ctrl_unitType = FindNodeByName<OptionButton>(this, "Opt_unitType");
            if (ctrl_unitType != null)
            {
                { int idx = ctrl_unitType.GetItemIndex((int)_currentData.unitType); if (idx >= 0) ctrl_unitType.Select(idx); }
            }
        }
        {
            var ctrl_unitMoveType = FindNodeByName<OptionButton>(this, "Opt_unitMoveType");
            if (ctrl_unitMoveType != null)
            {
                { int idx = ctrl_unitMoveType.GetItemIndex((int)_currentData.unitMoveType); if (idx >= 0) ctrl_unitMoveType.Select(idx); }
            }
        }
        {
            var ctrl_unitAttackType = FindNodeByName<OptionButton>(this, "Opt_unitAttackType");
            if (ctrl_unitAttackType != null)
            {
                { int idx = ctrl_unitAttackType.GetItemIndex((int)_currentData.unitAttackType); if (idx >= 0) ctrl_unitAttackType.Select(idx); }
            }
        }
        {
            var ctrl_idProjectile = FindNodeByName<SpinBox>(this, "Spin_idProjectile");
            if (ctrl_idProjectile != null)
            {
                ctrl_idProjectile.Value = Convert.ToDouble(_currentData.idProjectile, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_name = FindNodeByName<LineEdit>(this, "Input_name");
            if (ctrl_name != null)
            {
                ctrl_name.Text = _currentData.name?.ToString() ?? string.Empty;
            }
        }
        {
            var ctrl_unitMoveData_radiusMove = FindNodeByName<SpinBox>(this, "Spin_unitMoveData_radiusMove");
            if (ctrl_unitMoveData_radiusMove != null)
            {
                ctrl_unitMoveData_radiusMove.Value = Convert.ToDouble(_currentData.unitMoveData.radiusMove, CultureInfo.InvariantCulture);
            }
            var ctrl_unitMoveData_radiusSearch = FindNodeByName<SpinBox>(this, "Spin_unitMoveData_radiusSearch");
            if (ctrl_unitMoveData_radiusSearch != null)
            {
                ctrl_unitMoveData_radiusSearch.Value = Convert.ToDouble(_currentData.unitMoveData.radiusSearch, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_BuilderConfig_BuildSpeedMultiplier = FindNodeByName<SpinBox>(this, "Spin_BuilderConfig_BuildSpeedMultiplier");
            if (ctrl_BuilderConfig_BuildSpeedMultiplier != null)
            {
                ctrl_BuilderConfig_BuildSpeedMultiplier.Value = Convert.ToDouble(_currentData.BuilderConfig.BuildSpeedMultiplier, CultureInfo.InvariantCulture);
            }
            var ctrl_BuilderConfig_BuildRange = FindNodeByName<SpinBox>(this, "Spin_BuilderConfig_BuildRange");
            if (ctrl_BuilderConfig_BuildRange != null)
            {
                ctrl_BuilderConfig_BuildRange.Value = Convert.ToDouble(_currentData.BuilderConfig.BuildRange, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_WarriorConfig_MeleeRange = FindNodeByName<SpinBox>(this, "Spin_WarriorConfig_MeleeRange");
            if (ctrl_WarriorConfig_MeleeRange != null)
            {
                ctrl_WarriorConfig_MeleeRange.Value = Convert.ToDouble(_currentData.WarriorConfig.MeleeRange, CultureInfo.InvariantCulture);
            }
            var ctrl_WarriorConfig_AttackCooldown = FindNodeByName<SpinBox>(this, "Spin_WarriorConfig_AttackCooldown");
            if (ctrl_WarriorConfig_AttackCooldown != null)
            {
                ctrl_WarriorConfig_AttackCooldown.Value = Convert.ToDouble(_currentData.WarriorConfig.AttackCooldown, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_ArcherConfig_ProjectileId = FindNodeByName<SpinBox>(this, "Spin_ArcherConfig_ProjectileId");
            if (ctrl_ArcherConfig_ProjectileId != null)
            {
                ctrl_ArcherConfig_ProjectileId.Value = Convert.ToDouble(_currentData.ArcherConfig.ProjectileId, CultureInfo.InvariantCulture);
            }
            var ctrl_ArcherConfig_AttackRange = FindNodeByName<SpinBox>(this, "Spin_ArcherConfig_AttackRange");
            if (ctrl_ArcherConfig_AttackRange != null)
            {
                ctrl_ArcherConfig_AttackRange.Value = Convert.ToDouble(_currentData.ArcherConfig.AttackRange, CultureInfo.InvariantCulture);
            }
            var ctrl_ArcherConfig_MinAttackRange = FindNodeByName<SpinBox>(this, "Spin_ArcherConfig_MinAttackRange");
            if (ctrl_ArcherConfig_MinAttackRange != null)
            {
                ctrl_ArcherConfig_MinAttackRange.Value = Convert.ToDouble(_currentData.ArcherConfig.MinAttackRange, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_GathererConfig_CarryCapacity = FindNodeByName<SpinBox>(this, "Spin_GathererConfig_CarryCapacity");
            if (ctrl_GathererConfig_CarryCapacity != null)
            {
                ctrl_GathererConfig_CarryCapacity.Value = Convert.ToDouble(_currentData.GathererConfig.CarryCapacity, CultureInfo.InvariantCulture);
            }
            var ctrl_GathererConfig_GatherSpeedMultiplier = FindNodeByName<SpinBox>(this, "Spin_GathererConfig_GatherSpeedMultiplier");
            if (ctrl_GathererConfig_GatherSpeedMultiplier != null)
            {
                ctrl_GathererConfig_GatherSpeedMultiplier.Value = Convert.ToDouble(_currentData.GathererConfig.GatherSpeedMultiplier, CultureInfo.InvariantCulture);
            }
            var ctrl_GathererConfig_GatherRange = FindNodeByName<SpinBox>(this, "Spin_GathererConfig_GatherRange");
            if (ctrl_GathererConfig_GatherRange != null)
            {
                ctrl_GathererConfig_GatherRange.Value = Convert.ToDouble(_currentData.GathererConfig.GatherRange, CultureInfo.InvariantCulture);
            }
        }
        ClearRows_bonusDataArray();
        if (_currentData.bonusDataArray != null)
        {
            foreach (var item in _currentData.bonusDataArray)
                AddRow_bonusDataArray(item);
        }
        ClearRows_damageDataArray();
        if (_currentData.damageDataArray != null)
        {
            foreach (var item in _currentData.damageDataArray)
                AddRow_damageDataArray(item);
        }
        ClearRows_defenseDataArray();
        if (_currentData.defenseDataArray != null)
        {
            foreach (var item in _currentData.defenseDataArray)
                AddRow_defenseDataArray(item);
        }
        ClearRows_statsDataArray();
        if (_currentData.statsDataArray != null)
        {
            foreach (var item in _currentData.statsDataArray)
                AddRow_statsDataArray(item);
        }
        RefreshTabVisibility();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Recolecta los valores de la interfaz en GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData y persiste en DataBaseManager.
    /// </summary>
    public GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData SaveData() // Generado de forma automatica
    {
        _currentData ??= new GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData();
        {
            var ctrl_description = FindNodeByName<LineEdit>(this, "Input_description");
            if (ctrl_description != null)
                _currentData.description = ctrl_description.Text;
        }
        {
            var ctrl_idTileSpriteData = FindNodeByName<ControlSelectorGeneric>(this, "Selector_idTileSpriteData");
            if (ctrl_idTileSpriteData != null)
                _currentData.idTileSpriteData = ctrl_idTileSpriteData.GetId();
        }
        {
            var ctrl_unitDirectionType = FindNodeByName<OptionButton>(this, "Opt_unitDirectionType");
            if (ctrl_unitDirectionType != null)
                _currentData.unitDirectionType = (UnitDirectionType)ctrl_unitDirectionType.GetSelectedId();
        }
        {
            var ctrl_colorBase = FindNodeByName<LineEdit>(this, "Input_colorBase");
            if (ctrl_colorBase != null)
                _currentData.colorBase = ctrl_colorBase.Text;
        }
        {
            var ctrl_scale = FindNodeByName<SpinBox>(this, "Spin_scale");
            if (ctrl_scale != null)
                _currentData.scale = (float)ctrl_scale.Value;
        }
        {
            var ctrl_isPersist = FindNodeByName<CheckBox>(this, "Chk_isPersist");
            if (ctrl_isPersist != null)
                _currentData.isPersist = ctrl_isPersist.ButtonPressed;
        }
        {
            var ctrl_characterType = FindNodeByName<OptionButton>(this, "Opt_characterType");
            if (ctrl_characterType != null)
                _currentData.characterType = (CharacterType)ctrl_characterType.GetSelectedId();
        }
        {
            var ctrl_unitRoleType = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
            if (ctrl_unitRoleType != null)
                _currentData.unitRoleType = (GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.UnitRoleType)ctrl_unitRoleType.GetSelectedId();
        }
        {
            var ctrl_characterBehaviorType = FindNodeByName<OptionButton>(this, "Opt_characterBehaviorType");
            if (ctrl_characterBehaviorType != null)
                _currentData.characterBehaviorType = (BehaviorType)ctrl_characterBehaviorType.GetSelectedId();
        }
        {
            var ctrl_unitType = FindNodeByName<OptionButton>(this, "Opt_unitType");
            if (ctrl_unitType != null)
                _currentData.unitType = (UnitType)ctrl_unitType.GetSelectedId();
        }
        {
            var ctrl_unitMoveType = FindNodeByName<OptionButton>(this, "Opt_unitMoveType");
            if (ctrl_unitMoveType != null)
                _currentData.unitMoveType = (UnitMoveType)ctrl_unitMoveType.GetSelectedId();
        }
        {
            var ctrl_unitAttackType = FindNodeByName<OptionButton>(this, "Opt_unitAttackType");
            if (ctrl_unitAttackType != null)
                _currentData.unitAttackType = (UnitAttackType)ctrl_unitAttackType.GetSelectedId();
        }
        {
            var ctrl_idProjectile = FindNodeByName<SpinBox>(this, "Spin_idProjectile");
            if (ctrl_idProjectile != null)
                _currentData.idProjectile = (int)Math.Round(ctrl_idProjectile.Value);
        }
        {
            var ctrl_name = FindNodeByName<LineEdit>(this, "Input_name");
            if (ctrl_name != null)
                _currentData.name = ctrl_name.Text;
        }
        {
            var nestedVal = _currentData.unitMoveData;
            var ctrl_unitMoveData_radiusMove = FindNodeByName<SpinBox>(this, "Spin_unitMoveData_radiusMove");
            if (ctrl_unitMoveData_radiusMove != null)
                nestedVal.radiusMove = (float)ctrl_unitMoveData_radiusMove.Value;
            var ctrl_unitMoveData_radiusSearch = FindNodeByName<SpinBox>(this, "Spin_unitMoveData_radiusSearch");
            if (ctrl_unitMoveData_radiusSearch != null)
                nestedVal.radiusSearch = (float)ctrl_unitMoveData_radiusSearch.Value;
            _currentData.unitMoveData = nestedVal;
        }
        {
            var nestedVal = _currentData.BuilderConfig;
            var ctrl_BuilderConfig_BuildSpeedMultiplier = FindNodeByName<SpinBox>(this, "Spin_BuilderConfig_BuildSpeedMultiplier");
            if (ctrl_BuilderConfig_BuildSpeedMultiplier != null)
                nestedVal.BuildSpeedMultiplier = (float)ctrl_BuilderConfig_BuildSpeedMultiplier.Value;
            var ctrl_BuilderConfig_BuildRange = FindNodeByName<SpinBox>(this, "Spin_BuilderConfig_BuildRange");
            if (ctrl_BuilderConfig_BuildRange != null)
                nestedVal.BuildRange = (float)ctrl_BuilderConfig_BuildRange.Value;
            _currentData.BuilderConfig = nestedVal;
        }
        {
            var nestedVal = _currentData.WarriorConfig;
            var ctrl_WarriorConfig_MeleeRange = FindNodeByName<SpinBox>(this, "Spin_WarriorConfig_MeleeRange");
            if (ctrl_WarriorConfig_MeleeRange != null)
                nestedVal.MeleeRange = (float)ctrl_WarriorConfig_MeleeRange.Value;
            var ctrl_WarriorConfig_AttackCooldown = FindNodeByName<SpinBox>(this, "Spin_WarriorConfig_AttackCooldown");
            if (ctrl_WarriorConfig_AttackCooldown != null)
                nestedVal.AttackCooldown = (float)ctrl_WarriorConfig_AttackCooldown.Value;
            _currentData.WarriorConfig = nestedVal;
        }
        {
            var nestedVal = _currentData.ArcherConfig;
            var ctrl_ArcherConfig_ProjectileId = FindNodeByName<SpinBox>(this, "Spin_ArcherConfig_ProjectileId");
            if (ctrl_ArcherConfig_ProjectileId != null)
                nestedVal.ProjectileId = (int)Math.Round(ctrl_ArcherConfig_ProjectileId.Value);
            var ctrl_ArcherConfig_AttackRange = FindNodeByName<SpinBox>(this, "Spin_ArcherConfig_AttackRange");
            if (ctrl_ArcherConfig_AttackRange != null)
                nestedVal.AttackRange = (float)ctrl_ArcherConfig_AttackRange.Value;
            var ctrl_ArcherConfig_MinAttackRange = FindNodeByName<SpinBox>(this, "Spin_ArcherConfig_MinAttackRange");
            if (ctrl_ArcherConfig_MinAttackRange != null)
                nestedVal.MinAttackRange = (float)ctrl_ArcherConfig_MinAttackRange.Value;
            _currentData.ArcherConfig = nestedVal;
        }
        {
            var nestedVal = _currentData.GathererConfig;
            var ctrl_GathererConfig_CarryCapacity = FindNodeByName<SpinBox>(this, "Spin_GathererConfig_CarryCapacity");
            if (ctrl_GathererConfig_CarryCapacity != null)
                nestedVal.CarryCapacity = (int)Math.Round(ctrl_GathererConfig_CarryCapacity.Value);
            var ctrl_GathererConfig_GatherSpeedMultiplier = FindNodeByName<SpinBox>(this, "Spin_GathererConfig_GatherSpeedMultiplier");
            if (ctrl_GathererConfig_GatherSpeedMultiplier != null)
                nestedVal.GatherSpeedMultiplier = (float)ctrl_GathererConfig_GatherSpeedMultiplier.Value;
            var ctrl_GathererConfig_GatherRange = FindNodeByName<SpinBox>(this, "Spin_GathererConfig_GatherRange");
            if (ctrl_GathererConfig_GatherRange != null)
                nestedVal.GatherRange = (float)ctrl_GathererConfig_GatherRange.Value;
            _currentData.GathererConfig = nestedVal;
        }
        _currentData.bonusDataArray = Collect_bonusDataArray().ToArray();
        _currentData.damageDataArray = Collect_damageDataArray().ToArray();
        _currentData.defenseDataArray = Collect_defenseDataArray().ToArray();
        _currentData.statsDataArray = Collect_statsDataArray().ToArray();
        DataBaseManager.Instance.InsertUpdate(_currentData);
        return _currentData;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Conecta los botones de agregar elementos en listas y los botones de guardar/eliminar.
    /// </summary>
    public void InitializeListAddButtons() // Generado de forma automatica
    {
        var btnAdd_bonusDataArray = FindNodeByName<Button>(this, "BtnAdd_bonusDataArray");
        if (btnAdd_bonusDataArray != null)
            btnAdd_bonusDataArray.Pressed += OnAdd_bonusDataArray;
        var btnAdd_damageDataArray = FindNodeByName<Button>(this, "BtnAdd_damageDataArray");
        if (btnAdd_damageDataArray != null)
            btnAdd_damageDataArray.Pressed += OnAdd_damageDataArray;
        var btnAdd_defenseDataArray = FindNodeByName<Button>(this, "BtnAdd_defenseDataArray");
        if (btnAdd_defenseDataArray != null)
            btnAdd_defenseDataArray.Pressed += OnAdd_defenseDataArray;
        var btnAdd_statsDataArray = FindNodeByName<Button>(this, "BtnAdd_statsDataArray");
        if (btnAdd_statsDataArray != null)
            btnAdd_statsDataArray.Pressed += OnAdd_statsDataArray;

        var btnSaveForm = FindNodeByName<Button>(this, "BtnSaveForm");
        if (btnSaveForm != null)
            btnSaveForm.Pressed += OnSaveFormPressed;

        var btnDeleteForm = FindNodeByName<Button>(this, "BtnDeleteForm");
        if (btnDeleteForm != null)
            btnDeleteForm.Pressed += OnDeleteFormPressed;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Maneja el evento de guardado del formulario y emite DataSaved.
    /// </summary>
    private void OnSaveFormPressed() // Generado de forma automatica
    {
        var saved = SaveData();
        DataSaved?.Invoke(saved);
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Maneja el borrado del registro actual en base de datos, limpia el formulario y emite DataDeleted.
    /// </summary>
    private void OnDeleteFormPressed() // Generado de forma automatica
    {
        if (_currentData != null)
        {
            if (_currentData.id != 0)
                DataBaseManager.Instance.RemoveDirectById<GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData>(_currentData.id);
            var deleted = _currentData;
            SetData(new GodotEcsArch.sources.WindowsDataBase.CharacterCreator.DataBase.CharacterModelBaseData());
            DataDeleted?.Invoke(deleted);
        }
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Suscribe los controles controladores de condiciones y refresca la visibilidad inicial.
    /// </summary>
    public void InitializeTabVisibility() // Generado de forma automatica
    {
        var opt_characterType = FindNodeByName<OptionButton>(this, "Opt_characterType");
        if (opt_characterType != null)
            opt_characterType.ItemSelected += OnConditionChanged_characterType;
        var opt_unitRoleType = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
        if (opt_unitRoleType != null)
            opt_unitRoleType.ItemSelected += OnConditionChanged_unitRoleType;
        RefreshTabVisibility();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Actualiza visibilidad cuando cambia el enum 'characterType'.
    /// </summary>
    private void OnConditionChanged_characterType(long _) => RefreshTabVisibility(); // Generado de forma automatica
    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Actualiza visibilidad cuando cambia el enum 'unitRoleType'.
    /// </summary>
    private void OnConditionChanged_unitRoleType(long _) => RefreshTabVisibility(); // Generado de forma automatica

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Evalúa las reglas ShowWhenProperty de pestañas y delega RefreshFieldVisibility().
    /// </summary>
    public void RefreshTabVisibility() // Generado de forma automatica
    {
        var tabs = FindFirst<TabContainer>(this);
        if (tabs != null)
        {
            int tabCount = tabs.GetTabCount();
            for (int i = 0; i < tabCount; i++)
                tabs.SetTabHidden(i, false);
            {
                int tabIdx = FindTabIndexByNodeName(tabs, "Personaje Principal");
                if (tabIdx >= 0)
                {
                    bool visible = false;
                    {
                        var opt = FindNodeByName<OptionButton>(this, "Opt_characterType");
                        if (opt != null && opt.Selected >= 0)
                        {
                            long currentVal = opt.GetItemId(opt.Selected);
                            long[] allowed = new long[] { 0L };
                            if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;
                        }
                    }
                    tabs.SetTabHidden(tabIdx, !visible);
                }
            }
            {
                int tabIdx = FindTabIndexByNodeName(tabs, "Constructor");
                if (tabIdx >= 0)
                {
                    bool visible = false;
                    {
                        var opt = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
                        if (opt != null && opt.Selected >= 0)
                        {
                            long currentVal = opt.GetItemId(opt.Selected);
                            long[] allowed = new long[] { 1L };
                            if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;
                        }
                    }
                    tabs.SetTabHidden(tabIdx, !visible);
                }
            }
            {
                int tabIdx = FindTabIndexByNodeName(tabs, "Guerrero");
                if (tabIdx >= 0)
                {
                    bool visible = false;
                    {
                        var opt = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
                        if (opt != null && opt.Selected >= 0)
                        {
                            long currentVal = opt.GetItemId(opt.Selected);
                            long[] allowed = new long[] { 2L };
                            if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;
                        }
                    }
                    tabs.SetTabHidden(tabIdx, !visible);
                }
            }
            {
                int tabIdx = FindTabIndexByNodeName(tabs, "Arquero");
                if (tabIdx >= 0)
                {
                    bool visible = false;
                    {
                        var opt = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
                        if (opt != null && opt.Selected >= 0)
                        {
                            long currentVal = opt.GetItemId(opt.Selected);
                            long[] allowed = new long[] { 3L };
                            if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;
                        }
                    }
                    tabs.SetTabHidden(tabIdx, !visible);
                }
            }
            {
                int tabIdx = FindTabIndexByNodeName(tabs, "Recolector");
                if (tabIdx >= 0)
                {
                    bool visible = false;
                    {
                        var opt = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
                        if (opt != null && opt.Selected >= 0)
                        {
                            long currentVal = opt.GetItemId(opt.Selected);
                            long[] allowed = new long[] { 4L };
                            if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;
                        }
                    }
                    tabs.SetTabHidden(tabIdx, !visible);
                }
            }
            if (tabs.CurrentTab >= 0 && tabs.CurrentTab < tabCount && tabs.IsTabHidden(tabs.CurrentTab))
            {
                for (int i = 0; i < tabCount; i++)
                {
                    if (!tabs.IsTabHidden(i))
                    {
                        tabs.CurrentTab = i;
                        break;
                    }
                }
            }
        }

        RefreshFieldVisibility();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Evalúa las reglas VisibleWhenProperty para mostrar u ocultar campos o bloques individuales.
    /// </summary>
    public void RefreshFieldVisibility() // Generado de forma automatica
    {
        {
            bool visible = false;
            var optCtrl = FindNodeByName<OptionButton>(this, "Opt_characterType");
            if (optCtrl != null && optCtrl.Selected >= 0)
            {
                long currentVal = optCtrl.GetItemId(optCtrl.Selected);
                long[] allowed = new long[] { 3L, 2L };
                visible = Array.IndexOf(allowed, currentVal) >= 0;
            }
            var lblTarget = FindNodeByName<Label>(this, "Lbl_unitRoleType");
            var ctrlTarget = FindNodeByName<OptionButton>(this, "Opt_unitRoleType");
            if (lblTarget != null) lblTarget.Visible = visible;
            if (ctrlTarget != null) ctrlTarget.Visible = visible;
        }
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Busca el índice de pestaña en TabContainer según el nombre del nodo hijo.
    /// </summary>
    private static int FindTabIndexByNodeName(TabContainer tabs, string nodeName) // Generado de forma automatica
    {
        if (tabs == null || string.IsNullOrEmpty(nodeName)) return -1;
        int count = tabs.GetTabCount();
        for (int i = 0; i < count; i++)
        {
            var tabCtrl = tabs.GetTabControl(i);
            if (tabCtrl != null && tabCtrl.Name == nodeName)
                return i;
        }
        return -1;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Limpia todas las filas generadas para la lista 'bonusDataArray'.
    /// </summary>
    public void ClearRows_bonusDataArray() // Generado de forma automatica
    {
        _listRows_bonusDataArray.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_bonusDataArray_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Agrega una fila vacía por defecto a la lista 'bonusDataArray'.
    /// </summary>
    private void OnAdd_bonusDataArray() => AddRow_bonusDataArray(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData)); // Generado de forma automatica

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Crea y agrega una fila editable para 'bonusDataArray' con un valor inicial opcional.
    /// </summary>
    public void AddRow_bonusDataArray(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData existingItem = default) // Generado de forma automatica
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_bonusDataArray_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_type", Text = "type", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_type = new OptionButton { Name = "Opt_type", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_type.AddItem("DURABILITY", 0);
        ctrl_type.AddItem("VELOCITY_ATTACK", 1);
        ctrl_type.AddItem("SPACE_BAG", 2);
        ctrl_type.AddItem("VELOCITY_MOVE", 3);
        ctrl_type.AddItem("RANGO_ATAQUE_EDIFICIOS", 4);
        ctrl_type.AddItem("VELOCIDAD_PROYECTIL", 5);
        { int idx = ctrl_type.GetItemIndex((int)existingItem.type); if (idx >= 0) ctrl_type.Select(idx); }
        row.AddChild(ctrl_type);
        row.AddChild(new Label { Name = "RowLbl_value", Text = "value", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_value = new SpinBox { Name = "Spin_value", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_value.Value = Convert.ToDouble(existingItem.value, CultureInfo.InvariantCulture);
        row.AddChild(ctrl_value);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_bonusDataArray.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_bonusDataArray.Add(row);
        rowsContainer.AddChild(row);
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Recolecta los elementos actuales de la lista 'bonusDataArray' desde la UI.
    /// </summary>
    public List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData> Collect_bonusDataArray() // Generado de forma automatica
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData>();
        for (int i = _listRows_bonusDataArray.Count - 1; i >= 0; i--)
        {
            var r = _listRows_bonusDataArray[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_bonusDataArray.RemoveAt(i);
        }
        foreach (var row in _listRows_bonusDataArray)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData();
            var ctrl_type = FindNodeByName<OptionButton>(row, "Opt_type");
            if (ctrl_type != null) obj.type = (BonusType)ctrl_type.GetSelectedId();
            var ctrl_value = FindNodeByName<SpinBox>(row, "Spin_value");
            if (ctrl_value != null) obj.value = (float)ctrl_value.Value;
            items.Add(obj);
        }
        return items;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Limpia todas las filas generadas para la lista 'damageDataArray'.
    /// </summary>
    public void ClearRows_damageDataArray() // Generado de forma automatica
    {
        _listRows_damageDataArray.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_damageDataArray_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Agrega una fila vacía por defecto a la lista 'damageDataArray'.
    /// </summary>
    private void OnAdd_damageDataArray() => AddRow_damageDataArray(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData)); // Generado de forma automatica

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Crea y agrega una fila editable para 'damageDataArray' con un valor inicial opcional.
    /// </summary>
    public void AddRow_damageDataArray(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData existingItem = default) // Generado de forma automatica
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_damageDataArray_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_type", Text = "type", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_type = new OptionButton { Name = "Opt_type", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_type.AddItem("BASE", 0);
        ctrl_type.AddItem("AIR", 1);
        ctrl_type.AddItem("WATER", 2);
        ctrl_type.AddItem("DARK", 3);
        ctrl_type.AddItem("LIGHT", 4);
        ctrl_type.AddItem("FIRE", 5);
        ctrl_type.AddItem("EARTH", 6);
        { int idx = ctrl_type.GetItemIndex((int)existingItem.type); if (idx >= 0) ctrl_type.Select(idx); }
        row.AddChild(ctrl_type);
        row.AddChild(new Label { Name = "RowLbl_value", Text = "value", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_value = new SpinBox { Name = "Spin_value", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_value.Value = Convert.ToDouble(existingItem.value, CultureInfo.InvariantCulture);
        row.AddChild(ctrl_value);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_damageDataArray.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_damageDataArray.Add(row);
        rowsContainer.AddChild(row);
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Recolecta los elementos actuales de la lista 'damageDataArray' desde la UI.
    /// </summary>
    public List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData> Collect_damageDataArray() // Generado de forma automatica
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData>();
        for (int i = _listRows_damageDataArray.Count - 1; i >= 0; i--)
        {
            var r = _listRows_damageDataArray[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_damageDataArray.RemoveAt(i);
        }
        foreach (var row in _listRows_damageDataArray)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData();
            var ctrl_type = FindNodeByName<OptionButton>(row, "Opt_type");
            if (ctrl_type != null) obj.type = (ElementType)ctrl_type.GetSelectedId();
            var ctrl_value = FindNodeByName<SpinBox>(row, "Spin_value");
            if (ctrl_value != null) obj.value = (float)ctrl_value.Value;
            items.Add(obj);
        }
        return items;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Limpia todas las filas generadas para la lista 'defenseDataArray'.
    /// </summary>
    public void ClearRows_defenseDataArray() // Generado de forma automatica
    {
        _listRows_defenseDataArray.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_defenseDataArray_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Agrega una fila vacía por defecto a la lista 'defenseDataArray'.
    /// </summary>
    private void OnAdd_defenseDataArray() => AddRow_defenseDataArray(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData)); // Generado de forma automatica

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Crea y agrega una fila editable para 'defenseDataArray' con un valor inicial opcional.
    /// </summary>
    public void AddRow_defenseDataArray(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData existingItem = default) // Generado de forma automatica
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_defenseDataArray_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_type", Text = "type", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_type = new OptionButton { Name = "Opt_type", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_type.AddItem("BASE", 0);
        ctrl_type.AddItem("AIR", 1);
        ctrl_type.AddItem("WATER", 2);
        ctrl_type.AddItem("DARK", 3);
        ctrl_type.AddItem("LIGHT", 4);
        ctrl_type.AddItem("FIRE", 5);
        ctrl_type.AddItem("EARTH", 6);
        { int idx = ctrl_type.GetItemIndex((int)existingItem.type); if (idx >= 0) ctrl_type.Select(idx); }
        row.AddChild(ctrl_type);
        row.AddChild(new Label { Name = "RowLbl_value", Text = "value", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_value = new SpinBox { Name = "Spin_value", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_value.Value = Convert.ToDouble(existingItem.value, CultureInfo.InvariantCulture);
        row.AddChild(ctrl_value);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_defenseDataArray.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_defenseDataArray.Add(row);
        rowsContainer.AddChild(row);
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Recolecta los elementos actuales de la lista 'defenseDataArray' desde la UI.
    /// </summary>
    public List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData> Collect_defenseDataArray() // Generado de forma automatica
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData>();
        for (int i = _listRows_defenseDataArray.Count - 1; i >= 0; i--)
        {
            var r = _listRows_defenseDataArray[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_defenseDataArray.RemoveAt(i);
        }
        foreach (var row in _listRows_defenseDataArray)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData();
            var ctrl_type = FindNodeByName<OptionButton>(row, "Opt_type");
            if (ctrl_type != null) obj.type = (ElementType)ctrl_type.GetSelectedId();
            var ctrl_value = FindNodeByName<SpinBox>(row, "Spin_value");
            if (ctrl_value != null) obj.value = (float)ctrl_value.Value;
            items.Add(obj);
        }
        return items;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Limpia todas las filas generadas para la lista 'statsDataArray'.
    /// </summary>
    public void ClearRows_statsDataArray() // Generado de forma automatica
    {
        _listRows_statsDataArray.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_statsDataArray_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Agrega una fila vacía por defecto a la lista 'statsDataArray'.
    /// </summary>
    private void OnAdd_statsDataArray() => AddRow_statsDataArray(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.StatsData)); // Generado de forma automatica

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Crea y agrega una fila editable para 'statsDataArray' con un valor inicial opcional.
    /// </summary>
    public void AddRow_statsDataArray(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.StatsData existingItem = default) // Generado de forma automatica
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_statsDataArray_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_type", Text = "type", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_type = new OptionButton { Name = "Opt_type", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_type.AddItem("AGILITY", 0);
        ctrl_type.AddItem("STRENGTH", 1);
        ctrl_type.AddItem("INTELIGENCI", 2);
        { int idx = ctrl_type.GetItemIndex((int)existingItem.type); if (idx >= 0) ctrl_type.Select(idx); }
        row.AddChild(ctrl_type);
        row.AddChild(new Label { Name = "RowLbl_value", Text = "value", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_value = new SpinBox { Name = "Spin_value", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_value.Value = Convert.ToDouble(existingItem.value, CultureInfo.InvariantCulture);
        row.AddChild(ctrl_value);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_statsDataArray.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_statsDataArray.Add(row);
        rowsContainer.AddChild(row);
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Recolecta los elementos actuales de la lista 'statsDataArray' desde la UI.
    /// </summary>
    public List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.StatsData> Collect_statsDataArray() // Generado de forma automatica
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.StatsData>();
        for (int i = _listRows_statsDataArray.Count - 1; i >= 0; i--)
        {
            var r = _listRows_statsDataArray[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_statsDataArray.RemoveAt(i);
        }
        foreach (var row in _listRows_statsDataArray)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.StatsData();
            var ctrl_type = FindNodeByName<OptionButton>(row, "Opt_type");
            if (ctrl_type != null) obj.type = (StatsType)ctrl_type.GetSelectedId();
            var ctrl_value = FindNodeByName<SpinBox>(row, "Spin_value");
            if (ctrl_value != null) obj.value = (int)Math.Round(ctrl_value.Value);
            items.Add(obj);
        }
        return items;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Busca recursivamente un nodo hijo por su nombre exacto y tipo.
    /// </summary>
    private static T FindNodeByName<T>(Node root, string name) where T : Node // Generado de forma automatica
    {
        if (root == null || string.IsNullOrEmpty(name)) return null;
        if (root.Name == name && root is T match) return match;
        foreach (Node child in root.GetChildren())
        {
            var found = FindNodeByName<T>(child, name);
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Busca recursivamente un nodo hijo cuyo nombre comience con el prefijo indicado.
    /// </summary>
    private static T FindNodeByPrefix<T>(Node root, string prefix) where T : Node // Generado de forma automatica
    {
        if (root == null || string.IsNullOrEmpty(prefix)) return null;
        if (root is T match && root.Name.ToString().StartsWith(prefix, StringComparison.Ordinal)) return match;
        foreach (Node child in root.GetChildren())
        {
            var found = FindNodeByPrefix<T>(child, prefix);
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Busca recursivamente el primer nodo descendiente del tipo especificado.
    /// </summary>
    private static T FindFirst<T>(Node root) where T : Node // Generado de forma automatica
    {
        if (root == null) return null;
        if (root is T match) return match;
        foreach (Node child in root.GetChildren())
        {
            var found = FindFirst<T>(child);
            if (found != null) return found;
        }
        return null;
    }
}
