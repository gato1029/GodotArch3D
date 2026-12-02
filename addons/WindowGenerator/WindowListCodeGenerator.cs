using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Godot;

public static class WindowListCodeGenerator
{
    private sealed record TabGroupRule(
        string GroupName,
        string CleanGroupName,
        string PropertyName,
        Type PropertyType,
        List<long> AllowedRawValues);

    public static string GenerateForModel(
        Type modelType,
        string rootNodeName,
        string rootBaseClass = "Control",
        string referencePath = null,
        string @namespace = null)
    {
        if (modelType == null)
            throw new ArgumentNullException(nameof(modelType));

        string cleanClassName = SanitizeName(string.IsNullOrWhiteSpace(rootNodeName) ? modelType.Name : rootNodeName);
        string baseDir = ResolveBaseDirectory(modelType, referencePath);
        string uiGenerateDir = Path.Combine(baseDir, "UIGenerate");
        Directory.CreateDirectory(uiGenerateDir);

        string filePath = Path.Combine(uiGenerateDir, $"{cleanClassName}.generatedWindow.cs");
        if (File.Exists(filePath))
            File.Delete(filePath);

        string code = BuildCode(modelType, cleanClassName, rootBaseClass, @namespace);
        File.WriteAllText(filePath, code, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        return filePath;
    }

    public static string BuildCode(
        Type modelType,
        string className,
        string baseClass = "Control",
        string @namespace = null)
    {
        if (modelType == null)
            throw new ArgumentNullException(nameof(modelType));

        string safeClassName = SanitizeName(string.IsNullOrWhiteSpace(className) ? modelType.Name : className);
        string safeBaseClass = string.IsNullOrWhiteSpace(baseClass) ? "Control" : baseClass;
        string modelCSharpType = GetCSharpType(modelType);

        var allProps = modelType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite && !string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase))
            .Where(p => !IsIgnoredProperty(p))
            .ToArray();

        var scalarProps = allProps
            .Where(p => !IsListType(p.PropertyType) && IsSupportedScalarOrEnum(Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType))
            .ToArray();

        var listProps = allProps
            .Where(p => IsListType(p.PropertyType))
            .ToArray();

        var tabRules = ExtractTabRules(modelType, allProps);
        var controllerProps = tabRules
            .Select(r => r.PropertyName)
            .Distinct(StringComparer.Ordinal)
            .Select(name => allProps.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.Ordinal)))
            .Where(p => p != null)
            .ToArray();

        var sb = new StringBuilder();
        sb.AppendLine("// AUTO-GENERATED FILE. DO NOT EDIT.");
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Collections.Generic;");
        sb.AppendLine("using System.Globalization;");
        sb.AppendLine("using Godot;");
        sb.AppendLine("using GodotEcsArch.sources.WindowsDataBase;");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(@namespace))
        {
            sb.AppendLine($"namespace {@namespace}");
            sb.AppendLine("{");
        }

        string pad = !string.IsNullOrWhiteSpace(@namespace) ? "    " : string.Empty;

        sb.AppendLine($"{pad}public partial class {safeClassName} : {safeBaseClass}");
        sb.AppendLine($"{pad}{{");

        sb.AppendLine($"{pad}    private {modelCSharpType} _currentData = new();");
        sb.AppendLine($"{pad}    public {modelCSharpType} CurrentData => _currentData;");
        sb.AppendLine($"{pad}    public event Action<{modelCSharpType}> DataSaved;");
        sb.AppendLine($"{pad}    public event Action<{modelCSharpType}> DataDeleted;");

        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            sb.AppendLine($"{pad}    private readonly List<HBoxContainer> _listRows_{cleanProp} = new();");
        }

        sb.AppendLine();

        // --- SetData ---
        sb.AppendLine($"{pad}    public void SetData({modelCSharpType} data)");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        _currentData = data ?? new {modelCSharpType}();");

        foreach (var prop in scalarProps)
        {
            Type pType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            string cleanProp = SanitizeName(prop.Name);
            string ctrlType = GetControlType(pType);
            string nodeName = GetControlNodeName(pType, cleanProp);
            string ctrlVar = $"ctrl_{cleanProp}";

            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(this, \"{nodeName}\");");
            sb.AppendLine($"{pad}            if ({ctrlVar} != null)");
            sb.AppendLine($"{pad}            {{");
            EmitWrite(sb, pad + "                ", ctrlVar, pType, $"_currentData.{prop.Name}");
            sb.AppendLine($"{pad}            }}");
            sb.AppendLine($"{pad}        }}");
        }

        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            sb.AppendLine($"{pad}        ClearRows_{cleanProp}();");
            sb.AppendLine($"{pad}        if (_currentData.{prop.Name} != null)");
            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            foreach (var item in _currentData.{prop.Name})");
            sb.AppendLine($"{pad}                AddRow_{cleanProp}(item);");
            sb.AppendLine($"{pad}        }}");
        }

        sb.AppendLine($"{pad}        RefreshTabVisibility();");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- SaveData ---
        sb.AppendLine($"{pad}    public {modelCSharpType} SaveData()");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        _currentData ??= new {modelCSharpType}();");

        foreach (var prop in scalarProps)
        {
            Type pType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            string cleanProp = SanitizeName(prop.Name);
            string ctrlType = GetControlType(pType);
            string nodeName = GetControlNodeName(pType, cleanProp);
            string ctrlVar = $"ctrl_{cleanProp}";

            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(this, \"{nodeName}\");");
            sb.AppendLine($"{pad}            if ({ctrlVar} != null)");
            sb.AppendLine($"{pad}                _currentData.{prop.Name} = {GetReadExpr(ctrlVar, pType)};");
            sb.AppendLine($"{pad}        }}");
        }

        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            sb.AppendLine($"{pad}        _currentData.{prop.Name} = Collect_{cleanProp}();");
        }

        sb.AppendLine($"{pad}        DataBaseManager.Instance.InsertUpdate(_currentData);");
        sb.AppendLine($"{pad}        return _currentData;");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- InitializeListAddButtons & Action Buttons ---
        sb.AppendLine($"{pad}    public void InitializeListAddButtons()");
        sb.AppendLine($"{pad}    {{");
        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            sb.AppendLine($"{pad}        var btnAdd_{cleanProp} = FindNodeByName<Button>(this, \"BtnAdd_{cleanProp}\");");
            sb.AppendLine($"{pad}        if (btnAdd_{cleanProp} != null)");
            sb.AppendLine($"{pad}            btnAdd_{cleanProp}.Pressed += OnAdd_{cleanProp};");
        }
        sb.AppendLine();
        sb.AppendLine($"{pad}        var btnSaveForm = FindNodeByName<Button>(this, \"BtnSaveForm\");");
        sb.AppendLine($"{pad}        if (btnSaveForm != null)");
        sb.AppendLine($"{pad}            btnSaveForm.Pressed += OnSaveFormPressed;");
        sb.AppendLine();
        sb.AppendLine($"{pad}        var btnDeleteForm = FindNodeByName<Button>(this, \"BtnDeleteForm\");");
        sb.AppendLine($"{pad}        if (btnDeleteForm != null)");
        sb.AppendLine($"{pad}            btnDeleteForm.Pressed += OnDeleteFormPressed;");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        sb.AppendLine($"{pad}    private void OnSaveFormPressed()");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        var saved = SaveData();");
        sb.AppendLine($"{pad}        DataSaved?.Invoke(saved);");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        sb.AppendLine($"{pad}    private void OnDeleteFormPressed()");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        if (_currentData != null)");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            if (_currentData.id != 0)");
        sb.AppendLine($"{pad}                DataBaseManager.Instance.RemoveDirectById<{modelCSharpType}>(_currentData.id);");
        sb.AppendLine($"{pad}            var deleted = _currentData;");
        sb.AppendLine($"{pad}            SetData(new {modelCSharpType}());");
        sb.AppendLine($"{pad}            DataDeleted?.Invoke(deleted);");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- InitializeTabVisibility & RefreshTabVisibility ---
        sb.AppendLine($"{pad}    public void InitializeTabVisibility()");
        sb.AppendLine($"{pad}    {{");
        foreach (var cp in controllerProps)
        {
            Type cpType = Nullable.GetUnderlyingType(cp.PropertyType) ?? cp.PropertyType;
            string cleanCp = SanitizeName(cp.Name);
            if (cpType.IsEnum)
            {
                sb.AppendLine($"{pad}        var opt_{cleanCp} = FindNodeByName<OptionButton>(this, \"Opt_{cleanCp}\");");
                sb.AppendLine($"{pad}        if (opt_{cleanCp} != null)");
                sb.AppendLine($"{pad}            opt_{cleanCp}.ItemSelected += OnConditionChanged_{cleanCp};");
            }
            else if (cpType == typeof(bool))
            {
                sb.AppendLine($"{pad}        var chk_{cleanCp} = FindNodeByName<CheckBox>(this, \"Chk_{cleanCp}\");");
                sb.AppendLine($"{pad}        if (chk_{cleanCp} != null)");
                sb.AppendLine($"{pad}            chk_{cleanCp}.Toggled += OnConditionBoolChanged_{cleanCp};");
            }
        }
        sb.AppendLine($"{pad}        RefreshTabVisibility();");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        foreach (var cp in controllerProps)
        {
            Type cpType = Nullable.GetUnderlyingType(cp.PropertyType) ?? cp.PropertyType;
            string cleanCp = SanitizeName(cp.Name);
            if (cpType.IsEnum)
                sb.AppendLine($"{pad}    private void OnConditionChanged_{cleanCp}(long _) => RefreshTabVisibility();");
            else if (cpType == typeof(bool))
                sb.AppendLine($"{pad}    private void OnConditionBoolChanged_{cleanCp}(bool _) => RefreshTabVisibility();");
        }

        if (controllerProps.Length > 0)
            sb.AppendLine();

        sb.AppendLine($"{pad}    public void RefreshTabVisibility()");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        var tabs = FindFirst<TabContainer>(this);");
        sb.AppendLine($"{pad}        if (tabs == null) return;");
        sb.AppendLine($"{pad}        int tabCount = tabs.GetTabCount();");
        sb.AppendLine($"{pad}        for (int i = 0; i < tabCount; i++)");
        sb.AppendLine($"{pad}            tabs.SetTabHidden(i, false);");

        var groupedRules = tabRules
            .GroupBy(r => r.CleanGroupName, StringComparer.Ordinal)
            .ToList();

        foreach (var grp in groupedRules)
        {
            string cleanGroup = grp.Key;
            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            int tabIdx = FindTabIndexByNodeName(tabs, \"{Escape(cleanGroup)}\");");
            sb.AppendLine($"{pad}            if (tabIdx >= 0)");
            sb.AppendLine($"{pad}            {{");
            sb.AppendLine($"{pad}                bool visible = false;");

            foreach (var rule in grp)
            {
                string cleanProp = SanitizeName(rule.PropertyName);
                Type propType = Nullable.GetUnderlyingType(rule.PropertyType) ?? rule.PropertyType;
                string allowedCsv = string.Join(", ", rule.AllowedRawValues.Select(v => $"{v}L"));

                if (propType.IsEnum)
                {
                    sb.AppendLine($"{pad}                {{");
                    sb.AppendLine($"{pad}                    var opt = FindNodeByName<OptionButton>(this, \"Opt_{cleanProp}\");");
                    sb.AppendLine($"{pad}                    if (opt != null && opt.Selected >= 0)");
                    sb.AppendLine($"{pad}                    {{");
                    sb.AppendLine($"{pad}                        long currentVal = opt.GetSelectedId();");
                    sb.AppendLine($"{pad}                        long[] allowed = new long[] {{ {allowedCsv} }};");
                    sb.AppendLine($"{pad}                        if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;");
                    sb.AppendLine($"{pad}                    }}");
                    sb.AppendLine($"{pad}                }}");
                }
                else if (propType == typeof(bool))
                {
                    sb.AppendLine($"{pad}                {{");
                    sb.AppendLine($"{pad}                    var chk = FindNodeByName<CheckBox>(this, \"Chk_{cleanProp}\");");
                    sb.AppendLine($"{pad}                    if (chk != null)");
                    sb.AppendLine($"{pad}                    {{");
                    sb.AppendLine($"{pad}                        long currentVal = chk.ButtonPressed ? 1L : 0L;");
                    sb.AppendLine($"{pad}                        long[] allowed = new long[] {{ {allowedCsv} }};");
                    sb.AppendLine($"{pad}                        if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;");
                    sb.AppendLine($"{pad}                    }}");
                    sb.AppendLine($"{pad}                }}");
                }
            }

            sb.AppendLine($"{pad}                tabs.SetTabHidden(tabIdx, !visible);");
            sb.AppendLine($"{pad}            }}");
            sb.AppendLine($"{pad}        }}");
        }

        sb.AppendLine($"{pad}        if (tabs.CurrentTab >= 0 && tabs.CurrentTab < tabCount && tabs.IsTabHidden(tabs.CurrentTab))");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            for (int i = 0; i < tabCount; i++)");
        sb.AppendLine($"{pad}            {{");
        sb.AppendLine($"{pad}                if (!tabs.IsTabHidden(i))");
        sb.AppendLine($"{pad}                {{");
        sb.AppendLine($"{pad}                    tabs.CurrentTab = i;");
        sb.AppendLine($"{pad}                    break;");
        sb.AppendLine($"{pad}                }}");
        sb.AppendLine($"{pad}            }}");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        sb.AppendLine($"{pad}    private static int FindTabIndexByNodeName(TabContainer tabs, string nodeName)");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        if (tabs == null || string.IsNullOrEmpty(nodeName)) return -1;");
        sb.AppendLine($"{pad}        int count = tabs.GetTabCount();");
        sb.AppendLine($"{pad}        for (int i = 0; i < count; i++)");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            var tabCtrl = tabs.GetTabControl(i);");
        sb.AppendLine($"{pad}            if (tabCtrl != null && tabCtrl.Name == nodeName)");
        sb.AppendLine($"{pad}                return i;");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}        return -1;");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- Métodos de listas ---
        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            Type itemType = ResolveItemType(Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            string itemCSharpType = GetCSharpType(itemType);

            sb.AppendLine($"{pad}    public void ClearRows_{cleanProp}()");
            sb.AppendLine($"{pad}    {{");
            sb.AppendLine($"{pad}        _listRows_{cleanProp}.Clear();");
            sb.AppendLine($"{pad}        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, \"Rows_{cleanProp}_\");");
            sb.AppendLine($"{pad}        if (rowsContainer == null) return;");
            sb.AppendLine($"{pad}        foreach (Node child in rowsContainer.GetChildren())");
            sb.AppendLine($"{pad}            child.QueueFree();");
            sb.AppendLine($"{pad}    }}");
            sb.AppendLine();

            sb.AppendLine($"{pad}    private void OnAdd_{cleanProp}() => AddRow_{cleanProp}(default({itemCSharpType}));");
            sb.AppendLine();
            sb.AppendLine($"{pad}    public void AddRow_{cleanProp}({itemCSharpType} existingItem = default)");
            sb.AppendLine($"{pad}    {{");
            sb.AppendLine($"{pad}        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, \"Rows_{cleanProp}_\");");
            sb.AppendLine($"{pad}        if (rowsContainer == null) return;");
            sb.AppendLine($"{pad}        var row = new HBoxContainer {{ SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) }};");
            sb.AppendLine($"{pad}        row.AddThemeConstantOverride(\"separation\", 6);");
            bool isNullableOrRef = !itemType.IsValueType || Nullable.GetUnderlyingType(itemType) != null;
            if (IsSimpleOrEnum(itemType))
            {
                EmitControl(sb, pad + "        ", "ctrl", itemType, itemType.Name);
                if (isNullableOrRef)
                {
                    sb.AppendLine($"{pad}        if (existingItem != null)");
                    sb.AppendLine($"{pad}        {{");
                    EmitWrite(sb, pad + "            ", "ctrl", itemType, "existingItem");
                    sb.AppendLine($"{pad}        }}");
                }
                else
                {
                    EmitWrite(sb, pad + "        ", "ctrl", itemType, "existingItem");
                }
                sb.AppendLine($"{pad}        row.AddChild(ctrl);");
            }
            else
            {
                var subProps = itemType
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType) && !IsIgnoredProperty(p))
                    .ToArray();

                foreach (var sp in subProps)
                {
                    Type spType = Nullable.GetUnderlyingType(sp.PropertyType) ?? sp.PropertyType;
                    string cleanSub = SanitizeName(sp.Name);
                    string ctrlVar = $"ctrl_{cleanSub}";

                    sb.AppendLine($"{pad}        row.AddChild(new Label {{ Name = \"RowLbl_{cleanSub}\", Text = \"{Escape(sp.Name)}\", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = VerticalAlignment.Center }});");
                    EmitControl(sb, pad + "        ", ctrlVar, spType, sp.Name);
                    if (isNullableOrRef)
                    {
                        sb.AppendLine($"{pad}        if (existingItem != null)");
                        sb.AppendLine($"{pad}        {{");
                        EmitWrite(sb, pad + "            ", ctrlVar, spType, $"existingItem.{sp.Name}");
                        sb.AppendLine($"{pad}        }}");
                    }
                    else
                    {
                        EmitWrite(sb, pad + "        ", ctrlVar, spType, $"existingItem.{sp.Name}");
                    }
                    sb.AppendLine($"{pad}        row.AddChild({ctrlVar});");
                }
            }

            sb.AppendLine($"{pad}        var removeBtn = new Button {{ Name = \"BtnRemoveRow\", Text = \"X\", TooltipText = \"Quitar elemento\" }};");
            sb.AppendLine($"{pad}        removeBtn.Pressed += () => {{ _listRows_{cleanProp}.Remove(row); row.QueueFree(); }};");
            sb.AppendLine($"{pad}        row.AddChild(removeBtn);");
            sb.AppendLine($"{pad}        _listRows_{cleanProp}.Add(row);");
            sb.AppendLine($"{pad}        rowsContainer.AddChild(row);");
            sb.AppendLine($"{pad}    }}");
            sb.AppendLine();

            sb.AppendLine($"{pad}    public List<{itemCSharpType}> Collect_{cleanProp}()");
            sb.AppendLine($"{pad}    {{");
            sb.AppendLine($"{pad}        var items = new List<{itemCSharpType}>();");
            sb.AppendLine($"{pad}        for (int i = _listRows_{cleanProp}.Count - 1; i >= 0; i--)");
            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            var r = _listRows_{cleanProp}[i];");
            sb.AppendLine($"{pad}            if (!GodotObject.IsInstanceValid(r) || r.IsQueuedForDeletion() || r.GetParent() == null)");
            sb.AppendLine($"{pad}                _listRows_{cleanProp}.RemoveAt(i);");
            sb.AppendLine($"{pad}        }}");
            sb.AppendLine($"{pad}        foreach (var row in _listRows_{cleanProp})");
            sb.AppendLine($"{pad}        {{");

            if (IsSimpleOrEnum(itemType))
            {
                string ctrlType = GetControlType(itemType);
                sb.AppendLine($"{pad}            var ctrl = FindFirst<{ctrlType}>(row);");
                sb.AppendLine($"{pad}            if (ctrl != null) items.Add({GetReadExpr("ctrl", itemType)});");
            }
            else
            {
                var subProps = itemType
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType) && !IsIgnoredProperty(p))
                    .ToArray();

                sb.AppendLine($"{pad}            var obj = new {itemCSharpType}();");
                foreach (var sp in subProps)
                {
                    Type spType = Nullable.GetUnderlyingType(sp.PropertyType) ?? sp.PropertyType;
                    string cleanSub = SanitizeName(sp.Name);
                    string ctrlType = GetControlType(spType);
                    string nodeName = GetControlNodeName(spType, cleanSub);
                    string ctrlVar = $"ctrl_{cleanSub}";

                    sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(row, \"{nodeName}\");");
                    sb.AppendLine($"{pad}            if ({ctrlVar} != null) obj.{sp.Name} = {GetReadExpr(ctrlVar, spType)};");
                }
                sb.AppendLine($"{pad}            items.Add(obj);");
            }

            sb.AppendLine($"{pad}        }}");
            sb.AppendLine($"{pad}        return items;");
            sb.AppendLine($"{pad}    }}");
            sb.AppendLine();
        }

        sb.AppendLine($"{pad}    private static T FindNodeByName<T>(Node root, string name) where T : Node");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        if (root == null || string.IsNullOrEmpty(name)) return null;");
        sb.AppendLine($"{pad}        if (root.Name == name && root is T match) return match;");
        sb.AppendLine($"{pad}        foreach (Node child in root.GetChildren())");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            var found = FindNodeByName<T>(child, name);");
        sb.AppendLine($"{pad}            if (found != null) return found;");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}        return null;");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        sb.AppendLine($"{pad}    private static T FindNodeByPrefix<T>(Node root, string prefix) where T : Node");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        if (root == null || string.IsNullOrEmpty(prefix)) return null;");
        sb.AppendLine($"{pad}        if (root is T match && root.Name.ToString().StartsWith(prefix, StringComparison.Ordinal)) return match;");
        sb.AppendLine($"{pad}        foreach (Node child in root.GetChildren())");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            var found = FindNodeByPrefix<T>(child, prefix);");
        sb.AppendLine($"{pad}            if (found != null) return found;");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}        return null;");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        sb.AppendLine($"{pad}    private static T FindFirst<T>(Node root) where T : Node");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        if (root == null) return null;");
        sb.AppendLine($"{pad}        if (root is T match) return match;");
        sb.AppendLine($"{pad}        foreach (Node child in root.GetChildren())");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            var found = FindFirst<T>(child);");
        sb.AppendLine($"{pad}            if (found != null) return found;");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}        return null;");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine($"{pad}}}");

        if (!string.IsNullOrWhiteSpace(@namespace))
            sb.AppendLine("}");

        return sb.ToString();
    }

    private static bool IsIgnoredProperty(PropertyInfo prop)
    {
        foreach (var attr in prop.GetCustomAttributes(inherit: false))
        {
            string attrName = attr.GetType().Name;
            if (attrName == "UiIgnoreAttribute")
                return true;

            if (attrName == "UiGroupAttribute")
            {
                var ignoreProp = attr.GetType().GetProperty("Ignore");
                if (ignoreProp?.GetValue(attr) is true)
                    return true;
            }
        }
        return false;
    }

    private static bool IsSupportedScalarOrEnum(Type t) =>
        t == typeof(string) || t == typeof(bool) || t.IsEnum || IsNumeric(t);

    private static List<TabGroupRule> ExtractTabRules(Type modelType, PropertyInfo[] props)
    {
        var rules = new List<TabGroupRule>();
        string currentGroup = "General";

        foreach (var prop in props)
        {
            var attr = prop.GetCustomAttributes(inherit: false)
                .FirstOrDefault(a => a.GetType().Name == "UiGroupAttribute");

            if (attr != null)
            {
                var attrType = attr.GetType();
                var groupVal = attrType.GetProperty("Group")?.GetValue(attr) as string;
                if (!string.IsNullOrWhiteSpace(groupVal))
                    currentGroup = groupVal;

                string showWhenProp = attrType.GetProperty("ShowWhenProperty")?.GetValue(attr) as string;
                var showWhenVals = attrType.GetProperty("ShowWhenValues")?.GetValue(attr) as IEnumerable;

                if (!string.IsNullOrWhiteSpace(showWhenProp) && showWhenVals != null)
                {
                    var targetProp = props.FirstOrDefault(p => string.Equals(p.Name, showWhenProp, StringComparison.Ordinal));
                    if (targetProp != null)
                    {
                        var allowed = new List<long>();
                        foreach (var raw in showWhenVals)
                        {
                            if (TryConvertConditionVal(raw, out long num))
                                allowed.Add(num);
                        }

                        if (allowed.Count > 0)
                        {
                            rules.Add(new TabGroupRule(
                                GroupName: currentGroup,
                                CleanGroupName: SanitizeName(currentGroup),
                                PropertyName: targetProp.Name,
                                PropertyType: targetProp.PropertyType,
                                AllowedRawValues: allowed));
                        }
                    }
                }
            }
        }

        return rules;
    }

    private static bool TryConvertConditionVal(object raw, out long value)
    {
        value = 0;
        if (raw == null) return false;
        if (raw is bool b) { value = b ? 1L : 0L; return true; }
        if (raw is Enum) { value = Convert.ToInt64(raw); return true; }
        if (raw is sbyte or byte or short or ushort or int or uint or long or ulong)
        {
            value = Convert.ToInt64(raw);
            return true;
        }
        return false;
    }

    private static string ResolveBaseDirectory(Type modelType, string referencePath)
    {
        if (!string.IsNullOrWhiteSpace(referencePath))
        {
            string globalPath = referencePath.StartsWith("res://", StringComparison.OrdinalIgnoreCase)
                ? ProjectSettings.GlobalizePath(referencePath)
                : referencePath;

            if (File.Exists(globalPath))
                return Path.GetDirectoryName(globalPath)!;
            if (Directory.Exists(globalPath))
                return globalPath;
        }

        string projectRoot = ProjectSettings.GlobalizePath("res://");
        if (Directory.Exists(projectRoot))
        {
            foreach (string file in Directory.EnumerateFiles(projectRoot, "*.cs", SearchOption.AllDirectories))
            {
                if (file.EndsWith(".generatedWindow.cs", StringComparison.OrdinalIgnoreCase) ||
                    file.Contains($"{Path.DirectorySeparatorChar}UIGenerate{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
                    continue;

                string text = File.ReadAllText(file);
                if (text.Contains($"class {modelType.Name}") || text.Contains($"struct {modelType.Name}"))
                    return Path.GetDirectoryName(file)!;
            }
        }

        return projectRoot;
    }

    private static void EmitControl(StringBuilder sb, string pad, string varName, Type fieldType, string fieldName)
    {
        string clean = SanitizeName(fieldName);
        if (fieldType == typeof(string))
            sb.AppendLine($"{pad}var {varName} = new LineEdit {{ Name = \"Input_{clean}\", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill }};");
        else if (fieldType == typeof(bool))
            sb.AppendLine($"{pad}var {varName} = new CheckBox {{ Name = \"Chk_{clean}\" }};");
        else if (fieldType.IsEnum)
        {
            sb.AppendLine($"{pad}var {varName} = new OptionButton {{ Name = \"Opt_{clean}\", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill }};");
            foreach (var name in Enum.GetNames(fieldType))
            {
                int val = Convert.ToInt32(Enum.Parse(fieldType, name));
                sb.AppendLine($"{pad}{varName}.AddItem(\"{Escape(name)}\", {val});");
            }
        }
        else if (IsNumeric(fieldType))
        {
            bool isDec = fieldType == typeof(float) || fieldType == typeof(double) || fieldType == typeof(decimal);
            string step = isDec ? "0.01" : "1";
            sb.AppendLine($"{pad}var {varName} = new SpinBox {{ Name = \"Spin_{clean}\", MinValue = -999999999, MaxValue = 999999999, Step = {step}, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill }};");
        }
        else
            sb.AppendLine($"{pad}var {varName} = new Label {{ Name = \"Info_{clean}\", Text = \"[{Escape(fieldType.Name)}]\" }};");
    }

    private static void EmitWrite(StringBuilder sb, string pad, string varName, Type fieldType, string expr)
    {
        if (fieldType == typeof(string))
            sb.AppendLine($"{pad}{varName}.Text = {expr}?.ToString() ?? string.Empty;");
        else if (fieldType == typeof(bool))
            sb.AppendLine($"{pad}{varName}.ButtonPressed = {expr};");
        else if (fieldType.IsEnum)
            sb.AppendLine($"{pad}{{ int idx = {varName}.GetItemIndex((int){expr}); if (idx >= 0) {varName}.Select(idx); }}");
        else if (IsNumeric(fieldType))
            sb.AppendLine($"{pad}{varName}.Value = Convert.ToDouble({expr}, CultureInfo.InvariantCulture);");
    }

    private static string GetReadExpr(string varName, Type fieldType)
    {
        if (fieldType == typeof(string)) return $"{varName}.Text";
        if (fieldType == typeof(bool)) return $"{varName}.ButtonPressed";
        if (fieldType.IsEnum) return $"({GetCSharpType(fieldType)}){varName}.GetSelectedId()";
        if (fieldType == typeof(int)) return $"(int)Math.Round({varName}.Value)";
        if (fieldType == typeof(long)) return $"(long)Math.Round({varName}.Value)";
        if (fieldType == typeof(float)) return $"(float){varName}.Value";
        if (fieldType == typeof(double)) return $"{varName}.Value";
        if (fieldType == typeof(decimal)) return $"Convert.ToDecimal({varName}.Value, CultureInfo.InvariantCulture)";
        return "default";
    }

    private static string GetControlType(Type t) =>
        t == typeof(string) ? "LineEdit" :
        t == typeof(bool) ? "CheckBox" :
        t.IsEnum ? "OptionButton" :
        IsNumeric(t) ? "SpinBox" : "Label";

    private static string GetControlNodeName(Type t, string cleanField) =>
        t == typeof(string) ? $"Input_{cleanField}" :
        t == typeof(bool) ? $"Chk_{cleanField}" :
        t.IsEnum ? $"Opt_{cleanField}" :
        IsNumeric(t) ? $"Spin_{cleanField}" : $"Info_{cleanField}";

    private static string GetCSharpType(Type t) =>
        t == typeof(string) ? "string" :
        t == typeof(bool) ? "bool" :
        t == typeof(int) ? "int" :
        t == typeof(long) ? "long" :
        t == typeof(float) ? "float" :
        t == typeof(double) ? "double" :
        t == typeof(decimal) ? "decimal" :
        (t.FullName?.Replace('+', '.') ?? t.Name);

    private static bool IsNumeric(Type t) =>
        t == typeof(int) || t == typeof(long) || t == typeof(float) || t == typeof(double) || t == typeof(decimal);

    private static bool IsListType(Type t)
    {
        var u = Nullable.GetUnderlyingType(t) ?? t;
        return typeof(IEnumerable).IsAssignableFrom(u) && u != typeof(string);
    }

    private static Type ResolveItemType(Type listType)
    {
        if (listType.IsArray) return listType.GetElementType() ?? typeof(object);
        if (listType.IsGenericType) return listType.GetGenericArguments()[0];
        return typeof(object);
    }

    private static bool IsSimpleOrEnum(Type t)
    {
        var u = Nullable.GetUnderlyingType(t) ?? t;
        return u.IsPrimitive || u.IsEnum || u == typeof(string) || u == typeof(decimal);
    }

    private static string SanitizeName(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "Node";
        string s = raw.Trim();
        foreach (char c in new[] { '@', '.', ':', '/', '\\', '"', '%' })
            s = s.Replace(c, '_');
        s = s.TrimStart('_');
        return string.IsNullOrWhiteSpace(s) ? "Node" : s;
    }

    private static string Escape(string s) =>
        s?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? string.Empty;
}