// AUTO-GENERATED FILE. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;

public partial class WindowCustomCharacter : Window
{
    private readonly List<HBoxContainer> _listRows_ConstructionCost = new();
    private readonly List<HBoxContainer> _listRows_OperationCost = new();
    private readonly List<HBoxContainer> _listRows_Outputs = new();
    private readonly List<HBoxContainer> _listRows_StorageRules = new();
    private readonly List<HBoxContainer> _listRows_AttackPowers = new();
    private readonly List<HBoxContainer> _listRows_DefensePowers = new();
    private readonly List<HBoxContainer> _listRows_BonusPowers = new();
    private readonly List<HBoxContainer> _listRows_AllowedResourceNodeIds = new();
    private readonly List<HBoxContainer> _listRows_bodyColliders = new();

    public void InitializeListAddButtons()
    {
        var btnAdd_ConstructionCost = FindNodeByName<Button>(this, "BtnAdd_ConstructionCost");
        if (btnAdd_ConstructionCost != null)
        {
          //  btnAdd_ConstructionCost.Pressed -= OnAdd_ConstructionCost;
            btnAdd_ConstructionCost.Pressed += OnAdd_ConstructionCost;
        }
        var btnAdd_OperationCost = FindNodeByName<Button>(this, "BtnAdd_OperationCost");
        if (btnAdd_OperationCost != null)
        {
          //  btnAdd_OperationCost.Pressed -= OnAdd_OperationCost;
            btnAdd_OperationCost.Pressed += OnAdd_OperationCost;
        }
        var btnAdd_Outputs = FindNodeByName<Button>(this, "BtnAdd_Outputs");
        if (btnAdd_Outputs != null)
        {
           // btnAdd_Outputs.Pressed -= OnAdd_Outputs;
            btnAdd_Outputs.Pressed += OnAdd_Outputs;
        }
        var btnAdd_StorageRules = FindNodeByName<Button>(this, "BtnAdd_StorageRules");
        if (btnAdd_StorageRules != null)
        {
           // btnAdd_StorageRules.Pressed -= OnAdd_StorageRules;
            btnAdd_StorageRules.Pressed += OnAdd_StorageRules;
        }
        var btnAdd_AttackPowers = FindNodeByName<Button>(this, "BtnAdd_AttackPowers");
        if (btnAdd_AttackPowers != null)
        {
           // btnAdd_AttackPowers.Pressed -= OnAdd_AttackPowers;
            btnAdd_AttackPowers.Pressed += OnAdd_AttackPowers;
        }
        var btnAdd_DefensePowers = FindNodeByName<Button>(this, "BtnAdd_DefensePowers");
        if (btnAdd_DefensePowers != null)
        {
           // btnAdd_DefensePowers.Pressed -= OnAdd_DefensePowers;
            btnAdd_DefensePowers.Pressed += OnAdd_DefensePowers;
        }
        var btnAdd_BonusPowers = FindNodeByName<Button>(this, "BtnAdd_BonusPowers");
        if (btnAdd_BonusPowers != null)
        {
          //  btnAdd_BonusPowers.Pressed -= OnAdd_BonusPowers;
            btnAdd_BonusPowers.Pressed += OnAdd_BonusPowers;
        }
        var btnAdd_AllowedResourceNodeIds = FindNodeByName<Button>(this, "BtnAdd_AllowedResourceNodeIds");
        if (btnAdd_AllowedResourceNodeIds != null)
        {
          //  btnAdd_AllowedResourceNodeIds.Pressed -= OnAdd_AllowedResourceNodeIds;
            btnAdd_AllowedResourceNodeIds.Pressed += OnAdd_AllowedResourceNodeIds;
        }
        var btnAdd_bodyColliders = FindNodeByName<Button>(this, "BtnAdd_bodyColliders");
        if (btnAdd_bodyColliders != null)
        {
           // btnAdd_bodyColliders.Pressed -= OnAdd_bodyColliders;
            btnAdd_bodyColliders.Pressed += OnAdd_bodyColliders;
        }
    }

    private void OnAdd_ConstructionCost() => AddRow_ConstructionCost(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput));

    public void AddRow_ConstructionCost(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_ConstructionCost_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_CostInputType", Text = "CostInputType", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_CostInputType = new OptionButton { Name = "Opt_CostInputType", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_CostInputType.AddItem("Recurso", 0);
        ctrl_CostInputType.AddItem("Material", 1);
        if (existingItem != null)
        {
            { int idx = ctrl_CostInputType.GetItemIndex((int)existingItem.CostInputType); if (idx >= 0) ctrl_CostInputType.Select(idx); }
        }
        row.AddChild(ctrl_CostInputType);
        row.AddChild(new Label { Name = "RowLbl_Amount", Text = "Amount", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Amount = new SpinBox { Name = "Spin_Amount", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_OperationCost() => AddRow_OperationCost(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput));

    public void AddRow_OperationCost(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.CostInput existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_OperationCost_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_CostInputType", Text = "CostInputType", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_CostInputType = new OptionButton { Name = "Opt_CostInputType", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_CostInputType.AddItem("Recurso", 0);
        ctrl_CostInputType.AddItem("Material", 1);
        if (existingItem != null)
        {
            { int idx = ctrl_CostInputType.GetItemIndex((int)existingItem.CostInputType); if (idx >= 0) ctrl_CostInputType.Select(idx); }
        }
        row.AddChild(ctrl_CostInputType);
        row.AddChild(new Label { Name = "RowLbl_Amount", Text = "Amount", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Amount = new SpinBox { Name = "Spin_Amount", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_Outputs() => AddRow_Outputs(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.ProductionOutput));

    public void AddRow_Outputs(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.ProductionOutput existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_Outputs_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_AmountProduced", Text = "AmountProduced", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_AmountProduced = new SpinBox { Name = "Spin_AmountProduced", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_AmountProduced.Value = Convert.ToDouble(existingItem.AmountProduced, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_AmountProduced);
        row.AddChild(new Label { Name = "RowLbl_ProductionTime", Text = "ProductionTime", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_ProductionTime = new SpinBox { Name = "Spin_ProductionTime", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_StorageRules() => AddRow_StorageRules(default(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.StorageRule));

    public void AddRow_StorageRules(GodotEcsArch.sources.WindowsDataBase.Building.DataBase.StorageRule existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_StorageRules_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Id", Text = "Id", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Id = new SpinBox { Name = "Spin_Id", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        if (existingItem != null)
        {
            ctrl_Id.Value = Convert.ToDouble(existingItem.Id, CultureInfo.InvariantCulture);
        }
        row.AddChild(ctrl_Id);
        row.AddChild(new Label { Name = "RowLbl_StorageType", Text = "StorageType", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_StorageType = new OptionButton { Name = "Opt_StorageType", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_StorageType.AddItem("Recurso", 0);
        ctrl_StorageType.AddItem("Material", 1);
        if (existingItem != null)
        {
            { int idx = ctrl_StorageType.GetItemIndex((int)existingItem.StorageType); if (idx >= 0) ctrl_StorageType.Select(idx); }
        }
        row.AddChild(ctrl_StorageType);
        row.AddChild(new Label { Name = "RowLbl_MaxCapacity", Text = "MaxCapacity", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_MaxCapacity = new SpinBox { Name = "Spin_MaxCapacity", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_AttackPowers() => AddRow_AttackPowers(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData));

    public void AddRow_AttackPowers(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_AttackPowers_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_type", Text = "type", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_type = new OptionButton { Name = "Opt_type", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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
        var ctrl_value = new SpinBox { Name = "Spin_value", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_DefensePowers() => AddRow_DefensePowers(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData));

    public void AddRow_DefensePowers(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.ElementsData existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_DefensePowers_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_type", Text = "type", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_type = new OptionButton { Name = "Opt_type", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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
        var ctrl_value = new SpinBox { Name = "Spin_value", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_BonusPowers() => AddRow_BonusPowers(default(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData));

    public void AddRow_BonusPowers(GodotEcsArch.sources.WindowsDataBase.Accesories.DataBase.BonusData existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_BonusPowers_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_type", Text = "type", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_type = new OptionButton { Name = "Opt_type", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_type.AddItem("DURABILITY", 0);
        ctrl_type.AddItem("VELOCITY_ATTACK", 1);
        ctrl_type.AddItem("SPACE_BAG", 2);
        ctrl_type.AddItem("VELOCITY_MOVE", 3);
        ctrl_type.AddItem("RANGO_ATAQUE_EDIFICIOS", 4);
        ctrl_type.AddItem("VELOCIDAD_PROYECTIL", 5);
        { int idx = ctrl_type.GetItemIndex((int)existingItem.type); if (idx >= 0) ctrl_type.Select(idx); }
        row.AddChild(ctrl_type);
        row.AddChild(new Label { Name = "RowLbl_value", Text = "value", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_value = new SpinBox { Name = "Spin_value", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_AllowedResourceNodeIds() => AddRow_AllowedResourceNodeIds(default(long));

    public void AddRow_AllowedResourceNodeIds(long existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_AllowedResourceNodeIds_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        var ctrl = new SpinBox { Name = "Spin_Int64", MinValue = -999999999, MaxValue = 999999999, Step = 1, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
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

    private void OnAdd_bodyColliders() => AddRow_bodyColliders(default(GodotFlecs.sources.Flecs.Components.FastCollider));

    public void AddRow_bodyColliders(GodotFlecs.sources.Flecs.Components.FastCollider existingItem = default)
    {
        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, "Rows_bodyColliders_");
        if (rowsContainer == null) return;
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) };
        row.AddThemeConstantOverride("separation", 6);
        row.AddChild(new Label { Name = "RowLbl_Slope", Text = "Slope", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Slope = new OptionButton { Name = "Opt_Slope", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_Slope.AddItem("BottomLeft", 0);
        ctrl_Slope.AddItem("TopRight", 1);
        ctrl_Slope.AddItem("TopLeft", 2);
        ctrl_Slope.AddItem("BottomRight", 3);
        { int idx = ctrl_Slope.GetItemIndex((int)existingItem.Slope); if (idx >= 0) ctrl_Slope.Select(idx); }
        row.AddChild(ctrl_Slope);
        row.AddChild(new Label { Name = "RowLbl_Shape", Text = "Shape", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Shape = new OptionButton { Name = "Opt_Shape", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_Shape.AddItem("Rect", 0);
        ctrl_Shape.AddItem("Circle", 1);
        ctrl_Shape.AddItem("Slope", 2);
        { int idx = ctrl_Shape.GetItemIndex((int)existingItem.Shape); if (idx >= 0) ctrl_Shape.Select(idx); }
        row.AddChild(ctrl_Shape);
        row.AddChild(new Label { Name = "RowLbl_Width", Text = "Width", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Width = new SpinBox { Name = "Spin_Width", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_Width.Value = Convert.ToDouble(existingItem.Width, CultureInfo.InvariantCulture);
        row.AddChild(ctrl_Width);
        row.AddChild(new Label { Name = "RowLbl_Height", Text = "Height", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Height = new SpinBox { Name = "Spin_Height", MinValue = -999999999, MaxValue = 999999999, Step = 0.01, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        ctrl_Height.Value = Convert.ToDouble(existingItem.Height, CultureInfo.InvariantCulture);
        row.AddChild(ctrl_Height);
        row.AddChild(new Label { Name = "RowLbl_Offset", Text = "Offset", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center });
        var ctrl_Offset = new Label { Name = "Info_Offset", Text = "[Vector2]" };
        row.AddChild(ctrl_Offset);
        var removeBtn = new Button { Name = "BtnRemoveRow", Text = "X", TooltipText = "Quitar elemento" };
        removeBtn.Pressed += () => { _listRows_bodyColliders.Remove(row); row.QueueFree(); };
        row.AddChild(removeBtn);
        _listRows_bodyColliders.Add(row);
        rowsContainer.AddChild(row);
    }

    public List<GodotFlecs.sources.Flecs.Components.FastCollider> Collect_bodyColliders()
    {
        var items = new List<GodotFlecs.sources.Flecs.Components.FastCollider>();
        for (int i = _listRows_bodyColliders.Count - 1; i >= 0; i--)
        {
            var r = _listRows_bodyColliders[i];
            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)
                _listRows_bodyColliders.RemoveAt(i);
        }
        foreach (var row in _listRows_bodyColliders)
        {
            var obj = new GodotFlecs.sources.Flecs.Components.FastCollider();
            var ctrl_Slope = FindNodeByName<OptionButton>(row, "Opt_Slope");
            if (ctrl_Slope != null) obj.Slope = (GodotFlecs.sources.Flecs.Components.SlopeType)ctrl_Slope.GetSelectedId();
            var ctrl_Shape = FindNodeByName<OptionButton>(row, "Opt_Shape");
            if (ctrl_Shape != null) obj.Shape = (GodotFlecs.sources.Flecs.Components.ShapeType)ctrl_Shape.GetSelectedId();
            var ctrl_Width = FindNodeByName<SpinBox>(row, "Spin_Width");
            if (ctrl_Width != null) obj.Width = (float)ctrl_Width.Value;
            var ctrl_Height = FindNodeByName<SpinBox>(row, "Spin_Height");
            if (ctrl_Height != null) obj.Height = (float)ctrl_Height.Value;
            var ctrl_Offset = FindNodeByName<Label>(row, "Info_Offset");
            if (ctrl_Offset != null) obj.Offset = default;
            items.Add(obj);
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
