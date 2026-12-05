using Godot;
using GodotEcsArch.sources.WindowsDataBase;
using GodotEcsArch.sources.WindowsDataBase.Generic.Facade;
using System;
using System.Linq;
using System.Reflection;

[Tool]
public partial class ControlSelectorGeneric : PanelContainer
{
    private long id = -1;
    private Action<ControlSelectorGeneric> _openSelectorAction;
    private Func<long, object> _findByIdFunc;

   // public event Action<ControlSelectorGeneric> OnNotifyChangued;

    public override void _Ready()
    {
        if (Engine.IsEditorHint())
            return;

        InitializeUI(); // Insertado por el generador de UI
        GuiInput += HBoxContainerTiles_GuiInput;
    }

    public void BindType<T>() => BindType(typeof(T));

    public void BindType(Type targetType)
    {
        if (targetType == null || !IsSupportedDataType(targetType))
        {
            GD.PushError($"[ControlSelectorGeneric] Tipo inválido para BindType: '{targetType?.Name ?? "null"}'. Debe heredar de IdDataLong o IdData.");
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

   private void BindTypeInternal<T>()
{
    _openSelectorAction = (owner) =>
    {
        object windowObj = CreateSearchWindow<T>(owner);
        if (windowObj == null)
            return;

        var winType = windowObj.GetType();
        var enableMethod = winType.GetMethod("EnableFilterGrouping", BindingFlags.Public | BindingFlags.Instance);
        enableMethod?.Invoke(windowObj, new object[] { true });

        var evt = winType.GetEvent("OnNotifySelected", BindingFlags.Public | BindingFlags.Instance);
        if (evt != null && evt.EventHandlerType != null)
        {
            var handlerMethod = GetType().GetMethod(
                nameof(Window_OnNotifySelected),
                BindingFlags.NonPublic | BindingFlags.Instance);

            if (handlerMethod != null)
            {
                Delegate del = Delegate.CreateDelegate(evt.EventHandlerType, this, handlerMethod);
                evt.AddEventHandler(windowObj, del);
            }
        }
    };

    _findByIdFunc = (targetId) => InvokeFindById<T>(targetId);
}

private static object CreateSearchWindow<T>(ControlSelectorGeneric owner)
{
    Type closedWindowType = typeof(FacadeWindowDataSearch<>).MakeGenericType(typeof(T));
    object[] args = new object[] { "", owner, WindowType.SELECTED, true, true };

    try
    {
        return Activator.CreateInstance(closedWindowType, args);
    }
    catch (Exception ex)
    {
        GD.PushError($"[ControlSelectorGeneric] Error al crear FacadeWindowDataSearch<{typeof(T).Name}>: {ex.InnerException?.Message ?? ex.Message}");
        return null;
    }
}

private static object InvokeFindById<T>(long targetId)
{
    var db = DataBaseManager.Instance;
    if (db == null)
        return null;

    var method = db.GetType()
        .GetMethods(BindingFlags.Public | BindingFlags.Instance)
        .FirstOrDefault(m =>
            m.Name == nameof(DataBaseManager.FindById) &&
            m.IsGenericMethodDefinition &&
            m.GetParameters().Length == 1);

    if (method == null)
    {
        GD.PushError("[ControlSelectorGeneric] No se encontró el método genérico FindById con 1 parámetro en DataBaseManager.");
        return null;
    }

    try
    {
        var closedMethod = method.MakeGenericMethod(typeof(T));
        Type paramType = closedMethod.GetParameters()[0].ParameterType;
        object idArg = paramType == typeof(int) ? (object)(int)targetId : (object)targetId;
        return closedMethod.Invoke(db, new[] { idArg });
    }
    catch (Exception ex)
    {
        GD.PushError($"[ControlSelectorGeneric] Error en FindById<{typeof(T).Name}>({targetId}): {ex.InnerException?.Message ?? ex.Message}");
        return null;
    }
}
    private static bool IsSupportedDataType(Type type)
    {
        if (type == null)
            return false;

        Type current = type;
        while (current != null)
        {
            if (string.Equals(current.Name, "IdDataLong", StringComparison.Ordinal) ||
                string.Equals(current.Name, "IdData", StringComparison.Ordinal))
                return true;

            current = current.BaseType;
        }

        return false;
    }

    private static bool TryExtractIdAndTexture(object item, out long resolvedId, out Texture2D visual)
    {
        resolvedId = -1;
        visual = null;

        if (item == null)
            return false;

        if (item is IdDataLong idDataLong)
        {
            resolvedId = idDataLong.id;
            visual = idDataLong.textureVisual;
            return true;
        }

        Type t = item.GetType();

        // Leer 'id' (campo o propiedad, int o long)
        var idProp = t.GetProperty("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (idProp != null)
        {
            object rawId = idProp.GetValue(item);
            if (rawId != null)
                resolvedId = Convert.ToInt64(rawId);
        }
        else
        {
            var idField = t.GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (idField != null)
            {
                object rawId = idField.GetValue(item);
                if (rawId != null)
                    resolvedId = Convert.ToInt64(rawId);
            }
        }

        // Leer 'textureVisual' (campo o propiedad)
        var texProp = t.GetProperty("textureVisual", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (texProp != null)
        {
            visual = texProp.GetValue(item) as Texture2D;
        }
        else
        {
            var texField = t.GetField("textureVisual", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (texField != null)
                visual = texField.GetValue(item) as Texture2D;
        }

        return resolvedId >= 0 || visual != null;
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
        if (objectSelected == null || !IsSupportedDataType(objectSelected.GetType()))
            return;

        ApplyData(objectSelected, notify: true);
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

    private void ApplyData(object data, bool notify)
    {
        if (!TryExtractIdAndTexture(data, out long resolvedId, out Texture2D visual))
            return;

        id = resolvedId;

        if (Textura != null && GodotObject.IsInstanceValid(Textura))
            Textura.Texture = visual;

        if (LabelId != null && GodotObject.IsInstanceValid(LabelId))
            LabelId.Text = id.ToString();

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