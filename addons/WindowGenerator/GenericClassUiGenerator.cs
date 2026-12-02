using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Godot;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class UiIgnoreAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class UiGroupAttribute : Attribute
{
    public string Group { get; }
    public int Order { get; init; } = 1000;
    public string Label { get; init; }
    public double Step { get; init; } = 0;
    public bool Hidden { get; init; } = false;
    public bool Ignore { get; init; } = false;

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
        public Action ClearRows { get; init; }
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
                listBinding.ClearRows?.Invoke();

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

        string cleanRootPrefix = SanitizeNodeName(DefaultRootName);
        RemovePreviousRoots(targetParent, cleanRootPrefix);

        var formRoot = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        formRoot.Name = BuildUniqueNodeName(cleanRootPrefix, formRoot);
        targetParent.AddChild(formRoot);
        SetOwnerRecursive(formRoot, sceneOwner);

        var tabContainer = new TabContainer
        {
            Name = BuildUniqueNodeName("FormTabs"),
            CustomMinimumSize = new Vector2(600, 350),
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
            string cleanGroup = SanitizeNodeName(groupName);
            if (tabs.TryGetValue(cleanGroup, out var found))
                return found;

            var scroll = new ScrollContainer
            {
                Name = BuildUniqueNodeName(cleanGroup),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                SizeFlagsVertical = Control.SizeFlags.ExpandFill
            };

            var tabBody = new VBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            tabBody.Name = BuildUniqueNodeName("TabBody", tabBody);
            tabBody.AddThemeConstantOverride("separation", 12);

            var grid = new GridContainer
            {
                Columns = 2,
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            grid.Name = BuildUniqueNodeName("FieldsGrid", grid);
            grid.AddThemeConstantOverride("h_separation", 12);
            grid.AddThemeConstantOverride("v_separation", 8);

            var listsBox = new VBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            listsBox.Name = BuildUniqueNodeName("ListsContainer", listsBox);
            listsBox.AddThemeConstantOverride("separation", 8);

            tabBody.AddChild(grid);
            tabBody.AddChild(listsBox);
            scroll.AddChild(tabBody);
            tabContainer.AddChild(scroll);
            SetOwnerRecursive(scroll, sceneOwner);

            var pair = (grid, listsBox);
            tabs[cleanGroup] = pair;
            return pair;
        }

        string currentGroup = defaultGroup;
        var rawProps = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        var annotated = rawProps
            .Where(p => p.CanRead && p.CanWrite && p.Name != "Id")
            .Where(p => p.GetCustomAttribute<UiIgnoreAttribute>() == null)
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
            .Where(x => x.Attr?.Hidden != true && x.Attr?.Ignore != true)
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
                    Name = BuildUniqueNodeName($"Lbl_{entry.Prop.Name}"),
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
        string cleanProp = SanitizeNodeName(listProp.Name);
        string cleanItem = SanitizeNodeName(itemType.Name);

        var panel = new PanelContainer
        {
            Name = BuildUniqueNodeName($"ListPanel_{cleanProp}"),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };

        var mainVBox = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        mainVBox.Name = BuildUniqueNodeName($"ListVBox_{cleanProp}", mainVBox);
        mainVBox.AddThemeConstantOverride("separation", 6);

        var header = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        header.Name = BuildUniqueNodeName($"ListHeader_{cleanProp}", header);

        var titleLabel = new Label
        {
            Name = BuildUniqueNodeName($"ListTitle_{cleanProp}"),
            Text = $"{labelText} ({itemType.Name})",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };

        var addBtn = new Button
        {
            Name = BuildUniqueNodeName($"BtnAdd_{cleanProp}"),
            Text = "+ Agregar"
        };

        header.AddChild(titleLabel);
        header.AddChild(addBtn);

        var rowsContainer = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        rowsContainer.Name = BuildUniqueNodeName($"Rows_{cleanProp}", rowsContainer);
        rowsContainer.AddThemeConstantOverride("separation", 4);

        mainVBox.AddChild(header);
        mainVBox.AddChild(rowsContainer);
        panel.AddChild(mainVBox);
        parentListsBox.AddChild(panel);

        var rowCollectors = new List<Func<object>>();

        void ClearRows()
        {
            rowCollectors.Clear();
            foreach (Node child in rowsContainer.GetChildren())
                child.QueueFree();
        }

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
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                CustomMinimumSize = new Vector2(0, 30)
            };
            rowBox.Name = BuildUniqueNodeName($"Row_{cleanItem}", rowBox);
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
                    .Where(p => p.GetCustomAttribute<UiIgnoreAttribute>() == null)
                    .ToArray();

                foreach (var p in itemProps)
                {
                    var pType = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;

                    var fieldLabel = new Label
                    {
                        Name = BuildUniqueNodeName($"RowLbl_{p.Name}"),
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

            var removeBtn = new Button
            {
                Name = BuildUniqueNodeName("BtnRemoveRow"),
                Text = "X",
                TooltipText = "Quitar elemento"
            };
            removeBtn.Pressed += () => rowBox.QueueFree();
            rowBox.AddChild(removeBtn);

            rowsContainer.AddChild(rowBox);

            if (sceneOwner != null)
                SetOwnerRecursive(rowBox, sceneOwner);
        }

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
            ClearRows = ClearRows,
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
        string cleanField = SanitizeNodeName(fieldName);
        Control created;

        if (fieldType == typeof(string))
        {
            var input = new LineEdit
            {
                Name = BuildUniqueNodeName($"Input_{cleanField}"),
                CustomMinimumSize = new Vector2(100, 0),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            created = input;
            readers[fieldName] = () => input.Text;
            writers[fieldName] = v => input.Text = v?.ToString() ?? string.Empty;
        }
        else if (fieldType == typeof(bool))
        {
            var chk = new CheckBox
            {
                Name = BuildUniqueNodeName($"Chk_{cleanField}")
            };
            created = chk;
            readers[fieldName] = () => chk.ButtonPressed;
            writers[fieldName] = v => chk.ButtonPressed = v is bool b && b;
        }
        else if (fieldType.IsEnum)
        {
            var opt = new OptionButton
            {
                Name = BuildUniqueNodeName($"Opt_{cleanField}"),
                CustomMinimumSize = new Vector2(100, 0),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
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
                Name = BuildUniqueNodeName($"Spin_{cleanField}"),
                MinValue = -999999999,
                MaxValue = 999999999,
                Step = step,
                AllowGreater = true,
                AllowLesser = true,
                CustomMinimumSize = new Vector2(90, 0),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            created = spin;
            readers[fieldName] = () => Convert.ChangeType(spin.Value, fieldType);
            writers[fieldName] = v => spin.Value = v != null ? Convert.ToDouble(v) : 0.0;
        }
        else
        {
            created = new Label
            {
                Name = BuildUniqueNodeName($"Info_{cleanField}"),
                Text = $"[{fieldType.Name}]"
            };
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

    private static string BuildUniqueNodeName(string baseName, Node targetNode = null)
    {
        string sanitized = SanitizeNodeName(baseName);

        bool isBoxOrGridContainer = targetNode is VBoxContainer
                                 || targetNode is HBoxContainer
                                 || targetNode is GridContainer;

        if (isBoxOrGridContainer)
        {
            int randomSuffix = Random.Shared.Next(10000, 99999);
            return SanitizeNodeName($"{sanitized}_{randomSuffix}");
        }

        return sanitized;
    }

    private static string SanitizeNodeName(string rawName)
    {
        if (string.IsNullOrWhiteSpace(rawName))
            return "Node";

        char[] invalidChars = { '@', '.', ':', '/', '\\', '"', '%' };
        string sanitized = rawName.Trim();

        foreach (char c in invalidChars)
            sanitized = sanitized.Replace(c, '_');

        sanitized = sanitized.TrimStart('_');
        return string.IsNullOrWhiteSpace(sanitized) ? "Node" : sanitized;
    }

    private static void RemovePreviousRoots(Node targetParent, string cleanRootPrefix)
    {
        var toRemove = new List<Node>();
        CollectMatchingRoots(targetParent, cleanRootPrefix, toRemove);

        foreach (Node oldNode in toRemove)
        {
            var parent = oldNode.GetParent();
            parent?.RemoveChild(oldNode);
            oldNode.Free();
        }
    }

    private static void CollectMatchingRoots(Node current, string cleanRootPrefix, List<Node> matches)
    {
        foreach (Node child in current.GetChildren())
        {
            string childName = child.Name.ToString();
            if (childName == cleanRootPrefix || childName.StartsWith(cleanRootPrefix + "_", StringComparison.Ordinal))
            {
                matches.Add(child);
            }
            else
            {
                CollectMatchingRoots(child, cleanRootPrefix, matches);
            }
        }
    }
}