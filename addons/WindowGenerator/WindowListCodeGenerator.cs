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

        var listProps = modelType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite && p.Name != "Id" && IsListType(p.PropertyType))
            .ToArray();

        var sb = new StringBuilder();
        sb.AppendLine("// AUTO-GENERATED FILE. DO NOT EDIT.");
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Collections.Generic;");
        sb.AppendLine("using System.Globalization;");
        sb.AppendLine("using Godot;");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(@namespace))
        {
            sb.AppendLine($"namespace {@namespace}");
            sb.AppendLine("{");
        }

        string pad = !string.IsNullOrWhiteSpace(@namespace) ? "    " : string.Empty;

        sb.AppendLine($"{pad}public partial class {safeClassName} : {safeBaseClass}");
        sb.AppendLine($"{pad}{{");

        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            sb.AppendLine($"{pad}    private readonly List<HBoxContainer> _listRows_{cleanProp} = new();");
        }

        sb.AppendLine();
        sb.AppendLine($"{pad}    public void InitializeListAddButtons()");
        sb.AppendLine($"{pad}    {{");
        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            sb.AppendLine($"{pad}        var btnAdd_{cleanProp} = FindNodeByName<Button>(this, \"BtnAdd_{cleanProp}\");");
            sb.AppendLine($"{pad}        if (btnAdd_{cleanProp} != null)");
            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            btnAdd_{cleanProp}.Pressed -= OnAdd_{cleanProp};");
            sb.AppendLine($"{pad}            btnAdd_{cleanProp}.Pressed += OnAdd_{cleanProp};");
            sb.AppendLine($"{pad}        }}");
        }
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            Type itemType = ResolveItemType(Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            string itemCSharpType = GetCSharpType(itemType);

            sb.AppendLine($"{pad}    private void OnAdd_{cleanProp}() => AddRow_{cleanProp}(default({itemCSharpType}));");
            sb.AppendLine();
            sb.AppendLine($"{pad}    public void AddRow_{cleanProp}({itemCSharpType} existingItem = default)");
            sb.AppendLine($"{pad}    {{");
            sb.AppendLine($"{pad}        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, \"Rows_{cleanProp}_\");");
            sb.AppendLine($"{pad}        if (rowsContainer == null) return;");
            sb.AppendLine($"{pad}        var row = new HBoxContainer {{ SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) }};");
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
                    .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType))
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
                    .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType))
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
            sb.AppendLine($"{pad}var {varName} = new LineEdit {{ Name = \"Input_{clean}\", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill }};");
        else if (fieldType == typeof(bool))
            sb.AppendLine($"{pad}var {varName} = new CheckBox {{ Name = \"Chk_{clean}\" }};");
        else if (fieldType.IsEnum)
        {
            sb.AppendLine($"{pad}var {varName} = new OptionButton {{ Name = \"Opt_{clean}\", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill }};");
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
            sb.AppendLine($"{pad}var {varName} = new SpinBox {{ Name = \"Spin_{clean}\", MinValue = -999999999, MaxValue = 999999999, Step = {step}, AllowGreater = true, AllowLesser = true, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill }};");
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