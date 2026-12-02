// AUTO-GENERATED FILE. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using GodotEcsArch.sources.WindowsDataBase;

public partial class WindowCustomCharacter : Window
{
    private GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData _currentData = new();
    public GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData CurrentData => _currentData;
    public event Action<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData> DataSaved;
    public event Action<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData> DataDeleted;
    private readonly List<HBoxContainer> _listRows_ConstructionCost = new();
    private readonly List<HBoxContainer> _listRows_OperationCost = new();
    private readonly List<HBoxContainer> _listRows_Outputs = new();
    private readonly List<HBoxContainer> _listRows_StorageRules = new();
    private readonly List<HBoxContainer> _listRows_AttackPowers = new();
    private readonly List<HBoxContainer> _listRows_DefensePowers = new();
    private readonly List<HBoxContainer> _listRows_BonusPowers = new();
    private readonly List<HBoxContainer> _listRows_AllowedResourceNodeIds = new();

    public void SetData(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData data)
    {
        _currentData = data ?? new GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData();
        {
            var ctrl_IdTileSpriteNormal = FindNodeByName<SpinBox>(this, "Spin_IdTileSpriteNormal");
            if (ctrl_IdTileSpriteNormal != null)
            {
                ctrl_IdTileSpriteNormal.Value = Convert.ToDouble(_currentData.IdTileSpriteNormal, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_IdTileSpriteDestruccion = FindNodeByName<SpinBox>(this, "Spin_IdTileSpriteDestruccion");
            if (ctrl_IdTileSpriteDestruccion != null)
            {
                ctrl_IdTileSpriteDestruccion.Value = Convert.ToDouble(_currentData.IdTileSpriteDestruccion, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_IdTileSpriteConstruccion = FindNodeByName<SpinBox>(this, "Spin_IdTileSpriteConstruccion");
            if (ctrl_IdTileSpriteConstruccion != null)
            {
                ctrl_IdTileSpriteConstruccion.Value = Convert.ToDouble(_currentData.IdTileSpriteConstruccion, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_IdBuildingUpgrade = FindNodeByName<SpinBox>(this, "Spin_IdBuildingUpgrade");
            if (ctrl_IdBuildingUpgrade != null)
            {
                ctrl_IdBuildingUpgrade.Value = Convert.ToDouble(_currentData.IdBuildingUpgrade, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_Level = FindNodeByName<SpinBox>(this, "Spin_Level");
            if (ctrl_Level != null)
            {
                ctrl_Level.Value = Convert.ToDouble(_currentData.Level, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_Description = FindNodeByName<LineEdit>(this, "Input_Description");
            if (ctrl_Description != null)
            {
                ctrl_Description.Text = _currentData.Description?.ToString() ?? string.Empty;
            }
        }
        {
            var ctrl_BuildingType = FindNodeByName<OptionButton>(this, "Opt_BuildingType");
            if (ctrl_BuildingType != null)
            {
                { int idx = ctrl_BuildingType.GetItemIndex((int)_currentData.BuildingType); if (idx >= 0) ctrl_BuildingType.Select(idx); }
            }
        }
        {
            var ctrl_TimeToBuild = FindNodeByName<SpinBox>(this, "Spin_TimeToBuild");
            if (ctrl_TimeToBuild != null)
            {
                ctrl_TimeToBuild.Value = Convert.ToDouble(_currentData.TimeToBuild, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_MaxHealth = FindNodeByName<SpinBox>(this, "Spin_MaxHealth");
            if (ctrl_MaxHealth != null)
            {
                ctrl_MaxHealth.Value = Convert.ToDouble(_currentData.MaxHealth, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_IdProjectile = FindNodeByName<SpinBox>(this, "Spin_IdProjectile");
            if (ctrl_IdProjectile != null)
            {
                ctrl_IdProjectile.Value = Convert.ToDouble(_currentData.IdProjectile, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_AttackRange = FindNodeByName<SpinBox>(this, "Spin_AttackRange");
            if (ctrl_AttackRange != null)
            {
                ctrl_AttackRange.Value = Convert.ToDouble(_currentData.AttackRange, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_AttackCooldown = FindNodeByName<SpinBox>(this, "Spin_AttackCooldown");
            if (ctrl_AttackCooldown != null)
            {
                ctrl_AttackCooldown.Value = Convert.ToDouble(_currentData.AttackCooldown, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_TerritoryRadius = FindNodeByName<SpinBox>(this, "Spin_TerritoryRadius");
            if (ctrl_TerritoryRadius != null)
            {
                ctrl_TerritoryRadius.Value = Convert.ToDouble(_currentData.TerritoryRadius, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_VisionRadius = FindNodeByName<SpinBox>(this, "Spin_VisionRadius");
            if (ctrl_VisionRadius != null)
            {
                ctrl_VisionRadius.Value = Convert.ToDouble(_currentData.VisionRadius, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_RequiresTerritoryConnection = FindNodeByName<CheckBox>(this, "Chk_RequiresTerritoryConnection");
            if (ctrl_RequiresTerritoryConnection != null)
            {
                ctrl_RequiresTerritoryConnection.ButtonPressed = _currentData.RequiresTerritoryConnection;
            }
        }
        {
            var ctrl_BlueprintId = FindNodeByName<SpinBox>(this, "Spin_BlueprintId");
            if (ctrl_BlueprintId != null)
            {
                ctrl_BlueprintId.Value = Convert.ToDouble(_currentData.BlueprintId, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_MasteryRequired = FindNodeByName<SpinBox>(this, "Spin_MasteryRequired");
            if (ctrl_MasteryRequired != null)
            {
                ctrl_MasteryRequired.Value = Convert.ToDouble(_currentData.MasteryRequired, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_SynthesisInputCount = FindNodeByName<SpinBox>(this, "Spin_SynthesisInputCount");
            if (ctrl_SynthesisInputCount != null)
            {
                ctrl_SynthesisInputCount.Value = Convert.ToDouble(_currentData.SynthesisInputCount, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_PopulationCapBonus = FindNodeByName<SpinBox>(this, "Spin_PopulationCapBonus");
            if (ctrl_PopulationCapBonus != null)
            {
                ctrl_PopulationCapBonus.Value = Convert.ToDouble(_currentData.PopulationCapBonus, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_TowerSupportCapacity = FindNodeByName<SpinBox>(this, "Spin_TowerSupportCapacity");
            if (ctrl_TowerSupportCapacity != null)
            {
                ctrl_TowerSupportCapacity.Value = Convert.ToDouble(_currentData.TowerSupportCapacity, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_TowerSupportCost = FindNodeByName<SpinBox>(this, "Spin_TowerSupportCost");
            if (ctrl_TowerSupportCost != null)
            {
                ctrl_TowerSupportCost.Value = Convert.ToDouble(_currentData.TowerSupportCost, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_RequiresResourceNode = FindNodeByName<CheckBox>(this, "Chk_RequiresResourceNode");
            if (ctrl_RequiresResourceNode != null)
            {
                ctrl_RequiresResourceNode.ButtonPressed = _currentData.RequiresResourceNode;
            }
        }
        {
            var ctrl_ExtractionSpeedMultiplier = FindNodeByName<SpinBox>(this, "Spin_ExtractionSpeedMultiplier");
            if (ctrl_ExtractionSpeedMultiplier != null)
            {
                ctrl_ExtractionSpeedMultiplier.Value = Convert.ToDouble(_currentData.ExtractionSpeedMultiplier, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_IsPassableForAllies = FindNodeByName<CheckBox>(this, "Chk_IsPassableForAllies");
            if (ctrl_IsPassableForAllies != null)
            {
                ctrl_IsPassableForAllies.ButtonPressed = _currentData.IsPassableForAllies;
            }
        }
        {
            var ctrl_SupportRadius = FindNodeByName<SpinBox>(this, "Spin_SupportRadius");
            if (ctrl_SupportRadius != null)
            {
                ctrl_SupportRadius.Value = Convert.ToDouble(_currentData.SupportRadius, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_HealOrRepairPerSecond = FindNodeByName<SpinBox>(this, "Spin_HealOrRepairPerSecond");
            if (ctrl_HealOrRepairPerSecond != null)
            {
                ctrl_HealOrRepairPerSecond.Value = Convert.ToDouble(_currentData.HealOrRepairPerSecond, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_name = FindNodeByName<LineEdit>(this, "Input_name");
            if (ctrl_name != null)
            {
                ctrl_name.Text = _currentData.name?.ToString() ?? string.Empty;
            }
        }
        ClearRows_ConstructionCost();
        if (_currentData.ConstructionCost != null)
        {
            foreach (var item in _currentData.ConstructionCost)
                AddRow_ConstructionCost(item);
        }
        ClearRows_OperationCost();
        if (_currentData.OperationCost != null)
        {
            foreach (var item in _currentData.OperationCost)
                AddRow_OperationCost(item);
        }
        ClearRows_Outputs();
        if (_currentData.Outputs != null)
        {
            foreach (var item in _currentData.Outputs)
                AddRow_Outputs(item);
        }
        ClearRows_StorageRules();
        if (_currentData.StorageRules != null)
        {
            foreach (var item in _currentData.StorageRules)
                AddRow_StorageRules(item);
        }
        ClearRows_AttackPowers();
        if (_currentData.AttackPowers != null)
        {
            foreach (var item in _currentData.AttackPowers)
                AddRow_AttackPowers(item);
        }
        ClearRows_DefensePowers();
        if (_currentData.DefensePowers != null)
        {
            foreach (var item in _currentData.DefensePowers)
                AddRow_DefensePowers(item);
        }
        ClearRows_BonusPowers();
        if (_currentData.BonusPowers != null)
        {
            foreach (var item in _currentData.BonusPowers)
                AddRow_BonusPowers(item);
        }
        ClearRows_AllowedResourceNodeIds();
        if (_currentData.AllowedResourceNodeIds != null)
        {
            foreach (var item in _currentData.AllowedResourceNodeIds)
                AddRow_AllowedResourceNodeIds(item);
        }
        RefreshTabVisibility();
    }

    public GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData SaveData()
    {
        _currentData ??= new GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData();
        {
            var ctrl_IdTileSpriteNormal = FindNodeByName<SpinBox>(this, "Spin_IdTileSpriteNormal");
            if (ctrl_IdTileSpriteNormal != null)
                _currentData.IdTileSpriteNormal = (long)Math.Round(ctrl_IdTileSpriteNormal.Value);
        }
        {
            var ctrl_IdTileSpriteDestruccion = FindNodeByName<SpinBox>(this, "Spin_IdTileSpriteDestruccion");
            if (ctrl_IdTileSpriteDestruccion != null)
                _currentData.IdTileSpriteDestruccion = (long)Math.Round(ctrl_IdTileSpriteDestruccion.Value);
        }
        {
            var ctrl_IdTileSpriteConstruccion = FindNodeByName<SpinBox>(this, "Spin_IdTileSpriteConstruccion");
            if (ctrl_IdTileSpriteConstruccion != null)
                _currentData.IdTileSpriteConstruccion = (long)Math.Round(ctrl_IdTileSpriteConstruccion.Value);
        }
        {
            var ctrl_IdBuildingUpgrade = FindNodeByName<SpinBox>(this, "Spin_IdBuildingUpgrade");
            if (ctrl_IdBuildingUpgrade != null)
                _currentData.IdBuildingUpgrade = (long)Math.Round(ctrl_IdBuildingUpgrade.Value);
        }
        {
            var ctrl_Level = FindNodeByName<SpinBox>(this, "Spin_Level");
            if (ctrl_Level != null)
                _currentData.Level = (int)Math.Round(ctrl_Level.Value);
        }
        {
            var ctrl_Description = FindNodeByName<LineEdit>(this, "Input_Description");
            if (ctrl_Description != null)
                _currentData.Description = ctrl_Description.Text;
        }
        {
            var ctrl_BuildingType = FindNodeByName<OptionButton>(this, "Opt_BuildingType");
            if (ctrl_BuildingType != null)
                _currentData.BuildingType = (GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingType)ctrl_BuildingType.GetSelectedId();
        }
        {
            var ctrl_TimeToBuild = FindNodeByName<SpinBox>(this, "Spin_TimeToBuild");
            if (ctrl_TimeToBuild != null)
                _currentData.TimeToBuild = (float)ctrl_TimeToBuild.Value;
        }
        {
            var ctrl_MaxHealth = FindNodeByName<SpinBox>(this, "Spin_MaxHealth");
            if (ctrl_MaxHealth != null)
                _currentData.MaxHealth = (int)Math.Round(ctrl_MaxHealth.Value);
        }
        {
            var ctrl_IdProjectile = FindNodeByName<SpinBox>(this, "Spin_IdProjectile");
            if (ctrl_IdProjectile != null)
                _currentData.IdProjectile = (int)Math.Round(ctrl_IdProjectile.Value);
        }
        {
            var ctrl_AttackRange = FindNodeByName<SpinBox>(this, "Spin_AttackRange");
            if (ctrl_AttackRange != null)
                _currentData.AttackRange = (float)ctrl_AttackRange.Value;
        }
        {
            var ctrl_AttackCooldown = FindNodeByName<SpinBox>(this, "Spin_AttackCooldown");
            if (ctrl_AttackCooldown != null)
                _currentData.AttackCooldown = (float)ctrl_AttackCooldown.Value;
        }
        {
            var ctrl_TerritoryRadius = FindNodeByName<SpinBox>(this, "Spin_TerritoryRadius");
            if (ctrl_TerritoryRadius != null)
                _currentData.TerritoryRadius = (float)ctrl_TerritoryRadius.Value;
        }
        {
            var ctrl_VisionRadius = FindNodeByName<SpinBox>(this, "Spin_VisionRadius");
            if (ctrl_VisionRadius != null)
                _currentData.VisionRadius = (float)ctrl_VisionRadius.Value;
        }
        {
            var ctrl_RequiresTerritoryConnection = FindNodeByName<CheckBox>(this, "Chk_RequiresTerritoryConnection");
            if (ctrl_RequiresTerritoryConnection != null)
                _currentData.RequiresTerritoryConnection = ctrl_RequiresTerritoryConnection.ButtonPressed;
        }
        {
            var ctrl_BlueprintId = FindNodeByName<SpinBox>(this, "Spin_BlueprintId");
            if (ctrl_BlueprintId != null)
                _currentData.BlueprintId = (long)Math.Round(ctrl_BlueprintId.Value);
        }
        {
            var ctrl_MasteryRequired = FindNodeByName<SpinBox>(this, "Spin_MasteryRequired");
            if (ctrl_MasteryRequired != null)
                _currentData.MasteryRequired = (int)Math.Round(ctrl_MasteryRequired.Value);
        }
        {
            var ctrl_SynthesisInputCount = FindNodeByName<SpinBox>(this, "Spin_SynthesisInputCount");
            if (ctrl_SynthesisInputCount != null)
                _currentData.SynthesisInputCount = (int)Math.Round(ctrl_SynthesisInputCount.Value);
        }
        {
            var ctrl_PopulationCapBonus = FindNodeByName<SpinBox>(this, "Spin_PopulationCapBonus");
            if (ctrl_PopulationCapBonus != null)
                _currentData.PopulationCapBonus = (int)Math.Round(ctrl_PopulationCapBonus.Value);
        }
        {
            var ctrl_TowerSupportCapacity = FindNodeByName<SpinBox>(this, "Spin_TowerSupportCapacity");
            if (ctrl_TowerSupportCapacity != null)
                _currentData.TowerSupportCapacity = (int)Math.Round(ctrl_TowerSupportCapacity.Value);
        }
        {
            var ctrl_TowerSupportCost = FindNodeByName<SpinBox>(this, "Spin_TowerSupportCost");
            if (ctrl_TowerSupportCost != null)
                _currentData.TowerSupportCost = (int)Math.Round(ctrl_TowerSupportCost.Value);
        }
        {
            var ctrl_RequiresResourceNode = FindNodeByName<CheckBox>(this, "Chk_RequiresResourceNode");
            if (ctrl_RequiresResourceNode != null)
                _currentData.RequiresResourceNode = ctrl_RequiresResourceNode.ButtonPressed;
        }
        {
            var ctrl_ExtractionSpeedMultiplier = FindNodeByName<SpinBox>(this, "Spin_ExtractionSpeedMultiplier");
            if (ctrl_ExtractionSpeedMultiplier != null)
                _currentData.ExtractionSpeedMultiplier = (float)ctrl_ExtractionSpeedMultiplier.Value;
        }
        {
            var ctrl_IsPassableForAllies = FindNodeByName<CheckBox>(this, "Chk_IsPassableForAllies");
            if (ctrl_IsPassableForAllies != null)
                _currentData.IsPassableForAllies = ctrl_IsPassableForAllies.ButtonPressed;
        }
        {
            var ctrl_SupportRadius = FindNodeByName<SpinBox>(this, "Spin_SupportRadius");
            if (ctrl_SupportRadius != null)
                _currentData.SupportRadius = (float)ctrl_SupportRadius.Value;
        }
        {
            var ctrl_HealOrRepairPerSecond = FindNodeByName<SpinBox>(this, "Spin_HealOrRepairPerSecond");
            if (ctrl_HealOrRepairPerSecond != null)
                _currentData.HealOrRepairPerSecond = (float)ctrl_HealOrRepairPerSecond.Value;
        }
        {
            var ctrl_name = FindNodeByName<LineEdit>(this, "Input_name");
            if (ctrl_name != null)
                _currentData.name = ctrl_name.Text;
        }
        _currentData.ConstructionCost = Collect_ConstructionCost();
        _currentData.OperationCost = Collect_OperationCost();
        _currentData.Outputs = Collect_Outputs();
        _currentData.StorageRules = Collect_StorageRules();
        _currentData.AttackPowers = Collect_AttackPowers();
        _currentData.DefensePowers = Collect_DefensePowers();
        _currentData.BonusPowers = Collect_BonusPowers();
        _currentData.AllowedResourceNodeIds = Collect_AllowedResourceNodeIds();
        DataBaseManager.Instance.InsertUpdate(_currentData);
        return _currentData;
    }

    public void InitializeListAddButtons()
    {
        var btnAdd_ConstructionCost = FindNodeByName<Button>(this, "BtnAdd_ConstructionCost");
        if (btnAdd_ConstructionCost != null)
            btnAdd_ConstructionCost.Pressed += OnAdd_ConstructionCost;
        var btnAdd_OperationCost = FindNodeByName<Button>(this, "BtnAdd_OperationCost");
        if (btnAdd_OperationCost != null)
            btnAdd_OperationCost.Pressed += OnAdd_OperationCost;
        var btnAdd_Outputs = FindNodeByName<Button>(this, "BtnAdd_Outputs");
        if (btnAdd_Outputs != null)
            btnAdd_Outputs.Pressed += OnAdd_Outputs;
        var btnAdd_StorageRules = FindNodeByName<Button>(this, "BtnAdd_StorageRules");
        if (btnAdd_StorageRules != null)
            btnAdd_StorageRules.Pressed += OnAdd_StorageRules;
        var btnAdd_AttackPowers = FindNodeByName<Button>(this, "BtnAdd_AttackPowers");
        if (btnAdd_AttackPowers != null)
            btnAdd_AttackPowers.Pressed += OnAdd_AttackPowers;
        var btnAdd_DefensePowers = FindNodeByName<Button>(this, "BtnAdd_DefensePowers");
        if (btnAdd_DefensePowers != null)
            btnAdd_DefensePowers.Pressed += OnAdd_DefensePowers;
        var btnAdd_BonusPowers = FindNodeByName<Button>(this, "BtnAdd_BonusPowers");
        if (btnAdd_BonusPowers != null)
            btnAdd_BonusPowers.Pressed += OnAdd_BonusPowers;
        var btnAdd_AllowedResourceNodeIds = FindNodeByName<Button>(this, "BtnAdd_AllowedResourceNodeIds");
        if (btnAdd_AllowedResourceNodeIds != null)
            btnAdd_AllowedResourceNodeIds.Pressed += OnAdd_AllowedResourceNodeIds;

        var btnSaveForm = FindNodeByName<Button>(this, "BtnSaveForm");
        if (btnSaveForm != null)
            btnSaveForm.Pressed += OnSaveFormPressed;

        var btnDeleteForm = FindNodeByName<Button>(this, "BtnDeleteForm");
        if (btnDeleteForm != null)
            btnDeleteForm.Pressed += OnDeleteFormPressed;
    }

    private void OnSaveFormPressed()
    {
        var saved = SaveData();
        DataSaved?.Invoke(saved);
    }

    private void OnDeleteFormPressed()
    {
        if (_currentData != null)
        {
            if (_currentData.id != 0)
                DataBaseManager.Instance.RemoveDirectById<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData>(_currentData.id);
            var deleted = _currentData;
            SetData(new GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData());
            DataDeleted?.Invoke(deleted);
        }
    }

    public void InitializeTabVisibility()
    {
        var opt_BuildingType = FindNodeByName<OptionButton>(this, "Opt_BuildingType");
        if (opt_BuildingType != null)
            opt_BuildingType.ItemSelected += OnConditionChanged_BuildingType;
        RefreshTabVisibility();
    }

    private void OnConditionChanged_BuildingType(long _) => RefreshTabVisibility();

    public void RefreshTabVisibility()
    {
        var tabs = FindFirst<TabContainer>(this);
        if (tabs == null) return;
        int tabCount = tabs.GetTabCount();
        for (int i = 0; i < tabCount; i++)
            tabs.SetTabHidden(i, false);
        {
            int tabIdx = FindTabIndexByNodeName(tabs, "Combate Y Salud");
            if (tabIdx >= 0)
            {
                bool visible = false;
                {
                    var opt = FindNodeByName<OptionButton>(this, "Opt_BuildingType");
                    if (opt != null && opt.Selected >= 0)
                    {
                        long currentVal = opt.GetSelectedId();
                        long[] allowed = new long[] { 9L };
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

    private static int FindTabIndexByNodeName(TabContainer tabs, string nodeName)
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

    public void ClearRows_ConstructionCost()
    {
        _listRows_ConstructionCost.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_ConstructionCost_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_ConstructionCost() => AddRow_ConstructionCost(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput));

    public void AddRow_ConstructionCost(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_ConstructionCost_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_CostInputType", Text = "CostInputType", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_CostInputType = new OptionButton { Name = "Opt_CostInputType", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_CostInputType.AddItem("Recurso", 0);
        ctrl_CostInputType.AddItem("Material", 1);
        if (existingItem != null)
        {
            { int idx = ctrl_CostInputType.GetItemIndex((int)existingItem.CostInputType); if (idx >= 0) ctrl_CostInputType.Select(idx); }
        }
        row.AddChild(ctrl_CostInputType);
        row.AddChild(new Label { Name = "RowLbl_Amount", Text = "Amount", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Amount = new SpinBox { Name = "Spin_Amount", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Amount.Value = Convert.ToDouble(existingItem.Amount, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Amount);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_ConstructionCost.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_ConstructionCost.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput> Collect_ConstructionCost()
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput>();
        for (int i = _listRows_ConstructionCost.Count - 1; i >= 0; i--)
        {
            var r = _listRows_ConstructionCost[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_ConstructionCost.RemoveAt(i);
        }
        foreach (var row in _listRows_ConstructionCost)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput();
            var ctrl_Id = FindNodeByName<SpinBox>(row, "Spin_Id");
            if (ctrl_Id != null) obj.Id = (long)Math.Round(ctrl_Id.Value);
            var ctrl_CostInputType = FindNodeByName<OptionButton>(row, "Opt_CostInputType");
            if (ctrl_CostInputType != null) obj.CostInputType = (GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceType)ctrl_CostInputType.GetSelectedId();
            var ctrl_Amount = FindNodeByName<SpinBox>(row, "Spin_Amount");
            if (ctrl_Amount != null) obj.Amount = (int)Math.Round(ctrl_Amount.Value);
            items.Add(obj);
        }
        return items;
    }

    public void ClearRows_OperationCost()
    {
        _listRows_OperationCost.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_OperationCost_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_OperationCost() => AddRow_OperationCost(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput));

    public void AddRow_OperationCost(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_OperationCost_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_CostInputType", Text = "CostInputType", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_CostInputType = new OptionButton { Name = "Opt_CostInputType", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_CostInputType.AddItem("Recurso", 0);
        ctrl_CostInputType.AddItem("Material", 1);
        if (existingItem != null)
        {
            { int idx = ctrl_CostInputType.GetItemIndex((int)existingItem.CostInputType); if (idx >= 0) ctrl_CostInputType.Select(idx); }
        }
        row.AddChild(ctrl_CostInputType);
        row.AddChild(new Label { Name = "RowLbl_Amount", Text = "Amount", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Amount = new SpinBox { Name = "Spin_Amount", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Amount.Value = Convert.ToDouble(existingItem.Amount, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Amount);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_OperationCost.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_OperationCost.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput> Collect_OperationCost()
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput>();
        for (int i = _listRows_OperationCost.Count - 1; i >= 0; i--)
        {
            var r = _listRows_OperationCost[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_OperationCost.RemoveAt(i);
        }
        foreach (var row in _listRows_OperationCost)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput();
            var ctrl_Id = FindNodeByName<SpinBox>(row, "Spin_Id");
            if (ctrl_Id != null) obj.Id = (long)Math.Round(ctrl_Id.Value);
            var ctrl_CostInputType = FindNodeByName<OptionButton>(row, "Opt_CostInputType");
            if (ctrl_CostInputType != null) obj.CostInputType = (GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceType)ctrl_CostInputType.GetSelectedId();
            var ctrl_Amount = FindNodeByName<SpinBox>(row, "Spin_Amount");
            if (ctrl_Amount != null) obj.Amount = (int)Math.Round(ctrl_Amount.Value);
            items.Add(obj);
        }
        return items;
    }

    public void ClearRows_Outputs()
    {
        _listRows_Outputs.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_Outputs_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_Outputs() => AddRow_Outputs(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.ProductionOutput));

    public void AddRow_Outputs(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.ProductionOutput existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_Outputs_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_AmountProduced", Text = "AmountProduced", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_AmountProduced = new SpinBox { Name = "Spin_AmountProduced", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_AmountProduced.Value = Convert.ToDouble(existingItem.AmountProduced, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_AmountProduced);
        row.AddChild(new Label { Name = "RowLbl_ProductionTime", Text = "ProductionTime", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_ProductionTime = new SpinBox { Name = "Spin_ProductionTime", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_ProductionTime.Value = Convert.ToDouble(existingItem.ProductionTime, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_ProductionTime);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_Outputs.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_Outputs.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.ProductionOutput> Collect_Outputs()
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.ProductionOutput>();
        for (int i = _listRows_Outputs.Count - 1; i >= 0; i--)
        {
            var r = _listRows_Outputs[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_Outputs.RemoveAt(i);
        }
        foreach (var row in _listRows_Outputs)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Building.DataBase.ProductionOutput();
            var ctrl_Id = FindNodeByName<SpinBox>(row, "Spin_Id");
            if (ctrl_Id != null) obj.Id = (long)Math.Round(ctrl_Id.Value);
            var ctrl_AmountProduced = FindNodeByName<SpinBox>(row, "Spin_AmountProduced");
            if (ctrl_AmountProduced != null) obj.AmountProduced = (int)Math.Round(ctrl_AmountProduced.Value);
            var ctrl_ProductionTime = FindNodeByName<SpinBox>(row, "Spin_ProductionTime");
            if (ctrl_ProductionTime != null) obj.ProductionTime = (float)ctrl_ProductionTime.Value;
            items.Add(obj);
        }
        return items;
    }

    public void ClearRows_StorageRules()
    {
        _listRows_StorageRules.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_StorageRules_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_StorageRules() => AddRow_StorageRules(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.StorageRule));

    public void AddRow_StorageRules(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.StorageRule existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_StorageRules_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_StorageType", Text = "StorageType", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_StorageType = new OptionButton { Name = "Opt_StorageType", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl_StorageType.AddItem("Recurso", 0);
        ctrl_StorageType.AddItem("Material", 1);
        if (existingItem != null)
        {
            { int idx = ctrl_StorageType.GetItemIndex((int)existingItem.StorageType); if (idx >= 0) ctrl_StorageType.Select(idx); }
        }
        row.AddChild(ctrl_StorageType);
        row.AddChild(new Label { Name = "RowLbl_MaxCapacity", Text = "MaxCapacity", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_MaxCapacity = new SpinBox { Name = "Spin_MaxCapacity", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_MaxCapacity.Value = Convert.ToDouble(existingItem.MaxCapacity, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_MaxCapacity);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_StorageRules.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_StorageRules.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.StorageRule> Collect_StorageRules()
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.StorageRule>();
        for (int i = _listRows_StorageRules.Count - 1; i >= 0; i--)
        {
            var r = _listRows_StorageRules[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_StorageRules.RemoveAt(i);
        }
        foreach (var row in _listRows_StorageRules)
        {
            var obj = new GodotEcsArch.sources.WindowsDataBase.Building.DataBase.StorageRule();
            var ctrl_Id = FindNodeByName<SpinBox>(row, "Spin_Id");
            if (ctrl_Id != null) obj.Id = (long)Math.Round(ctrl_Id.Value);
            var ctrl_StorageType = FindNodeByName<OptionButton>(row, "Opt_StorageType");
            if (ctrl_StorageType != null) obj.StorageType = (GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceType)ctrl_StorageType.GetSelectedId();
            var ctrl_MaxCapacity = FindNodeByName<SpinBox>(row, "Spin_MaxCapacity");
            if (ctrl_MaxCapacity != null) obj.MaxCapacity = (int)Math.Round(ctrl_MaxCapacity.Value);
            items.Add(obj);
        }
        return items;
    }

    public void ClearRows_AttackPowers()
    {
        _listRows_AttackPowers.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_AttackPowers_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_AttackPowers() => AddRow_AttackPowers(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData));

    public void AddRow_AttackPowers(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_AttackPowers_");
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
        removeBtn.Pressed += () => { _listRows_AttackPowers.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_AttackPowers.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData> Collect_AttackPowers()
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData>();
        for (int i = _listRows_AttackPowers.Count - 1; i >= 0; i--)
        {
            var r = _listRows_AttackPowers[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_AttackPowers.RemoveAt(i);
        }
        foreach (var row in _listRows_AttackPowers)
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

    public void ClearRows_DefensePowers()
    {
        _listRows_DefensePowers.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_DefensePowers_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_DefensePowers() => AddRow_DefensePowers(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData));

    public void AddRow_DefensePowers(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_DefensePowers_");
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
        removeBtn.Pressed += () => { _listRows_DefensePowers.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_DefensePowers.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData> Collect_DefensePowers()
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData>();
        for (int i = _listRows_DefensePowers.Count - 1; i >= 0; i--)
        {
            var r = _listRows_DefensePowers[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_DefensePowers.RemoveAt(i);
        }
        foreach (var row in _listRows_DefensePowers)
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

    public void ClearRows_BonusPowers()
    {
        _listRows_BonusPowers.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_BonusPowers_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_BonusPowers() => AddRow_BonusPowers(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData));

    public void AddRow_BonusPowers(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_BonusPowers_");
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
        removeBtn.Pressed += () => { _listRows_BonusPowers.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_BonusPowers.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData> Collect_BonusPowers()
    {
        var items = new List<GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData>();
        for (int i = _listRows_BonusPowers.Count - 1; i >= 0; i--)
        {
            var r = _listRows_BonusPowers[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_BonusPowers.RemoveAt(i);
        }
        foreach (var row in _listRows_BonusPowers)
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

    public void ClearRows_AllowedResourceNodeIds()
    {
        _listRows_AllowedResourceNodeIds.Clear();
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_AllowedResourceNodeIds_");
        if (rowsContainer == null) return;
        foreach (Node child in rowsContainer.GetChildren())
            child.QueueFree();
    }

    private void OnAdd_AllowedResourceNodeIds() => AddRow_AllowedResourceNodeIds(default(long));

    public void AddRow_AllowedResourceNodeIds(long existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_AllowedResourceNodeIds_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        var ctrl = new SpinBox { Name = "Spin_Int64", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill };
        ctrl.Value = Convert.ToDouble(existingItem, CultureInfo.InvariantCulture);
        row.AddChild(ctrl);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_AllowedResourceNodeIds.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_AllowedResourceNodeIds.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<long> Collect_AllowedResourceNodeIds()
    {
        var items = new List<long>();
        for (int i = _listRows_AllowedResourceNodeIds.Count - 1; i >= 0; i--)
        {
            var r = _listRows_AllowedResourceNodeIds[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_AllowedResourceNodeIds.RemoveAt(i);
        }
        foreach (var row in _listRows_AllowedResourceNodeIds)
        {
            var ctrl = FindFirst<SpinBox>(row);
            if (ctrl != null) items.Add((long)Math.Round(ctrl.Value));
        }
        return items;
    }

    private static T FindNodeByName<T>(Node root, string name) where T : Node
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

    private static T FindNodeByPrefix<T>(Node root, string prefix) where T : Node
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

    private static T FindFirst<T>(Node root) where T : Node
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
