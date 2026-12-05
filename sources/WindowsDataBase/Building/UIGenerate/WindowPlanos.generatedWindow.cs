// AUTO-GENERATED FILE. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using GodotEcsArch.sources.WindowsDataBase;
using Environment = System.Environment;

public partial class WindowPlanos : Window, IGeneratedDataWindow<GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData>
{
    private GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData _currentData = new GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData();
    public GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData CurrentData => _currentData;
    public event Action<GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData> DataSaved;
    public event Action<GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData> DataDeleted;

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Enlaza cada ControlSelectorGeneric con su tipo de dato (IdDataLong o IdData) mediante BindType.
    /// </summary>
    public void InitializeSelectors() // Generado de forma automatica
    {
        {
            var sel_IdTileSpriteIcon = FindNodeByName<ControlSelectorGeneric>(this, "Selector_IdTileSpriteIcon");
            if (sel_IdTileSpriteIcon != null)
                sel_IdTileSpriteIcon.BindType<TileSpriteData>();
        }
        {
            var sel_TargetBuildingId = FindNodeByName<ControlSelectorGeneric>(this, "Selector_TargetBuildingId");
            if (sel_TargetBuildingId != null)
                sel_TargetBuildingId.BindType<GodotEcsArch.sources.WindowsDataBase.Building.DataBase.BuildingData>();
        }
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Carga los datos de GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData en los controles de la interfaz y refresca visibilidad.
    /// </summary>
    public void SetData(GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData data) // Generado de forma automatica
    {
        _currentData = data ?? new GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData();
        {
            var ctrl_IdTileSpriteIcon = FindNodeByName<ControlSelectorGeneric>(this, "Selector_IdTileSpriteIcon");
            if (ctrl_IdTileSpriteIcon != null)
            {
                ctrl_IdTileSpriteIcon.SetId(_currentData.IdTileSpriteIcon);
            }
        }
        {
            var ctrl_Description = FindNodeByName<TextEdit>(this, "Text_Description");
            if (ctrl_Description != null)
            {
                ctrl_Description.Text = _currentData.Description?.ToString() ?? string.Empty;
            }
        }
        {
            var ctrl_Rarity = FindNodeByName<OptionButton>(this, "Opt_Rarity");
            if (ctrl_Rarity != null)
            {
                { int idx = ctrl_Rarity.GetItemIndex((int)_currentData.Rarity); if (idx >= 0) ctrl_Rarity.Select(idx); }
            }
        }
        {
            var ctrl_TargetBuildingId = FindNodeByName<ControlSelectorGeneric>(this, "Selector_TargetBuildingId");
            if (ctrl_TargetBuildingId != null)
            {
                ctrl_TargetBuildingId.SetId(_currentData.TargetBuildingId);
            }
        }
        {
            var ctrl_DropWeight = FindNodeByName<SpinBox>(this, "Spin_DropWeight");
            if (ctrl_DropWeight != null)
            {
                ctrl_DropWeight.Value = Convert.ToDouble(_currentData.DropWeight, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_CanDropFromMonsters = FindNodeByName<CheckBox>(this, "Chk_CanDropFromMonsters");
            if (ctrl_CanDropFromMonsters != null)
            {
                ctrl_CanDropFromMonsters.ButtonPressed = _currentData.CanDropFromMonsters;
            }
        }
        {
            var ctrl_CanDropFromChests = FindNodeByName<CheckBox>(this, "Chk_CanDropFromChests");
            if (ctrl_CanDropFromChests != null)
            {
                ctrl_CanDropFromChests.ButtonPressed = _currentData.CanDropFromChests;
            }
        }
        {
            var ctrl_name = FindNodeByName<LineEdit>(this, "Input_name");
            if (ctrl_name != null)
            {
                ctrl_name.Text = _currentData.name?.ToString() ?? string.Empty;
            }
        }
        UpdateDeleteButtonVisibility();
        RefreshTabVisibility();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Recolecta los valores de la interfaz en GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData y persiste en DataBaseManager.
    /// </summary>
    public GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData SaveData() // Generado de forma automatica
    {
        _currentData ??= new GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData();
        {
            var ctrl_IdTileSpriteIcon = FindNodeByName<ControlSelectorGeneric>(this, "Selector_IdTileSpriteIcon");
            if (ctrl_IdTileSpriteIcon != null)
                _currentData.IdTileSpriteIcon = ctrl_IdTileSpriteIcon.GetId();
        }
        {
            var ctrl_Description = FindNodeByName<TextEdit>(this, "Text_Description");
            if (ctrl_Description != null)
                _currentData.Description = ctrl_Description.Text;
        }
        {
            var ctrl_Rarity = FindNodeByName<OptionButton>(this, "Opt_Rarity");
            if (ctrl_Rarity != null)
                _currentData.Rarity = (GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.ItemsRarity)ctrl_Rarity.GetSelectedId();
        }
        {
            var ctrl_TargetBuildingId = FindNodeByName<ControlSelectorGeneric>(this, "Selector_TargetBuildingId");
            if (ctrl_TargetBuildingId != null)
                _currentData.TargetBuildingId = ctrl_TargetBuildingId.GetId();
        }
        {
            var ctrl_DropWeight = FindNodeByName<SpinBox>(this, "Spin_DropWeight");
            if (ctrl_DropWeight != null)
                _currentData.DropWeight = (int)Math.Round(ctrl_DropWeight.Value);
        }
        {
            var ctrl_CanDropFromMonsters = FindNodeByName<CheckBox>(this, "Chk_CanDropFromMonsters");
            if (ctrl_CanDropFromMonsters != null)
                _currentData.CanDropFromMonsters = ctrl_CanDropFromMonsters.ButtonPressed;
        }
        {
            var ctrl_CanDropFromChests = FindNodeByName<CheckBox>(this, "Chk_CanDropFromChests");
            if (ctrl_CanDropFromChests != null)
                _currentData.CanDropFromChests = ctrl_CanDropFromChests.ButtonPressed;
        }
        {
            var ctrl_name = FindNodeByName<LineEdit>(this, "Input_name");
            if (ctrl_name != null)
                _currentData.name = ctrl_name.Text;
        }
        DataBaseManager.Instance.InsertUpdate(_currentData);
        UpdateDeleteButtonVisibility();
        return _currentData;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Conecta los botones de agregar elementos en listas y los botones de guardar/eliminar.
    /// </summary>
    public void InitializeListAddButtons() // Generado de forma automatica
    {

        var btnSaveForm = FindNodeByName<Button>(this, "BtnSaveForm");
        if (btnSaveForm != null)
            btnSaveForm.Pressed += OnSaveFormPressed;

        var btnDeleteForm = FindNodeByName<Button>(this, "BtnDeleteForm");
        if (btnDeleteForm != null)
        {
            btnDeleteForm.Pressed += OnDeleteFormPressed;
            UpdateDeleteButtonVisibility();
        }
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
    /// Generado automáticamente por WindowListCodeGenerator: Muestra u oculta BtnDeleteForm según si el registro actual ya existe en base de datos.
    /// </summary>
    public void UpdateDeleteButtonVisibility() // Generado de forma automatica
    {
        var btnDeleteForm = FindNodeByName<Button>(this, "BtnDeleteForm");
        if (btnDeleteForm == null) return;
        btnDeleteForm.Visible = _currentData != null && _currentData.id != 0L;
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Abre una ventana de confirmación antes de eliminar el registro actual.
    /// </summary>
    private void OnDeleteFormPressed() // Generado de forma automatica
    {
        if (_currentData == null || _currentData.id == 0L) return;
        var confirmDialog = new ConfirmationDialog
        {
            Title = "Confirmar eliminación",
            DialogText = $"¿Seguro que deseas eliminar este registro (ID: {_currentData.id})? Esta acción no se puede deshacer.",
            OkButtonText = "Eliminar",
            CancelButtonText = "Cancelar"
        };
        confirmDialog.Confirmed += () =>
        {
            ExecuteDeleteFormConfirmed();
            confirmDialog.QueueFree();
        };
        confirmDialog.Canceled += () => confirmDialog.QueueFree();
        Node host = GetTree()?.Root ?? (Node)this;
        host.AddChild(confirmDialog);
        confirmDialog.PopupCentered();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Elimina el registro de la base de datos, emite DataDeleted y cierra la ventana en curso.
    /// </summary>
    private void ExecuteDeleteFormConfirmed() // Generado de forma automatica
    {
        if (_currentData != null)
        {
            long targetId = _currentData.id;
            if (targetId != 0L)
                DataBaseManager.Instance.RemoveDirectById<GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData>(targetId);
            var deleted = _currentData;
            SetData(new GodotEcsArch.sources.WindowsDataBase.Blueprint.DataBase.BlueprintData());
            DataDeleted?.Invoke(deleted);
            CloseCurrentWindow();
        }
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Cierra la ventana o panel contenedor en curso tras eliminar el registro.
    /// </summary>
    private void CloseCurrentWindow() // Generado de forma automatica
    {
        Node current = this;
        while (current != null)
        {
            if (current is Window win && win != GetTree()?.Root)
            {
                win.Hide();
                return;
            }
            if (current is Control ctrl && (ctrl.Name.ToString().Contains("Window", StringComparison.OrdinalIgnoreCase) || ctrl.Name.ToString().Contains("Popup", StringComparison.OrdinalIgnoreCase) || ctrl.Name.ToString().Contains("Dialog", StringComparison.OrdinalIgnoreCase)))
            {
                ctrl.Visible = false;
                return;
            }
            current = current.GetParent();
        }
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Suscribe los controles controladores de condiciones y refresca la visibilidad inicial.
    /// </summary>
    public void InitializeTabVisibility() // Generado de forma automatica
    {
        RefreshTabVisibility();
    }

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
