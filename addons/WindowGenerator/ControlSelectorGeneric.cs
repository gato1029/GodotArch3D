using Godot;
using GodotEcsArch.sources.WindowsDataBase.Generic.Facade;
using System;
using System.Reflection;
using GodotEcsArch.sources.WindowsDataBase;

[Tool]
public partial class ControlSelectorGeneric : PanelContainer
{
    private long id = -1;
    private Action<ControlSelectorGeneric> _openSelectorAction;
    private Func<long, IdDataLong> _findByIdFunc;

   // public event Action<ControlSelectorGeneric> OnNotifyChangued;

    public override void _Ready()
    {
        if (Engine.IsEditorHint())
            return;

        InitializeUI(); // Insertado por el generador de UI
        GuiInput += HBoxContainerTiles_GuiInput;
    }

    public void BindType<T>() where T : IdDataLong => BindType(typeof(T));

    public void BindType(Type targetType)
    {
        if (targetType == null || !typeof(IdDataLong).IsAssignableFrom(targetType))
        {
            GD.PushError($"[ControlSelectorGeneric] Tipo inválido para BindType: '{targetType?.Name ?? "null"}'. Debe heredar de IdDataLong.");
            return;
        }

        if (Engine.IsEditorHint())
            return;

        var method = typeof(ControlSelectorGeneric)
            .GetMethod(nameof(BindTypeInternal), BindingFlags.NonPublic | BindingFlags.Instance);

        if (method == null)
        {
            GD.PushError("[ControlSelectorGeneric] No se encontró BindTypeInternal.");
            return;
        }

        method.MakeGenericMethod(targetType).Invoke(this, null);
    }

    private void BindTypeInternal<T>() where T : IdDataLong
    {
        _openSelectorAction = (owner) =>
        {
            var window = new FacadeWindowDataSearch<T>("", owner, WindowType.SELECTED, true, true);
            window.EnableFilterGrouping(true);
            window.OnNotifySelected += Window_OnNotifySelected;
        };

        _findByIdFunc = (targetId) => DataBaseManager.Instance?.FindById<T>(targetId);
    }

    private void HBoxContainerTiles_GuiInput(InputEvent @event)
    {
        if (Engine.IsEditorHint())
            return;

        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
        {
            switch (mouseEvent.ButtonIndex)
            {
                case MouseButton.Left:
                    GD.Print("Presione click");
                    _openSelectorAction?.Invoke(this);
                    break;
            }
        }
    }

    private void Window_OnNotifySelected(object objectSelected)
    {
        if (objectSelected is not IdDataLong obe)
            return;

        ApplyData(obe, notify: true);
    }

    public void SetId(long pid)
    {
        id = pid;

        if (Engine.IsEditorHint())
            return;

        if (pid < 0 || _findByIdFunc == null)
        {
            ClearVisual();
            return;
        }

        var data = _findByIdFunc(pid);
        if (data == null)
        {
            ClearVisual();
            return;
        }

        ApplyData(data, notify: false);
    }

    public long GetId() => id;

    private void ApplyData(IdDataLong data, bool notify)
    {
        id = data.id;

        if (Textura != null && GodotObject.IsInstanceValid(Textura))
            Textura.Texture = data.textureVisual;

        if (LabelId != null && GodotObject.IsInstanceValid(LabelId))
            LabelId.Text = data.id.ToString();

        if (notify)
            OnNotifyChangued?.Invoke(this);
    }

    private void ClearVisual()
    {
        if (Textura != null && GodotObject.IsInstanceValid(Textura))
            Textura.Texture = null;

        if (LabelId != null && GodotObject.IsInstanceValid(LabelId))
            LabelId.Text = string.Empty;
    }

    public override void _Process(double delta)
    {
    }
}