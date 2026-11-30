using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Godot;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class UiGroupAttribute : Attribute
{
    public string Group { get; }
    public int Order { get; init; } = 1000;
    public string Label { get; init; }
    public double Step { get; init; } = 0;
    public bool Hidden { get; init; } = false;

    public UiGroupAttribute(string group) => Group = group;
}

public sealed class GeneratedFormBinding
{
    public Type ModelType { get; init; }
    public VBoxContainer RootNode { get; init; }

    private readonly Dictionary<string, Func<object>> _scalarReaders;
    private readonly Dictionary<string, Action<object>> _scalarWriters;
    private readonly Dictionary<string, ListBinding> _listBindings;

    internal sealed class ListBinding
    {
        public Type ItemType { get; init; }
        public VBoxContainer RowsContainer { get; init; }
        public Action<object> AddRowWithValue { get; init; }
        public Func<IList> CollectList { get; init; }
    }

    internal GeneratedFormBinding(
        Type modelType,
        VBoxContainer rootNode,
        Dictionary<string, Func<object>> scalarReaders,
        Dictionary<string, Action<object>> scalarWriters,
        Dictionary<string, ListBinding> listBindings)
    {
        ModelType = modelType;
        RootNode = rootNode;
        _scalarReaders = scalarReaders;
        _scalarWriters = scalarWriters;
        _listBindings = listBindings;
    }

    public void PopulateFromInstance(object instance)
    {
        if (instance == null)
            return;

        foreach (var (propName, writer) in _scalarWriters)
        {
            var prop = ModelType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.CanRead)
                writer(prop.GetValue(instance));
        }

        foreach (var (propName, listBinding) in _listBindings)
        {
            var prop = ModelType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.CanRead)
            {
                foreach (Node child in listBinding.RowsContainer.GetChildren())
                    child.QueueFree();

                if (prop.GetValue(instance) is IEnumerable items)
                {
                    foreach (var item in items)
                        listBinding.AddRowWithValue(item);
                }
            }
        }
    }

    public object CollectIntoInstance(object targetInstance = null)
    {
        object instance = targetInstance ?? Activator.CreateInstance(ModelType);

        foreach (var (propName, reader) in _scalarReaders)
        {
            var prop = ModelType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.CanWrite)
                prop.SetValue(instance, reader());
        }

        foreach (var (propName, listBinding) in _listBindings)
        {
            var prop = ModelType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.CanWrite)
                prop.SetValue(instance, listBinding.CollectList());
        }

        return instance;
    }
}

public static class GenericClassUiGenerator
{
    public const string DefaultRootName = "GeneratedFormRoot";

    public static GeneratedFormBinding Generate(
        Type modelType,
        Node targetParent,
        Node sceneOwner,
        string defaultGroup = "General",
        object initialInstance = null)
    {
        if (modelType == null)
            throw new ArgumentNullException(nameof(modelType));
        if (targetParent == null)
            throw new ArgumentNullException(nameof(targetParent));

        sceneOwner ??= targetParent;

        Node existing = targetParent.GetNodeOrNull(DefaultRootName);
        if (existing != null)
        {
            targetParent.RemoveChild(existing);
            existing.Free();
        }

        var formRoot = new VBoxContainer
        {
            Name = DefaultRootName,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        targetParent.AddChild(formRoot);
        SetOwnerRecursive(formRoot, sceneOwner);

        var tabContainer = new TabContainer
        {
            Name = "FormTabs",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        formRoot.AddChild(tabContainer);
        SetOwnerRecursive(tabContainer, sceneOwner);

        var scalarReaders = new Dictionary<string, Func<object>>();
        var scalarWriters = new Dictionary<string, Action<object>>();
        var listBindings = new Dictionary<string, GeneratedFormBinding.ListBinding>();
        var tabs = new Dictionary<string, (GridContainer Grid, VBoxContainer Lists)>();

        (GridContainer Grid, VBoxContainer Lists) GetOrCreateTab(string groupName)
        {
            if (tabs.TryGetValue(groupName, out var found))
                return found;

            var scroll = new ScrollContainer
            {
                Name = SanitizeNodeName(groupName),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                SizeFlagsVertical = Control.SizeFlags.ExpandFill
            };

            var tabBody = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            tabBody.AddThemeConstantOverride("separation", 12);

            var grid = new GridContainer
            {
                Name = "FieldsGrid",
                Columns = 2,
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            grid.AddThemeConstantOverride("h_separation", 12);
            grid.AddThemeConstantOverride("v_separation", 8);

            var listsBox = new VBoxContainer
            {
                Name = "ListsContainer",
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            listsBox.AddThemeConstantOverride("separation", 8);

            tabBody.AddChild(grid);
            tabBody.AddChild(listsBox);
            scroll.AddChild(tabBody);
            tabContainer.AddChild(scroll);
            SetOwnerRecursive(scroll, sceneOwner);

            var pair = (grid, listsBox);
            tabs[groupName] = pair;
            return pair;
        }

        string currentGroup = defaultGroup;
        var rawProps = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Heredamos grupo hacia abajo según orden de declaración, permitiendo Order explícito si se define
        var annotated = rawProps
            .Where(p => p.CanRead && p.CanWrite && p.Name != "Id")
            .Select(p =>
            {
                var attr = p.GetCustomAttribute<UiGroupAttribute>();
                if (attr != null && !string.IsNullOrWhiteSpace(attr.Group))
                    currentGroup = attr.Group;

                return new
                {
                    Prop = p,
                    Attr = attr,
                    ResolvedGroup = currentGroup
                };
            })
            .Where(x => x.Attr?.Hidden != true)
            .OrderBy(x => x.Attr?.Order ?? 1000)
            .ToList();

        foreach (var entry in annotated)
        {
            var (grid, listsBox) = GetOrCreateTab(entry.ResolvedGroup);
            string labelText = string.IsNullOrWhiteSpace(entry.Attr?.Label) ? entry.Prop.Name : entry.Attr.Label;
            var propType = Nullable.GetUnderlyingType(entry.Prop.PropertyType) ?? entry.Prop.PropertyType;

            if (IsListType(propType))
            {
                var binding = CreateListBlock(entry.Prop, propType, labelText, listsBox, sceneOwner);
                listBindings[entry.Prop.Name] = binding;
            }
            else
            {
                var lbl = new Label
                {
                    Name = $"Lbl_{entry.Prop.Name}",
                    Text = labelText,
                    VerticalAlignment = VerticalAlignment.Center
                };
                grid.AddChild(lbl);
                SetOwnerRecursive(lbl, sceneOwner);

                BuildScalarControl(
                    fieldName: entry.Prop.Name,
                    fieldType: propType,
                    stepOverride: entry.Attr?.Step ?? 0,
                    parent: grid,
                    readers: scalarReaders,
                    writers: scalarWriters,
                    sceneOwner: sceneOwner
                );
            }
        }

        var formBinding = new GeneratedFormBinding(
            modelType,
            formRoot,
            scalarReaders,
            scalarWriters,
            listBindings
        );

        if (initialInstance != null)
            formBinding.PopulateFromInstance(initialInstance);

        return formBinding;
    }
private static GeneratedFormBinding.ListBinding CreateListBlock(
    PropertyInfo listProp,
    Type listType,
    string labelText,
    VBoxContainer parentListsBox,
    Node sceneOwner)
{
    Type itemType = ResolveItemType(listType);

    var panel = new PanelContainer
    {
        Name = $"ListPanel_{listProp.Name}",
        SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
    };

    var mainVBox = new VBoxContainer
    {
        SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
    };
    mainVBox.AddThemeConstantOverride("separation", 6);

    // Cabecera: Título + botón "+ Agregar"
    var header = new HBoxContainer
    {
        SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
    };

    var titleLabel = new Label
    {
        Text = $"{labelText} ({itemType.Name})",
        SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        VerticalAlignment = VerticalAlignment.Center
    };

    var addBtn = new Button
    {
        Name = $"BtnAdd_{listProp.Name}",
        Text = "+ Agregar"
    };

    header.AddChild(titleLabel);
    header.AddChild(addBtn);

    // Contenedor de filas dinámicas
    var rowsContainer = new VBoxContainer
    {
        Name = $"Rows_{listProp.Name}",
        SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
    };
    rowsContainer.AddThemeConstantOverride("separation", 4);

    mainVBox.AddChild(header);
    mainVBox.AddChild(rowsContainer);
    panel.AddChild(mainVBox);
    parentListsBox.AddChild(panel);

    var rowCollectors = new List<Func<object>>();

    void AddRow(object existingItem)
    {
        object itemObj;
        try
        {
            itemObj = existingItem ?? Activator.CreateInstance(itemType);
        }
        catch (Exception ex)
        {
            GD.PushError($"[CreateListBlock] No se pudo instanciar '{itemType.Name}': {ex.Message}");
            return;
        }

        var rowBox = new HBoxContainer
        {
            Name = $"Row_{itemType.Name}_{rowsContainer.GetChildCount()}",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0, 30)
        };
        rowBox.AddThemeConstantOverride("separation", 6);

        var rowReaders = new Dictionary<string, Func<object>>();
        var rowWriters = new Dictionary<string, Action<object>>();

        if (IsSimpleOrEnum(itemType))
        {
            BuildScalarControl(
                fieldName: itemType.Name,
                fieldType: itemType,
                stepOverride: 0,
                parent: rowBox,
                readers: rowReaders,
                writers: rowWriters,
                sceneOwner: null
            );

            if (rowWriters.TryGetValue(itemType.Name, out var writeSingle))
                writeSingle(itemObj);

            rowCollectors.Add(() =>
            {
                if (!GodotObject.IsInstanceValid(rowBox) || rowBox.IsQueuedForDeletion() || rowBox.GetParent() == null)
                    return null;

                return rowReaders.TryGetValue(itemType.Name, out var readSingle) ? readSingle() : null;
            });
        }
        else
        {
            var itemProps = itemType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType))
                .ToArray();

            foreach (var p in itemProps)
            {
                var pType = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;

                var fieldLabel = new Label
                {
                    Text = p.Name,
                    CustomMinimumSize = new Vector2(85, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                rowBox.AddChild(fieldLabel);

                BuildScalarControl(
                    fieldName: p.Name,
                    fieldType: pType,
                    stepOverride: 0,
                    parent: rowBox,
                    readers: rowReaders,
                    writers: rowWriters,
                    sceneOwner: null
                );

                if (rowWriters.TryGetValue(p.Name, out var writeField))
                    writeField(p.GetValue(itemObj));
            }

            rowCollectors.Add(() =>
            {
                if (!GodotObject.IsInstanceValid(rowBox) || rowBox.IsQueuedForDeletion() || rowBox.GetParent() == null)
                    return null;

                object instance = Activator.CreateInstance(itemType);
                foreach (var p in itemProps)
                {
                    if (rowReaders.TryGetValue(p.Name, out var readField))
                        p.SetValue(instance, readField());
                }
                return instance;
            });
        }

        // Botón "X" para quitar esta fila puntual
        var removeBtn = new Button
        {
            Name = "BtnRemoveRow",
            Text = "X",
            TooltipText = "Quitar elemento"
        };
        removeBtn.Pressed += () => rowBox.QueueFree();
        rowBox.AddChild(removeBtn);

        rowsContainer.AddChild(rowBox);

        if (sceneOwner != null)
            SetOwnerRecursive(rowBox, sceneOwner);
    }

    // Conexión directa del botón "+ Agregar" en runtime y editor
    addBtn.Pressed += () => AddRow(null);

    IList CollectTypedList()
    {
        Type genericListType = typeof(List<>).MakeGenericType(itemType);
        var typedList = (IList)Activator.CreateInstance(genericListType);

        foreach (var collector in rowCollectors)
        {
            object itemValue = collector();
            if (itemValue != null)
                typedList.Add(itemValue);
        }

        return typedList;
    }

    if (sceneOwner != null)
        SetOwnerRecursive(panel, sceneOwner);

    return new GeneratedFormBinding.ListBinding
    {
        ItemType = itemType,
        RowsContainer = rowsContainer,
        AddRowWithValue = AddRow,
        CollectList = CollectTypedList
    };
}

    private static void BuildScalarControl(
        string fieldName,
        Type fieldType,
        double stepOverride,
        Control parent,
        Dictionary<string, Func<object>> readers,
        Dictionary<string, Action<object>> writers,
        Node sceneOwner)
    {
        Control created = null;

        if (fieldType == typeof(string))
        {
            var input = new LineEdit { Name = $"Input_{fieldName}", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            created = input;
            readers[fieldName] = () => input.Text;
            writers[fieldName] = v => input.Text = v?.ToString() ?? string.Empty;
        }
        else if (fieldType == typeof(bool))
        {
            var chk = new CheckBox { Name = $"Chk_{fieldName}" };
            created = chk;
            readers[fieldName] = () => chk.ButtonPressed;
            writers[fieldName] = v => chk.ButtonPressed = v is bool b && b;
        }
        else if (fieldType.IsEnum)
        {
            var opt = new OptionButton { Name = $"Opt_{fieldName}", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            foreach (var name in Enum.GetNames(fieldType))
            {
                int valInt = Convert.ToInt32(Enum.Parse(fieldType, name));
                opt.AddItem(name, valInt);
            }
            created = opt;
            readers[fieldName] = () => Enum.ToObject(fieldType, opt.GetSelectedId());
            writers[fieldName] = v =>
            {
                if (v == null) return;
                int idx = opt.GetItemIndex(Convert.ToInt32(v));
                if (idx >= 0) opt.Select(idx);
            };
        }
        else if (fieldType == typeof(int) || fieldType == typeof(long) || fieldType == typeof(float) || fieldType == typeof(double) || fieldType == typeof(decimal))
        {
            bool isDecimal = fieldType == typeof(float) || fieldType == typeof(double) || fieldType == typeof(decimal);
            double step = stepOverride > 0 ? stepOverride : (isDecimal ? 0.01 : 1);

            var spin = new SpinBox
            {
                Name = $"Spin_{fieldName}",
                MinValue = -999999999,
                MaxValue = 999999999,
                Step = step,
                AllowGreater = true,
                AllowLesser = true,
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            created = spin;
            readers[fieldName] = () => Convert.ChangeType(spin.Value, fieldType);
            writers[fieldName] = v => spin.Value = v != null ? Convert.ToDouble(v) : 0.0;
        }
        else
        {
            created = new Label { Name = $"Info_{fieldName}", Text = $"[{fieldType.Name}]" };
        }

        parent.AddChild(created);
        if (sceneOwner != null)
            SetOwnerRecursive(created, sceneOwner);
    }

    public static Type FindTypeByName(string typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            return null;

        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var match = asm.GetTypes().FirstOrDefault(t =>
                string.Equals(t.Name, typeName, StringComparison.Ordinal) ||
                string.Equals(t.FullName, typeName, StringComparison.Ordinal));
            if (match != null)
                return match;
        }
        return null;
    }

    private static bool IsListType(Type type)
    {
        var unwrapped = Nullable.GetUnderlyingType(type) ?? type;
        return typeof(IEnumerable).IsAssignableFrom(unwrapped) && unwrapped != typeof(string);
    }

    private static Type ResolveItemType(Type listType)
    {
        if (listType.IsArray)
            return listType.GetElementType() ?? typeof(object);
        if (listType.IsGenericType)
            return listType.GetGenericArguments()[0];
        return typeof(object);
    }

    private static bool IsSimpleOrEnum(Type type)
    {
        var u = Nullable.GetUnderlyingType(type) ?? type;
        return u.IsPrimitive || u.IsEnum || u == typeof(string) || u == typeof(decimal);
    }

    private static void SetOwnerRecursive(Node node, Node owner)
    {
        if (owner != null && node != owner)
            node.Owner = owner;

        foreach (Node child in node.GetChildren())
            SetOwnerRecursive(child, owner);
    }

    private static string SanitizeNodeName(string name)
    {
        foreach (char invalid in new[] { '.', ':', '/', '@', '"', '%' })
            name = name.Replace(invalid, '_');
        return name;
    }
}