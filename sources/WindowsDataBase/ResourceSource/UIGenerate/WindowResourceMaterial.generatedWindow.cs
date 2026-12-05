// AUTO-GENERATED FILE. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using GodotEcsArch.sources.WindowsDataBase;
using Environment = System.Environment;

public partial class WindowResourceMaterial : Window, IGeneratedDataWindow<GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData>
{
    private GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData _currentData = new GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData();
    public GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData CurrentData => _currentData;
    public event Action<GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData> DataSaved;
    public event Action<GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData> DataDeleted;

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Enlaza cada ControlSelectorGeneric con su tipo de dato (IdDataLong o IdData) mediante BindType.
    /// </summary>
    public void InitializeSelectors() // Generado de forma automatica
    {
        {
            var sel_IdtileSpriteData = FindNodeByName<ControlSelectorGeneric>(this, "Selector_IdtileSpriteData");
            if (sel_IdtileSpriteData != null)
                sel_IdtileSpriteData.BindType<TileSpriteData>();
        }
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Carga los datos de GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData en los controles de la interfaz y refresca visibilidad.
    /// </summary>
    public void SetData(GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData data) // Generado de forma automatica
    {
        _currentData = data ?? new GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData();
        {
            var ctrl_description = FindNodeByName<TextEdit>(this, "Text_description");
            if (ctrl_description != null)
            {
                ctrl_description.Text = _currentData.description?.ToString() ?? string.Empty;
            }
        }
        {
            var ctrl_IdtileSpriteData = FindNodeByName<ControlSelectorGeneric>(this, "Selector_IdtileSpriteData");
            if (ctrl_IdtileSpriteData != null)
            {
                ctrl_IdtileSpriteData.SetId(_currentData.IdtileSpriteData);
            }
        }
        {
            var ctrl_resourceType = FindNodeByName<OptionButton>(this, "Opt_resourceType");
            if (ctrl_resourceType != null)
            {
                { int idx = ctrl_resourceType.GetItemIndex((int)_currentData.resourceType); if (idx >= 0) ctrl_resourceType.Select(idx); }
            }
        }
        {
            var ctrl_resourceSourceType = FindNodeByName<OptionButton>(this, "Opt_resourceSourceType");
            if (ctrl_resourceSourceType != null)
            {
                { int idx = ctrl_resourceSourceType.GetItemIndex((int)_currentData.resourceSourceType); if (idx >= 0) ctrl_resourceSourceType.Select(idx); }
            }
        }
        {
            var ctrl_amount = FindNodeByName<SpinBox>(this, "Spin_amount");
            if (ctrl_amount != null)
            {
                ctrl_amount.Value = Convert.ToDouble(_currentData.amount, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_health = FindNodeByName<SpinBox>(this, "Spin_health");
            if (ctrl_health != null)
            {
                ctrl_health.Value = Convert.ToDouble(_currentData.health, CultureInfo.InvariantCulture);
            }
        }
        {
            var ctrl_isExploitable = FindNodeByName<CheckBox>(this, "Chk_isExploitable");
            if (ctrl_isExploitable != null)
            {
                ctrl_isExploitable.ButtonPressed = _currentData.isExploitable;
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
    /// Generado automáticamente por WindowListCodeGenerator: Recolecta los valores de la interfaz en GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData y persiste en DataBaseManager.
    /// </summary>
    public GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData SaveData() // Generado de forma automatica
    {
        _currentData ??= new GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData();
        {
            var ctrl_description = FindNodeByName<TextEdit>(this, "Text_description");
            if (ctrl_description != null)
                _currentData.description = ctrl_description.Text;
        }
        {
            var ctrl_IdtileSpriteData = FindNodeByName<ControlSelectorGeneric>(this, "Selector_IdtileSpriteData");
            if (ctrl_IdtileSpriteData != null)
                _currentData.IdtileSpriteData = ctrl_IdtileSpriteData.GetId();
        }
        {
            var ctrl_resourceType = FindNodeByName<OptionButton>(this, "Opt_resourceType");
            if (ctrl_resourceType != null)
                _currentData.resourceType = (GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceType)ctrl_resourceType.GetSelectedId();
        }
        {
            var ctrl_resourceSourceType = FindNodeByName<OptionButton>(this, "Opt_resourceSourceType");
            if (ctrl_resourceSourceType != null)
                _currentData.resourceSourceType = (GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceType)ctrl_resourceSourceType.GetSelectedId();
        }
        {
            var ctrl_amount = FindNodeByName<SpinBox>(this, "Spin_amount");
            if (ctrl_amount != null)
                _currentData.amount = (int)Math.Round(ctrl_amount.Value);
        }
        {
            var ctrl_health = FindNodeByName<SpinBox>(this, "Spin_health");
            if (ctrl_health != null)
                _currentData.health = (int)Math.Round(ctrl_health.Value);
        }
        {
            var ctrl_isExploitable = FindNodeByName<CheckBox>(this, "Chk_isExploitable");
            if (ctrl_isExploitable != null)
                _currentData.isExploitable = ctrl_isExploitable.ButtonPressed;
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
                DataBaseManager.Instance.RemoveDirectById<GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData>(targetId);
            var deleted = _currentData;
            SetData(new GodotEcsArch.sources.WindowsDataBase.ResourceSource.DataBase.ResourceSourceData());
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
        var opt_resourceType = FindNodeByName<OptionButton>(this, "Opt_resourceType");
        if (opt_resourceType != null)
            opt_resourceType.ItemSelected += OnConditionChanged_resourceType;
        RefreshTabVisibility();
    }

    /// <summary>
    /// Generado automáticamente por WindowListCodeGenerator: Actualiza visibilidad cuando cambia el enum 'resourceType'.
    /// </summary>
    private void OnConditionChanged_resourceType(long _) => RefreshTabVisibility(); // Generado de forma automatica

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
                int tabIdx = FindTabIndexByNodeName(tabs, "Fuente Recurso");
                if (tabIdx >= 0)
                {
                    bool visible = false;
                    {
                        var opt = FindNodeByName<OptionButton>(this, "Opt_resourceType");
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
