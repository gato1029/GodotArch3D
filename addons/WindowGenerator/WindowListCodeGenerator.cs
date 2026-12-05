using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Godot;

public interface IGeneratedDataWindow<T>
{
    event Action<T> DataSaved;
    event Action<T> DataDeleted;
    void SetData(T data);
}

public static class WindowListCodeGenerator
{
    private sealed record TabGroupRule(
        string GroupName,
        string CleanGroupName,
        string PropertyName,
        Type PropertyType,
        List<long> AllowedRawValues);

    private sealed record FieldRule(
        string TargetPropertyName,
        Type TargetPropertyType,
        bool IsMultiline,
        bool IsListOrNested,
        string ControllerPropertyName,
        Type ControllerPropertyType,
        List<long> AllowedRawValues);

    private sealed record SelectorBindingInfo(
        string FieldName,
        string CleanFieldName,
        Type TargetSelectorType);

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

        EnsureReadyInitializationCalls(cleanClassName, referencePath, uiGenerateDir);

        return filePath;
    }

    public static void EnsureReadyInitializationCalls(string className, string referencePath = null, string uiGenerateDir = null)
    {
        if (string.IsNullOrWhiteSpace(className))
            return;

        string targetFile = FindClassSourceFile(className, referencePath, uiGenerateDir);
        if (string.IsNullOrWhiteSpace(targetFile) || !File.Exists(targetFile))
            return;

        string originalContent = File.ReadAllText(targetFile);
        Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        string lineEnding = DetectLineEnding(originalContent);

        var readyMatch = Regex.Match(
            originalContent,
            @"(?<sig>(?:public|protected|private|internal)?\s*(?:override\s+)?void\s+_Ready\s*\(\s*\)\s*)\{",
            RegexOptions.Multiline);

        if (readyMatch.Success)
        {
            int openBraceIdx = readyMatch.Index + readyMatch.Length - 1;
            int closeBraceIdx = FindMatchingBrace(originalContent, openBraceIdx);
            if (closeBraceIdx <= openBraceIdx)
                return;

            string body = originalContent.Substring(openBraceIdx + 1, closeBraceIdx - openBraceIdx - 1);

            bool hasTabInit = Regex.IsMatch(body, @"\bInitializeTabVisibility\s*\(\s*\)\s*;");
            bool hasListInit = Regex.IsMatch(body, @"\bInitializeListAddButtons\s*\(\s*\)\s*;");
            bool hasSelectorInit = Regex.IsMatch(body, @"\bInitializeSelectors\s*\(\s*\)\s*;");

            if (hasTabInit && hasListInit && hasSelectorInit)
                return;

            string bodyIndent = DetectBodyIndent(body, originalContent, readyMatch.Index);

            var initUiLineMatch = Regex.Match(
                body,
                @"^(?<indent>[ \t]*)InitializeUI\s*\(\s*\)\s*;[^\r\n]*(\r?\n|$)",
                RegexOptions.Multiline);

            string updatedBody;
            if (initUiLineMatch.Success)
            {
                string uiIndent = initUiLineMatch.Groups["indent"].Value;
                var newLines = new List<string>();
                if (!hasTabInit)
                    newLines.Add($"{uiIndent}InitializeTabVisibility(); // Generado de forma automatica");
                if (!hasListInit)
                    newLines.Add($"{uiIndent}InitializeListAddButtons(); // Generado de forma automatica");
                if (!hasSelectorInit)
                    newLines.Add($"{uiIndent}InitializeSelectors(); // Generado de forma automatica");

                string matchedLine = initUiLineMatch.Value;
                string lineBreak = matchedLine.EndsWith("\r\n", StringComparison.Ordinal)
                    ? "\r\n"
                    : (matchedLine.EndsWith("\n", StringComparison.Ordinal) ? "\n" : lineEnding);

                string cleanMatchedLine = matchedLine.EndsWith("\r\n", StringComparison.Ordinal)
                    ? matchedLine[..^2]
                    : (matchedLine.EndsWith("\n", StringComparison.Ordinal) ? matchedLine[..^1] : matchedLine);

                string replacement = cleanMatchedLine + lineBreak + string.Join(lineBreak, newLines) + lineBreak;
                updatedBody = body.Remove(initUiLineMatch.Index, initUiLineMatch.Length)
                                  .Insert(initUiLineMatch.Index, replacement);
            }
            else
            {
                var linesToInsert = new List<string>();
                if (!hasTabInit)
                    linesToInsert.Add($"{bodyIndent}InitializeTabVisibility(); // Generado de forma automatica");
                if (!hasListInit)
                    linesToInsert.Add($"{bodyIndent}InitializeListAddButtons(); // Generado de forma automatica");
                if (!hasSelectorInit)
                    linesToInsert.Add($"{bodyIndent}InitializeSelectors(); // Generado de forma automatica");

                string insertionBlock = string.Join(lineEnding, linesToInsert);
                string prefix = body.StartsWith("\r\n", StringComparison.Ordinal) || body.StartsWith("\n", StringComparison.Ordinal)
                    ? string.Empty
                    : lineEnding;

                updatedBody = $"{prefix}{insertionBlock}{lineEnding}{body}";
            }

            string updated =
                originalContent.Substring(0, openBraceIdx + 1) +
                updatedBody +
                originalContent.Substring(closeBraceIdx);

            if (!string.Equals(updated, originalContent, StringComparison.Ordinal))
                File.WriteAllText(targetFile, updated, encoding);

            return;
        }

        var classMatch = Regex.Match(
            originalContent,
            $@"\b(?:partial\s+)?class\s+{Regex.Escape(className)}\b[^{{]*\{{",
            RegexOptions.Multiline);

        if (!classMatch.Success)
            return;

        int classOpenIdx = classMatch.Index + classMatch.Length - 1;
        int classCloseIdx = FindMatchingBrace(originalContent, classOpenIdx);
        if (classCloseIdx <= classOpenIdx)
            return;

        string classIndent = DetectMemberIndent(originalContent, classOpenIdx);
        string innerIndent = classIndent + "    ";

        string newReadyBlock =
            $"{lineEnding}{classIndent}public override void _Ready(){lineEnding}" +
            $"{classIndent}{{{lineEnding}" +
            $"{innerIndent}InitializeTabVisibility(); // Generado de forma automatica{lineEnding}" +
            $"{innerIndent}InitializeListAddButtons(); // Generado de forma automatica{lineEnding}" +
            $"{innerIndent}InitializeSelectors(); // Generado de forma automatica{lineEnding}" +
            $"{classIndent}}}{lineEnding}";

        string updatedWithReady =
            originalContent.Substring(0, classCloseIdx) +
            newReadyBlock +
            originalContent.Substring(classCloseIdx);

        if (!string.Equals(updatedWithReady, originalContent, StringComparison.Ordinal))
            File.WriteAllText(targetFile, updatedWithReady, encoding);
    }

    private static string DetectLineEnding(string content) =>
        content.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";

    private static string FindClassSourceFile(string className, string referencePath, string uiGenerateDir = null)
    {
        var candidateDirs = new List<string>();

        if (!string.IsNullOrWhiteSpace(uiGenerateDir))
        {
            var parentOfUiGen = Directory.GetParent(uiGenerateDir)?.FullName;
            if (!string.IsNullOrWhiteSpace(parentOfUiGen) && Directory.Exists(parentOfUiGen))
                candidateDirs.Add(parentOfUiGen);
        }

        if (!string.IsNullOrWhiteSpace(referencePath))
        {
            string globalPath = referencePath.StartsWith("res://", StringComparison.OrdinalIgnoreCase)
                ? ProjectSettings.GlobalizePath(referencePath)
                : referencePath;

            string dir = File.Exists(globalPath) ? Path.GetDirectoryName(globalPath) : globalPath;
            if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) &&
                !candidateDirs.Contains(dir, StringComparer.OrdinalIgnoreCase))
                candidateDirs.Add(dir);
        }

        string classPattern = $@"\b(?:partial\s+)?class\s+{Regex.Escape(className)}\b";

        foreach (string dir in candidateDirs)
        {
            foreach (string file in Directory.EnumerateFiles(dir, "*.cs", SearchOption.TopDirectoryOnly))
            {
                if (IsGeneratedFile(file))
                    continue;

                string text = File.ReadAllText(file);
                if (Regex.IsMatch(text, classPattern))
                    return file;
            }
        }

        string projectRoot = ProjectSettings.GlobalizePath("res://");
        if (Directory.Exists(projectRoot))
        {
            foreach (string file in Directory.EnumerateFiles(projectRoot, "*.cs", SearchOption.AllDirectories))
            {
                if (IsGeneratedFile(file))
                    continue;

                string text = File.ReadAllText(file);
                if (Regex.IsMatch(text, classPattern))
                    return file;
            }
        }

        return null;
    }

    private static bool IsGeneratedFile(string filePath)
    {
        return filePath.EndsWith(".generatedWindow.cs", StringComparison.OrdinalIgnoreCase) ||
               filePath.Contains($"{Path.DirectorySeparatorChar}UIGenerate{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
               filePath.Contains($"{Path.AltDirectorySeparatorChar}UIGenerate{Path.AltDirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase);
    }

    private static int FindMatchingBrace(string content, int openBraceIndex)
    {
        int depth = 0;
        bool inString = false;
        bool inVerbatimString = false;
        bool inChar = false;
        bool inLineComment = false;
        bool inBlockComment = false;

        for (int i = openBraceIndex; i < content.Length; i++)
        {
            char c = content[i];
            char next = i + 1 < content.Length ? content[i + 1] : '\0';

            if (inLineComment)
            {
                if (c == '\n')
                    inLineComment = false;
                continue;
            }

            if (inBlockComment)
            {
                if (c == '*' && next == '/')
                {
                    inBlockComment = false;
                    i++;
                }
                continue;
            }

            if (inVerbatimString)
            {
                if (c == '"')
                {
                    if (next == '"')
                        i++;
                    else
                        inVerbatimString = false;
                }
                continue;
            }

            if (inString)
            {
                if (c == '\\')
                    i++;
                else if (c == '"')
                    inString = false;
                continue;
            }

            if (inChar)
            {
                if (c == '\\')
                    i++;
                else if (c == '\'')
                    inChar = false;
                continue;
            }

            if (c == '/' && next == '/')
            {
                inLineComment = true;
                i++;
                continue;
            }

            if (c == '/' && next == '*')
            {
                inBlockComment = true;
                i++;
                continue;
            }

            if (c == '@' && next == '"')
            {
                inVerbatimString = true;
                i++;
                continue;
            }

            if (c == '"')
            {
                inString = true;
                continue;
            }

            if (c == '\'')
            {
                inChar = true;
                continue;
            }

            if (c == '{')
                depth++;
            else if (c == '}')
            {
                depth--;
                if (depth == 0)
                    return i;
            }
        }

        return -1;
    }

    private static string DetectBodyIndent(string body, string fullContent, int methodStartIndex)
    {
        foreach (string rawLine in body.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
        {
            if (!string.IsNullOrWhiteSpace(rawLine))
            {
                int leadingSpaces = 0;
                while (leadingSpaces < rawLine.Length && (rawLine[leadingSpaces] == ' ' || rawLine[leadingSpaces] == '\t'))
                    leadingSpaces++;
                return rawLine.Substring(0, leadingSpaces);
            }
        }

        int lineStart = fullContent.LastIndexOf('\n', Math.Max(0, methodStartIndex - 1));
        string methodLine = lineStart >= 0 ? fullContent.Substring(lineStart + 1, methodStartIndex - lineStart - 1) : string.Empty;
        string methodIndent = new string(methodLine.TakeWhile(ch => ch == ' ' || ch == '\t').ToArray());
        return methodIndent + "    ";
    }

    private static string DetectMemberIndent(string fullContent, int classOpenBraceIndex)
    {
        int lineStart = fullContent.LastIndexOf('\n', Math.Max(0, classOpenBraceIndex - 1));
        string classLine = lineStart >= 0 ? fullContent.Substring(lineStart + 1, classOpenBraceIndex - lineStart - 1) : string.Empty;
        string classIndent = new string(classLine.TakeWhile(ch => ch == ' ' || ch == '\t').ToArray());
        return classIndent + "    ";
    }

    private static void AppendAutoMethodComment(StringBuilder sb, string pad, string summaryText)
    {
        sb.AppendLine($"{pad}    /// <summary>");
        sb.AppendLine($"{pad}    /// Generado automáticamente por WindowListCodeGenerator: {summaryText}");
        sb.AppendLine($"{pad}    /// </summary>");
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
        bool isValueTypeModel = modelType.IsValueType && !modelType.IsEnum;
        string defaultModelExpr = isValueTypeModel ? $"default({modelCSharpType})" : $"new {modelCSharpType}()";

        var idProp = modelType.GetProperty("id", BindingFlags.Public | BindingFlags.Instance)
                     ?? modelType.GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
        bool hasIdProp = idProp != null;
        string idMemberName = idProp?.Name ?? "id";
        Type idType = Nullable.GetUnderlyingType(idProp?.PropertyType ?? typeof(long)) ?? (idProp?.PropertyType ?? typeof(long));
        string idCSharpType = GetCSharpType(idType);
        string zeroIdExpr = idType == typeof(long) ? "0L" : "0";

        var allProps = modelType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite && !string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase))
            .Where(p => !IsIgnoredProperty(p))
            .ToArray();

        var scalarProps = allProps
            .Where(p => !IsListType(p.PropertyType) && !IsNestedModelOrStruct(p.PropertyType) &&
                        IsSupportedScalarOrEnum(Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType))
            .ToArray();

        var nestedProps = allProps
            .Where(p => !IsListType(p.PropertyType) && IsNestedModelOrStruct(p.PropertyType))
            .ToArray();

        var listProps = allProps
            .Where(p => IsListType(p.PropertyType))
            .ToArray();

        var selectorBindings = ExtractSelectorBindings(scalarProps, nestedProps);
        var tabRules = ExtractTabRules(allProps);
        var fieldRules = ExtractFieldRules(allProps);

        var controllerPropNames = tabRules.Select(r => r.PropertyName)
            .Concat(fieldRules.Select(r => r.ControllerPropertyName))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        var controllerProps = controllerPropNames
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
        sb.AppendLine("using Environment = System.Environment;");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(@namespace))
        {
            sb.AppendLine($"namespace {@namespace}");
            sb.AppendLine("{");
        }

        string pad = !string.IsNullOrWhiteSpace(@namespace) ? "    " : string.Empty;

        sb.AppendLine($"{pad}public partial class {safeClassName} : {safeBaseClass}, IGeneratedDataWindow<{modelCSharpType}>");
        sb.AppendLine($"{pad}{{");

        sb.AppendLine($"{pad}    private {modelCSharpType} _currentData = {defaultModelExpr};");
        sb.AppendLine($"{pad}    public {modelCSharpType} CurrentData => _currentData;");
        sb.AppendLine($"{pad}    public event Action<{modelCSharpType}> DataSaved;");
        sb.AppendLine($"{pad}    public event Action<{modelCSharpType}> DataDeleted;");

        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            sb.AppendLine($"{pad}    private readonly List<HBoxContainer> _listRows_{cleanProp} = new();");
        }

        sb.AppendLine();

        // --- InitializeSelectors ---
        AppendAutoMethodComment(sb, pad, "Enlaza cada ControlSelectorGeneric con su tipo de dato (IdDataLong o IdData) mediante BindType.");
        sb.AppendLine($"{pad}    public void InitializeSelectors() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        if (selectorBindings.Count == 0)
        {
            sb.AppendLine($"{pad}        // Sin selectores configurados");
        }
        else
        {
            foreach (var sel in selectorBindings)
            {
                string selectorNodeName = $"Selector_{sel.CleanFieldName}";
                string selectorVar = $"sel_{sel.CleanFieldName}";
                string targetTypeCSharp = GetCSharpType(sel.TargetSelectorType);

                sb.AppendLine($"{pad}        {{");
                sb.AppendLine($"{pad}            var {selectorVar} = FindNodeByName<ControlSelectorGeneric>(this, \"{selectorNodeName}\");");
                sb.AppendLine($"{pad}            if ({selectorVar} != null)");
                if (sel.TargetSelectorType.IsPublic || sel.TargetSelectorType.IsNestedPublic)
                    sb.AppendLine($"{pad}                {selectorVar}.BindType<{targetTypeCSharp}>();");
                else
                    sb.AppendLine($"{pad}                {selectorVar}.BindType(typeof({targetTypeCSharp}));");
                sb.AppendLine($"{pad}        }}");
            }
        }
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- SetData ---
        AppendAutoMethodComment(sb, pad, $"Carga los datos de {modelCSharpType} en los controles de la interfaz y refresca visibilidad.");
        sb.AppendLine($"{pad}    public void SetData({modelCSharpType} data) // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        if (isValueTypeModel)
            sb.AppendLine($"{pad}        _currentData = data;");
        else
            sb.AppendLine($"{pad}        _currentData = data ?? {defaultModelExpr};");

        foreach (var prop in scalarProps)
        {
            Type pType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            string cleanProp = SanitizeName(prop.Name);
            Type selectorType = GetSelectorTargetType(prop);
            bool isSelector = IsSupportedSelectorBinding(pType, selectorType);
            bool isMultiline = IsMultilineProperty(prop);

            string ctrlType = isSelector ? "ControlSelectorGeneric" : GetControlType(pType, isMultiline);
            string nodeName = isSelector ? $"Selector_{cleanProp}" : GetControlNodeName(pType, cleanProp, isMultiline);
            string ctrlVar = $"ctrl_{cleanProp}";

            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(this, \"{nodeName}\");");
            sb.AppendLine($"{pad}            if ({ctrlVar} != null)");
            sb.AppendLine($"{pad}            {{");
            if (isSelector)
                sb.AppendLine($"{pad}                {ctrlVar}.SetId(_currentData.{prop.Name});");
            else
                EmitWrite(sb, pad + "                ", ctrlVar, pType, $"_currentData.{prop.Name}");
            sb.AppendLine($"{pad}            }}");
            sb.AppendLine($"{pad}        }}");
        }

        foreach (var nested in nestedProps)
        {
            Type nestedType = Nullable.GetUnderlyingType(nested.PropertyType) ?? nested.PropertyType;
            bool nestedIsValueType = nestedType.IsValueType && !nestedType.IsEnum;
            string cleanNested = SanitizeName(nested.Name);

            var subProps = nestedType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType) && !IsIgnoredProperty(p) &&
                            IsSupportedScalarOrEnum(Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType))
                .ToArray();

            if (subProps.Length == 0) continue;

            sb.AppendLine($"{pad}        {{");
            if (!nestedIsValueType)
                sb.AppendLine($"{pad}            var nestedObj = _currentData.{nested.Name};");

            foreach (var sp in subProps)
            {
                Type spType = Nullable.GetUnderlyingType(sp.PropertyType) ?? sp.PropertyType;
                string cleanSub = SanitizeName(sp.Name);
                Type selectorType = GetSelectorTargetType(sp);
                bool isSelector = IsSupportedSelectorBinding(spType, selectorType);
                bool spMultiline = IsMultilineProperty(sp);

                string ctrlType = isSelector ? "ControlSelectorGeneric" : GetControlType(spType, spMultiline);
                string nodeName = isSelector ? $"Selector_{cleanNested}_{cleanSub}" : GetControlNodeName(spType, $"{cleanNested}_{cleanSub}", spMultiline);
                string ctrlVar = $"ctrl_{cleanNested}_{cleanSub}";
                string valExpr = nestedIsValueType
                    ? $"_currentData.{nested.Name}.{sp.Name}"
                    : $"nestedObj.{sp.Name}";

                sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(this, \"{nodeName}\");");
                sb.AppendLine($"{pad}            if ({ctrlVar} != null)");
                sb.AppendLine($"{pad}            {{");
                if (!nestedIsValueType)
                {
                    sb.AppendLine($"{pad}                if (nestedObj != null)");
                    sb.AppendLine($"{pad}                {{");
                    if (isSelector)
                        sb.AppendLine($"{pad}                    {ctrlVar}.SetId({valExpr});");
                    else
                        EmitWrite(sb, pad + "                    ", ctrlVar, spType, valExpr);
                    sb.AppendLine($"{pad}                }}");
                    sb.AppendLine($"{pad}                else");
                    sb.AppendLine($"{pad}                {{");
                    if (isSelector)
                        sb.AppendLine($"{pad}                    {ctrlVar}.SetId(-1);");
                    else
                        EmitWriteDefault(sb, pad + "                    ", ctrlVar, spType);
                    sb.AppendLine($"{pad}                }}");
                }
                else
                {
                    if (isSelector)
                        sb.AppendLine($"{pad}                {ctrlVar}.SetId({valExpr});");
                    else
                        EmitWrite(sb, pad + "                ", ctrlVar, spType, valExpr);
                }
                sb.AppendLine($"{pad}            }}");
            }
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

        sb.AppendLine($"{pad}        UpdateDeleteButtonVisibility();");
        sb.AppendLine($"{pad}        RefreshTabVisibility();");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- SaveData ---
        AppendAutoMethodComment(sb, pad, $"Recolecta los valores de la interfaz en {modelCSharpType} y persiste en DataBaseManager.");
        sb.AppendLine($"{pad}    public {modelCSharpType} SaveData() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        if (!isValueTypeModel)
            sb.AppendLine($"{pad}        _currentData ??= {defaultModelExpr};");

        foreach (var prop in scalarProps)
        {
            Type pType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            string cleanProp = SanitizeName(prop.Name);
            Type selectorType = GetSelectorTargetType(prop);
            bool isSelector = IsSupportedSelectorBinding(pType, selectorType);
            bool isMultiline = IsMultilineProperty(prop);

            string ctrlType = isSelector ? "ControlSelectorGeneric" : GetControlType(pType, isMultiline);
            string nodeName = isSelector ? $"Selector_{cleanProp}" : GetControlNodeName(pType, cleanProp, isMultiline);
            string ctrlVar = $"ctrl_{cleanProp}";
            string readExpr = isSelector
                ? (pType == typeof(int) ? $"(int){ctrlVar}.GetId()" : $"{ctrlVar}.GetId()")
                : GetReadExpr(ctrlVar, pType);

            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(this, \"{nodeName}\");");
            sb.AppendLine($"{pad}            if ({ctrlVar} != null)");
            sb.AppendLine($"{pad}                _currentData.{prop.Name} = {readExpr};");
            sb.AppendLine($"{pad}        }}");
        }

        foreach (var nested in nestedProps)
        {
            Type nestedType = Nullable.GetUnderlyingType(nested.PropertyType) ?? nested.PropertyType;
            string nestedCSharpType = GetCSharpType(nestedType);
            bool nestedIsValueType = nestedType.IsValueType && !nestedType.IsEnum;
            string cleanNested = SanitizeName(nested.Name);

            var subProps = nestedType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType) && !IsIgnoredProperty(p) &&
                            IsSupportedScalarOrEnum(Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType))
                .ToArray();

            if (subProps.Length == 0) continue;

            sb.AppendLine($"{pad}        {{");
            if (nestedIsValueType)
            {
                sb.AppendLine($"{pad}            var nestedVal = _currentData.{nested.Name};");
                foreach (var sp in subProps)
                {
                    Type spType = Nullable.GetUnderlyingType(sp.PropertyType) ?? sp.PropertyType;
                    string cleanSub = SanitizeName(sp.Name);
                    Type selectorType = GetSelectorTargetType(sp);
                    bool isSelector = IsSupportedSelectorBinding(spType, selectorType);
                    bool spMultiline = IsMultilineProperty(sp);

                    string ctrlType = isSelector ? "ControlSelectorGeneric" : GetControlType(spType, spMultiline);
                    string nodeName = isSelector ? $"Selector_{cleanNested}_{cleanSub}" : GetControlNodeName(spType, $"{cleanNested}_{cleanSub}", spMultiline);
                    string ctrlVar = $"ctrl_{cleanNested}_{cleanSub}";
                    string readExpr = isSelector
                        ? (spType == typeof(int) ? $"(int){ctrlVar}.GetId()" : $"{ctrlVar}.GetId()")
                        : GetReadExpr(ctrlVar, spType);

                    sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(this, \"{nodeName}\");");
                    sb.AppendLine($"{pad}            if ({ctrlVar} != null)");
                    sb.AppendLine($"{pad}                nestedVal.{sp.Name} = {readExpr};");
                }
                sb.AppendLine($"{pad}            _currentData.{nested.Name} = nestedVal;");
            }
            else
            {
                sb.AppendLine($"{pad}            var nestedObj = _currentData.{nested.Name} ?? new {nestedCSharpType}();");
                foreach (var sp in subProps)
                {
                    Type spType = Nullable.GetUnderlyingType(sp.PropertyType) ?? sp.PropertyType;
                    string cleanSub = SanitizeName(sp.Name);
                    Type selectorType = GetSelectorTargetType(sp);
                    bool isSelector = IsSupportedSelectorBinding(spType, selectorType);
                    bool spMultiline = IsMultilineProperty(sp);

                    string ctrlType = isSelector ? "ControlSelectorGeneric" : GetControlType(spType, spMultiline);
                    string nodeName = isSelector ? $"Selector_{cleanNested}_{cleanSub}" : GetControlNodeName(spType, $"{cleanNested}_{cleanSub}", spMultiline);
                    string ctrlVar = $"ctrl_{cleanNested}_{cleanSub}";
                    string readExpr = isSelector
                        ? (spType == typeof(int) ? $"(int){ctrlVar}.GetId()" : $"{ctrlVar}.GetId()")
                        : GetReadExpr(ctrlVar, spType);

                    sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(this, \"{nodeName}\");");
                    sb.AppendLine($"{pad}            if ({ctrlVar} != null)");
                    sb.AppendLine($"{pad}                nestedObj.{sp.Name} = {readExpr};");
                }
                sb.AppendLine($"{pad}            _currentData.{nested.Name} = nestedObj;");
            }
            sb.AppendLine($"{pad}        }}");
        }

        foreach (var prop in listProps)
        {
            string cleanProp = SanitizeName(prop.Name);
            Type rawPropType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            string collectExpr = rawPropType.IsArray
                ? $"Collect_{cleanProp}().ToArray()"
                : $"Collect_{cleanProp}()";
            sb.AppendLine($"{pad}        _currentData.{prop.Name} = {collectExpr};");
        }

        sb.AppendLine($"{pad}        DataBaseManager.Instance.InsertUpdate(_currentData);");
        sb.AppendLine($"{pad}        UpdateDeleteButtonVisibility();");
        sb.AppendLine($"{pad}        return _currentData;");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- InitializeListAddButtons & Action Buttons ---
        AppendAutoMethodComment(sb, pad, "Conecta los botones de agregar elementos en listas y los botones de guardar/eliminar.");
        sb.AppendLine($"{pad}    public void InitializeListAddButtons() // Generado de forma automatica");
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
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            btnDeleteForm.Pressed += OnDeleteFormPressed;");
        sb.AppendLine($"{pad}            UpdateDeleteButtonVisibility();");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Maneja el evento de guardado del formulario y emite DataSaved.");
        sb.AppendLine($"{pad}    private void OnSaveFormPressed() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        var saved = SaveData();");
        sb.AppendLine($"{pad}        DataSaved?.Invoke(saved);");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Muestra u oculta BtnDeleteForm según si el registro actual ya existe en base de datos.");
        sb.AppendLine($"{pad}    public void UpdateDeleteButtonVisibility() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        var btnDeleteForm = FindNodeByName<Button>(this, \"BtnDeleteForm\");");
        sb.AppendLine($"{pad}        if (btnDeleteForm == null) return;");
        if (!hasIdProp)
        {
            sb.AppendLine($"{pad}        btnDeleteForm.Visible = false;");
        }
        else if (isValueTypeModel)
        {
            sb.AppendLine($"{pad}        btnDeleteForm.Visible = _currentData.{idMemberName} != {zeroIdExpr};");
        }
        else
        {
            sb.AppendLine($"{pad}        btnDeleteForm.Visible = _currentData != null && _currentData.{idMemberName} != {zeroIdExpr};");
        }
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Abre una ventana de confirmación antes de eliminar el registro actual.");
        sb.AppendLine($"{pad}    private void OnDeleteFormPressed() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        if (!hasIdProp)
        {
            sb.AppendLine($"{pad}        return;");
        }
        else
        {
            if (isValueTypeModel)
                sb.AppendLine($"{pad}        if (_currentData.{idMemberName} == {zeroIdExpr}) return;");
            else
                sb.AppendLine($"{pad}        if (_currentData == null || _currentData.{idMemberName} == {zeroIdExpr}) return;");

            sb.AppendLine($"{pad}        var confirmDialog = new ConfirmationDialog");
            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            Title = \"Confirmar eliminación\",");
            sb.AppendLine($"{pad}            DialogText = $\"¿Seguro que deseas eliminar este registro (ID: {{_currentData.{idMemberName}}})? Esta acción no se puede deshacer.\",");
            sb.AppendLine($"{pad}            OkButtonText = \"Eliminar\",");
            sb.AppendLine($"{pad}            CancelButtonText = \"Cancelar\"");
            sb.AppendLine($"{pad}        }};");
            sb.AppendLine($"{pad}        confirmDialog.Confirmed += () =>");
            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            ExecuteDeleteFormConfirmed();");
            sb.AppendLine($"{pad}            confirmDialog.QueueFree();");
            sb.AppendLine($"{pad}        }};");
            sb.AppendLine($"{pad}        confirmDialog.Canceled += () => confirmDialog.QueueFree();");
            sb.AppendLine($"{pad}        Node host = GetTree()?.Root ?? (Node)this;");
            sb.AppendLine($"{pad}        host.AddChild(confirmDialog);");
            sb.AppendLine($"{pad}        confirmDialog.PopupCentered();");
        }
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Elimina el registro de la base de datos, emite DataDeleted y cierra la ventana en curso.");
        sb.AppendLine($"{pad}    private void ExecuteDeleteFormConfirmed() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        if (!hasIdProp)
        {
            sb.AppendLine($"{pad}        return;");
        }
        else if (isValueTypeModel)
        {
            sb.AppendLine($"{pad}        {idCSharpType} targetId = _currentData.{idMemberName};");
            sb.AppendLine($"{pad}        if (targetId != {zeroIdExpr})");
            sb.AppendLine($"{pad}            DataBaseManager.Instance.RemoveDirectById<{modelCSharpType}>(targetId);");
            sb.AppendLine($"{pad}        var deleted = _currentData;");
            sb.AppendLine($"{pad}        SetData({defaultModelExpr});");
            sb.AppendLine($"{pad}        DataDeleted?.Invoke(deleted);");
            sb.AppendLine($"{pad}        CloseCurrentWindow();");
        }
        else
        {
            sb.AppendLine($"{pad}        if (_currentData != null)");
            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            {idCSharpType} targetId = _currentData.{idMemberName};");
            sb.AppendLine($"{pad}            if (targetId != {zeroIdExpr})");
            sb.AppendLine($"{pad}                DataBaseManager.Instance.RemoveDirectById<{modelCSharpType}>(targetId);");
            sb.AppendLine($"{pad}            var deleted = _currentData;");
            sb.AppendLine($"{pad}            SetData({defaultModelExpr});");
            sb.AppendLine($"{pad}            DataDeleted?.Invoke(deleted);");
            sb.AppendLine($"{pad}            CloseCurrentWindow();");
            sb.AppendLine($"{pad}        }}");
        }
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Cierra la ventana o panel contenedor en curso tras eliminar el registro.");
        sb.AppendLine($"{pad}    private void CloseCurrentWindow() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        Node current = this;");
        sb.AppendLine($"{pad}        while (current != null)");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            if (current is Window win && win != GetTree()?.Root)");
        sb.AppendLine($"{pad}            {{");
        sb.AppendLine($"{pad}                win.Hide();");
        sb.AppendLine($"{pad}                return;");
        sb.AppendLine($"{pad}            }}");
        sb.AppendLine($"{pad}            if (current is Control ctrl && (ctrl.Name.ToString().Contains(\"Window\", StringComparison.OrdinalIgnoreCase) || ctrl.Name.ToString().Contains(\"Popup\", StringComparison.OrdinalIgnoreCase) || ctrl.Name.ToString().Contains(\"Dialog\", StringComparison.OrdinalIgnoreCase)))");
        sb.AppendLine($"{pad}            {{");
        sb.AppendLine($"{pad}                ctrl.Visible = false;");
        sb.AppendLine($"{pad}                return;");
        sb.AppendLine($"{pad}            }}");
        sb.AppendLine($"{pad}            current = current.GetParent();");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        // --- InitializeTabVisibility, RefreshTabVisibility & RefreshFieldVisibility ---
        AppendAutoMethodComment(sb, pad, "Suscribe los controles controladores de condiciones y refresca la visibilidad inicial.");
        sb.AppendLine($"{pad}    public void InitializeTabVisibility() // Generado de forma automatica");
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
            {
                AppendAutoMethodComment(sb, pad, $"Actualiza visibilidad cuando cambia el enum '{cp.Name}'.");
                sb.AppendLine($"{pad}    private void OnConditionChanged_{cleanCp}(long _) => RefreshTabVisibility(); // Generado de forma automatica");
            }
            else if (cpType == typeof(bool))
            {
                AppendAutoMethodComment(sb, pad, $"Actualiza visibilidad cuando cambia el booleano '{cp.Name}'.");
                sb.AppendLine($"{pad}    private void OnConditionBoolChanged_{cleanCp}(bool _) => RefreshTabVisibility(); // Generado de forma automatica");
            }
        }

        if (controllerProps.Length > 0)
            sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Evalúa las reglas ShowWhenProperty de pestañas y delega RefreshFieldVisibility().");
        sb.AppendLine($"{pad}    public void RefreshTabVisibility() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        sb.AppendLine($"{pad}        var tabs = FindFirst<TabContainer>(this);");
        sb.AppendLine($"{pad}        if (tabs != null)");
        sb.AppendLine($"{pad}        {{");
        sb.AppendLine($"{pad}            int tabCount = tabs.GetTabCount();");
        sb.AppendLine($"{pad}            for (int i = 0; i < tabCount; i++)");
        sb.AppendLine($"{pad}                tabs.SetTabHidden(i, false);");

        var groupedRules = tabRules
            .GroupBy(r => r.CleanGroupName, StringComparer.Ordinal)
            .ToList();

        foreach (var grp in groupedRules)
        {
            string cleanGroup = grp.Key;
            sb.AppendLine($"{pad}            {{");
            sb.AppendLine($"{pad}                int tabIdx = FindTabIndexByNodeName(tabs, \"{Escape(cleanGroup)}\");");
            sb.AppendLine($"{pad}                if (tabIdx >= 0)");
            sb.AppendLine($"{pad}                {{");
            sb.AppendLine($"{pad}                    bool visible = false;");

            foreach (var rule in grp)
            {
                string cleanProp = SanitizeName(rule.PropertyName);
                Type propType = Nullable.GetUnderlyingType(rule.PropertyType) ?? rule.PropertyType;
                string allowedCsv = string.Join(", ", rule.AllowedRawValues.Select(v => $"{v}L"));

                if (propType.IsEnum)
                {
                    sb.AppendLine($"{pad}                    {{");
                    sb.AppendLine($"{pad}                        var opt = FindNodeByName<OptionButton>(this, \"Opt_{cleanProp}\");");
                    sb.AppendLine($"{pad}                        if (opt != null && opt.Selected >= 0)");
                    sb.AppendLine($"{pad}                        {{");
                    sb.AppendLine($"{pad}                            long currentVal = opt.GetItemId(opt.Selected);");
                    sb.AppendLine($"{pad}                            long[] allowed = new long[] {{ {allowedCsv} }};");
                    sb.AppendLine($"{pad}                            if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;");
                    sb.AppendLine($"{pad}                        }}");
                    sb.AppendLine($"{pad}                    }}");
                }
                else if (propType == typeof(bool))
                {
                    sb.AppendLine($"{pad}                    {{");
                    sb.AppendLine($"{pad}                        var chk = FindNodeByName<CheckBox>(this, \"Chk_{cleanProp}\");");
                    sb.AppendLine($"{pad}                        if (chk != null)");
                    sb.AppendLine($"{pad}                        {{");
                    sb.AppendLine($"{pad}                            long currentVal = chk.ButtonPressed ? 1L : 0L;");
                    sb.AppendLine($"{pad}                            long[] allowed = new long[] {{ {allowedCsv} }};");
                    sb.AppendLine($"{pad}                            if (Array.IndexOf(allowed, currentVal) >= 0) visible = true;");
                    sb.AppendLine($"{pad}                        }}");
                    sb.AppendLine($"{pad}                    }}");
                }
            }

            sb.AppendLine($"{pad}                    tabs.SetTabHidden(tabIdx, !visible);");
            sb.AppendLine($"{pad}                }}");
            sb.AppendLine($"{pad}            }}");
        }

        sb.AppendLine($"{pad}            if (tabs.CurrentTab >= 0 && tabs.CurrentTab < tabCount && tabs.IsTabHidden(tabs.CurrentTab))");
        sb.AppendLine($"{pad}            {{");
        sb.AppendLine($"{pad}                for (int i = 0; i < tabCount; i++)");
        sb.AppendLine($"{pad}                {{");
        sb.AppendLine($"{pad}                    if (!tabs.IsTabHidden(i))");
        sb.AppendLine($"{pad}                    {{");
        sb.AppendLine($"{pad}                        tabs.CurrentTab = i;");
        sb.AppendLine($"{pad}                        break;");
        sb.AppendLine($"{pad}                    }}");
        sb.AppendLine($"{pad}                }}");
        sb.AppendLine($"{pad}            }}");
        sb.AppendLine($"{pad}        }}");
        sb.AppendLine();
        sb.AppendLine($"{pad}        RefreshFieldVisibility();");
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Evalúa las reglas VisibleWhenProperty para mostrar u ocultar campos o bloques individuales.");
        sb.AppendLine($"{pad}    public void RefreshFieldVisibility() // Generado de forma automatica");
        sb.AppendLine($"{pad}    {{");
        foreach (var fr in fieldRules)
        {
            string cleanTarget = SanitizeName(fr.TargetPropertyName);
            string cleanCtrl = SanitizeName(fr.ControllerPropertyName);
            Type ctrlType = Nullable.GetUnderlyingType(fr.ControllerPropertyType) ?? fr.ControllerPropertyType;
            Type targetType = Nullable.GetUnderlyingType(fr.TargetPropertyType) ?? fr.TargetPropertyType;
            string allowedCsv = string.Join(", ", fr.AllowedRawValues.Select(v => $"{v}L"));

            sb.AppendLine($"{pad}        {{");
            sb.AppendLine($"{pad}            bool visible = false;");

            if (ctrlType.IsEnum)
            {
                sb.AppendLine($"{pad}            var optCtrl = FindNodeByName<OptionButton>(this, \"Opt_{cleanCtrl}\");");
                sb.AppendLine($"{pad}            if (optCtrl != null && optCtrl.Selected >= 0)");
                sb.AppendLine($"{pad}            {{");
                sb.AppendLine($"{pad}                long currentVal = optCtrl.GetItemId(optCtrl.Selected);");
                sb.AppendLine($"{pad}                long[] allowed = new long[] {{ {allowedCsv} }};");
                sb.AppendLine($"{pad}                visible = Array.IndexOf(allowed, currentVal) >= 0;");
                sb.AppendLine($"{pad}            }}");
            }
            else if (ctrlType == typeof(bool))
            {
                sb.AppendLine($"{pad}            var chkCtrl = FindNodeByName<CheckBox>(this, \"Chk_{cleanCtrl}\");");
                sb.AppendLine($"{pad}            if (chkCtrl != null)");
                sb.AppendLine($"{pad}            {{");
                sb.AppendLine($"{pad}                long currentVal = chkCtrl.ButtonPressed ? 1L : 0L;");
                sb.AppendLine($"{pad}                long[] allowed = new long[] {{ {allowedCsv} }};");
                sb.AppendLine($"{pad}                visible = Array.IndexOf(allowed, currentVal) >= 0;");
                sb.AppendLine($"{pad}            }}");
            }

            if (fr.IsListOrNested)
            {
                string panelPrefix = IsListType(fr.TargetPropertyType)
                    ? $"ListPanel_{cleanTarget}_"
                    : $"NestedPanel_{cleanTarget}_";
                sb.AppendLine($"{pad}            var panel = FindNodeByPrefix<Control>(this, \"{panelPrefix}\");");
                sb.AppendLine($"{pad}            if (panel != null) panel.Visible = visible;");
            }
            else
            {
                string targetCtrlType = GetControlType(targetType, fr.IsMultiline);
                string targetCtrlName = GetControlNodeName(targetType, cleanTarget, fr.IsMultiline);
                sb.AppendLine($"{pad}            var lblTarget = FindNodeByName<Label>(this, \"Lbl_{cleanTarget}\");");
                sb.AppendLine($"{pad}            var ctrlTarget = FindNodeByName<{targetCtrlType}>(this, \"{targetCtrlName}\");");
                sb.AppendLine($"{pad}            if (lblTarget != null) lblTarget.Visible = visible;");
                sb.AppendLine($"{pad}            if (ctrlTarget != null) ctrlTarget.Visible = visible;");
            }

            sb.AppendLine($"{pad}        }}");
        }
        sb.AppendLine($"{pad}    }}");
        sb.AppendLine();

        AppendAutoMethodComment(sb, pad, "Busca el índice de pestaña en TabContainer según el nombre del nodo hijo.");
        sb.AppendLine($"{pad}    private static int FindTabIndexByNodeName(TabContainer tabs, string nodeName) // Generado de forma automatica");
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
            bool listItemMultiline = IsMultilineProperty(prop);

            AppendAutoMethodComment(sb, pad, $"Limpia todas las filas generadas para la lista '{prop.Name}'.");
            sb.AppendLine($"{pad}    public void ClearRows_{cleanProp}() // Generado de forma automatica");
            sb.AppendLine($"{pad}    {{");
            sb.AppendLine($"{pad}        _listRows_{cleanProp}.Clear();");
            sb.AppendLine($"{pad}        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, \"Rows_{cleanProp}_\");");
            sb.AppendLine($"{pad}        if (rowsContainer == null) return;");
            sb.AppendLine($"{pad}        foreach (Node child in rowsContainer.GetChildren())");
            sb.AppendLine($"{pad}            child.QueueFree();");
            sb.AppendLine($"{pad}    }}");
            sb.AppendLine();

            AppendAutoMethodComment(sb, pad, $"Agrega una fila vacía por defecto a la lista '{prop.Name}'.");
            sb.AppendLine($"{pad}    private void OnAdd_{cleanProp}() => AddRow_{cleanProp}(default({itemCSharpType})); // Generado de forma automatica");
            sb.AppendLine();

            AppendAutoMethodComment(sb, pad, $"Crea y agrega una fila editable para '{prop.Name}' con un valor inicial opcional.");
            sb.AppendLine($"{pad}    public void AddRow_{cleanProp}({itemCSharpType} existingItem = default) // Generado de forma automatica");
            sb.AppendLine($"{pad}    {{");
            sb.AppendLine($"{pad}        var rowsContainer = FindNodeByPrefix<VBoxContainer>(this, \"Rows_{cleanProp}_\");");
            sb.AppendLine($"{pad}        if (rowsContainer == null) return;");
            sb.AppendLine($"{pad}        var row = new HBoxContainer {{ SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 30) }};");
            sb.AppendLine($"{pad}        row.AddThemeConstantOverride(\"separation\", 6);");
            bool isNullableOrRef = !itemType.IsValueType || Nullable.GetUnderlyingType(itemType) != null;
            if (IsSimpleOrEnum(itemType))
            {
                Type listItemSelectorType = GetSelectorTargetType(prop);
                EmitControl(sb, pad + "        ", "ctrl", itemType, itemType.Name, listItemSelectorType, listItemMultiline);
                if (isNullableOrRef)
                {
                    sb.AppendLine($"{pad}        if (existingItem != null)");
                    sb.AppendLine($"{pad}        {{");
                    EmitWrite(sb, pad + "            ", "ctrl", itemType, "existingItem", listItemSelectorType);
                    sb.AppendLine($"{pad}        }}");
                }
                else
                {
                    EmitWrite(sb, pad + "        ", "ctrl", itemType, "existingItem", listItemSelectorType);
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
                    Type subSelectorType = GetSelectorTargetType(sp);
                    bool spMultiline = IsMultilineProperty(sp);

                    sb.AppendLine($"{pad}        row.AddChild(new Label {{ Name = \"RowLbl_{cleanSub}\", Text = \"{Escape(sp.Name)}\", CustomMinimumSize = new Vector2(85, 0), VerticalAlignment = {(spMultiline ? "VerticalAlignment.Top" : "VerticalAlignment.Center")} }});");
                    EmitControl(sb, pad + "        ", ctrlVar, spType, sp.Name, subSelectorType, spMultiline);
                    if (isNullableOrRef)
                    {
                        sb.AppendLine($"{pad}        if (existingItem != null)");
                        sb.AppendLine($"{pad}        {{");
                        EmitWrite(sb, pad + "            ", ctrlVar, spType, $"existingItem.{sp.Name}", subSelectorType);
                        sb.AppendLine($"{pad}        }}");
                    }
                    else
                    {
                        EmitWrite(sb, pad + "        ", ctrlVar, spType, $"existingItem.{sp.Name}", subSelectorType);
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

            AppendAutoMethodComment(sb, pad, $"Recolecta los elementos actuales de la lista '{prop.Name}' desde la UI.");
            sb.AppendLine($"{pad}    public List<{itemCSharpType}> Collect_{cleanProp}() // Generado de forma automatica");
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
                Type listItemSelectorType = GetSelectorTargetType(prop);
                bool isRowSelector = IsSupportedSelectorBinding(itemType, listItemSelectorType);
                string ctrlType = isRowSelector ? "ControlSelectorGeneric" : GetControlType(itemType, listItemMultiline);
                string readExpr = isRowSelector
                    ? (itemType == typeof(int) ? "(int)ctrl.GetId()" : "ctrl.GetId()")
                    : GetReadExpr("ctrl", itemType);

                sb.AppendLine($"{pad}            var ctrl = FindFirst<{ctrlType}>(row);");
                sb.AppendLine($"{pad}            if (ctrl != null) items.Add({readExpr});");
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
                    Type subSelectorType = GetSelectorTargetType(sp);
                    bool isSubSelector = IsSupportedSelectorBinding(spType, subSelectorType);
                    bool spMultiline = IsMultilineProperty(sp);

                    string ctrlType = isSubSelector ? "ControlSelectorGeneric" : GetControlType(spType, spMultiline);
                    string nodeName = isSubSelector ? $"Selector_{cleanSub}" : GetControlNodeName(spType, cleanSub, spMultiline);
                    string ctrlVar = $"ctrl_{cleanSub}";
                    string readExpr = isSubSelector
                        ? (spType == typeof(int) ? $"(int){ctrlVar}.GetId()" : $"{ctrlVar}.GetId()")
                        : GetReadExpr(ctrlVar, spType);

                    sb.AppendLine($"{pad}            var {ctrlVar} = FindNodeByName<{ctrlType}>(row, \"{nodeName}\");");
                    sb.AppendLine($"{pad}            if ({ctrlVar} != null) obj.{sp.Name} = {readExpr};");
                }
                sb.AppendLine($"{pad}            items.Add(obj);");
            }

            sb.AppendLine($"{pad}        }}");
            sb.AppendLine($"{pad}        return items;");
            sb.AppendLine($"{pad}    }}");
            sb.AppendLine();
        }

        AppendAutoMethodComment(sb, pad, "Busca recursivamente un nodo hijo por su nombre exacto y tipo.");
        sb.AppendLine($"{pad}    private static T FindNodeByName<T>(Node root, string name) where T : Node // Generado de forma automatica");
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

        AppendAutoMethodComment(sb, pad, "Busca recursivamente un nodo hijo cuyo nombre comience con el prefijo indicado.");
        sb.AppendLine($"{pad}    private static T FindNodeByPrefix<T>(Node root, string prefix) where T : Node // Generado de forma automatica");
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

        AppendAutoMethodComment(sb, pad, "Busca recursivamente el primer nodo descendiente del tipo especificado.");
        sb.AppendLine($"{pad}    private static T FindFirst<T>(Node root) where T : Node // Generado de forma automatica");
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

    private static bool IsMultilineProperty(PropertyInfo prop)
    {
        if (prop == null)
            return false;

        foreach (var attr in prop.GetCustomAttributes(inherit: false))
        {
            string attrName = attr.GetType().Name;
            if (attrName == "UiMultilineAttribute")
                return true;

            if (attrName == "UiGroupAttribute")
            {
                var multiProp = attr.GetType().GetProperty("Multiline");
                if (multiProp?.GetValue(attr) is true)
                    return true;
            }
        }

        return false;
    }

    private static bool IsSupportedSelectorBinding(Type fieldType, Type selectorType)
    {
        if (selectorType == null || (fieldType != typeof(long) && fieldType != typeof(int)))
            return false;

        return InheritsFromIdDataOrLong(selectorType);
    }

    private static bool InheritsFromIdDataOrLong(Type type)
    {
        if (type == null)
            return false;

        if (string.Equals(type.Name, "IdDataLong", StringComparison.Ordinal) ||
            string.Equals(type.Name, "IdData", StringComparison.Ordinal))
            return true;

        Type current = type.BaseType;
        while (current != null)
        {
            if (string.Equals(current.Name, "IdDataLong", StringComparison.Ordinal) ||
                string.Equals(current.Name, "IdData", StringComparison.Ordinal))
                return true;

            current = current.BaseType;
        }

        return false;
    }

    private static List<SelectorBindingInfo> ExtractSelectorBindings(PropertyInfo[] scalarProps, PropertyInfo[] nestedProps)
    {
        var list = new List<SelectorBindingInfo>();

        foreach (var prop in scalarProps)
        {
            Type pType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            Type targetSelectorType = GetSelectorTargetType(prop);
            if (IsSupportedSelectorBinding(pType, targetSelectorType))
            {
                list.Add(new SelectorBindingInfo(
                    FieldName: prop.Name,
                    CleanFieldName: SanitizeName(prop.Name),
                    TargetSelectorType: targetSelectorType));
            }
        }

        foreach (var nested in nestedProps)
        {
            Type nestedType = Nullable.GetUnderlyingType(nested.PropertyType) ?? nested.PropertyType;
            string cleanNested = SanitizeName(nested.Name);

            var subProps = nestedType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && !IsListType(p.PropertyType) && !IsIgnoredProperty(p) &&
                            IsSupportedScalarOrEnum(Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType))
                .ToArray();

            foreach (var sp in subProps)
            {
                Type spType = Nullable.GetUnderlyingType(sp.PropertyType) ?? sp.PropertyType;
                Type targetSelectorType = GetSelectorTargetType(sp);
                if (IsSupportedSelectorBinding(spType, targetSelectorType))
                {
                    string cleanSub = SanitizeName(sp.Name);
                    list.Add(new SelectorBindingInfo(
                        FieldName: $"{nested.Name}.{sp.Name}",
                        CleanFieldName: $"{cleanNested}_{cleanSub}",
                        TargetSelectorType: targetSelectorType));
                }
            }
        }

        return list;
    }

    private static Type GetSelectorTargetType(PropertyInfo prop)
    {
        if (prop == null)
            return null;

        foreach (var attr in prop.GetCustomAttributes(inherit: false))
        {
            string attrName = attr.GetType().Name;
            if (attrName == "UiSelectorAttribute")
            {
                var targetProp = attr.GetType().GetProperty("TargetType");
                if (targetProp?.GetValue(attr) is Type t)
                    return t;
            }
            else if (attrName == "UiGroupAttribute")
            {
                var selectorProp = attr.GetType().GetProperty("SelectorType");
                if (selectorProp?.GetValue(attr) is Type t)
                    return t;
            }
        }

        return null;
    }

    private static bool IsNestedModelOrStruct(Type t)
    {
        var u = Nullable.GetUnderlyingType(t) ?? t;
        if (u == typeof(object) || u == typeof(string) || u == typeof(decimal)) return false;
        if (u.IsPrimitive || u.IsEnum) return false;
        if (typeof(IEnumerable).IsAssignableFrom(u)) return false;
        return u.IsClass || u.IsValueType;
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

    private static List<TabGroupRule> ExtractTabRules(PropertyInfo[] props)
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
                    var targetProp = props.FirstOrDefault(p =>
                        string.Equals(p.Name, showWhenProp, StringComparison.Ordinal));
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

    private static List<FieldRule> ExtractFieldRules(PropertyInfo[] props)
    {
        var rules = new List<FieldRule>();

        foreach (var prop in props)
        {
            var attr = prop.GetCustomAttributes(inherit: false)
                .FirstOrDefault(a => a.GetType().Name == "UiGroupAttribute");

            if (attr == null) continue;

            var attrType = attr.GetType();
            string visibleWhenProp = attrType.GetProperty("VisibleWhenProperty")?.GetValue(attr) as string;
            var visibleWhenVals = attrType.GetProperty("VisibleWhenValues")?.GetValue(attr) as IEnumerable;

            if (string.IsNullOrWhiteSpace(visibleWhenProp) || visibleWhenVals == null)
                continue;

            var ctrlProp = props.FirstOrDefault(p =>
                string.Equals(p.Name, visibleWhenProp, StringComparison.Ordinal));
            if (ctrlProp == null) continue;

            var allowed = new List<long>();
            foreach (var raw in visibleWhenVals)
            {
                if (TryConvertConditionVal(raw, out long num))
                    allowed.Add(num);
            }

            if (allowed.Count > 0)
            {
                bool isListOrNested = IsListType(prop.PropertyType) || IsNestedModelOrStruct(prop.PropertyType);
                rules.Add(new FieldRule(
                    TargetPropertyName: prop.Name,
                    TargetPropertyType: prop.PropertyType,
                    IsMultiline: IsMultilineProperty(prop),
                    IsListOrNested: isListOrNested,
                    ControllerPropertyName: ctrlProp.Name,
                    ControllerPropertyType: ctrlProp.PropertyType,
                    AllowedRawValues: allowed));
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
                if (IsGeneratedFile(file))
                    continue;

                string text = File.ReadAllText(file);
                if (text.Contains($"class {modelType.Name}") || text.Contains($"struct {modelType.Name}"))
                    return Path.GetDirectoryName(file)!;
            }
        }

        return projectRoot;
    }

    private static void EmitControl(
        StringBuilder sb,
        string pad,
        string varName,
        Type fieldType,
        string fieldName,
        Type selectorTargetType = null,
        bool multiline = false)
    {
        string clean = SanitizeName(fieldName);
        if (IsSupportedSelectorBinding(fieldType, selectorTargetType))
        {
            string targetCSharp = GetCSharpType(selectorTargetType);
            const string scenePath = "res://addons/WindowGenerator/ControlSelectorGeneric.tscn";
            sb.AppendLine($"{pad}ControlSelectorGeneric {varName} = null;");
            sb.AppendLine($"{pad}if (ResourceLoader.Exists(\"{scenePath}\"))");
            sb.AppendLine($"{pad}    {varName} = GD.Load<PackedScene>(\"{scenePath}\")?.Instantiate<ControlSelectorGeneric>();");
            sb.AppendLine($"{pad}{varName} ??= new ControlSelectorGeneric();");
            sb.AppendLine($"{pad}{varName}.Name = \"Selector_{clean}\";");
            if (selectorTargetType.IsPublic || selectorTargetType.IsNestedPublic)
                sb.AppendLine($"{pad}{varName}.BindType<{targetCSharp}>();");
            else
                sb.AppendLine($"{pad}{varName}.BindType(typeof({targetCSharp}));");
        }
        else if (fieldType == typeof(string))
        {
            if (multiline)
                sb.AppendLine($"{pad}var {varName} = new TextEdit {{ Name = \"Text_{clean}\", CustomMinimumSize = new Vector2(120, 72), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill }};");
            else
                sb.AppendLine($"{pad}var {varName} = new LineEdit {{ Name = \"Input_{clean}\", CustomMinimumSize = new Vector2(100, 0), SizeFlagsHorizontal = Godot.Control.SizeFlags.ExpandFill }};");
        }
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

    private static void EmitWrite(StringBuilder sb, string pad, string varName, Type fieldType, string expr, Type selectorTargetType = null)
    {
        if (IsSupportedSelectorBinding(fieldType, selectorTargetType))
            sb.AppendLine($"{pad}{varName}.SetId({expr});");
        else if (fieldType == typeof(string))
            sb.AppendLine($"{pad}{varName}.Text = {expr}?.ToString() ?? string.Empty;");
        else if (fieldType == typeof(bool))
            sb.AppendLine($"{pad}{varName}.ButtonPressed = {expr};");
        else if (fieldType.IsEnum)
            sb.AppendLine($"{pad}{{ int idx = {varName}.GetItemIndex((int){expr}); if (idx >= 0) {varName}.Select(idx); }}");
        else if (IsNumeric(fieldType))
            sb.AppendLine($"{pad}{varName}.Value = Convert.ToDouble({expr}, CultureInfo.InvariantCulture);");
    }

    private static void EmitWriteDefault(StringBuilder sb, string pad, string varName, Type fieldType)
    {
        if (fieldType == typeof(string))
            sb.AppendLine($"{pad}{varName}.Text = string.Empty;");
        else if (fieldType == typeof(bool))
            sb.AppendLine($"{pad}{varName}.ButtonPressed = false;");
        else if (fieldType.IsEnum)
            sb.AppendLine($"{pad}if ({varName}.ItemCount > 0) {varName}.Select(0);");
        else if (IsNumeric(fieldType))
            sb.AppendLine($"{pad}{varName}.Value = 0;");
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

    private static string GetControlType(Type t, bool multiline = false) =>
        t == typeof(string) ? (multiline ? "TextEdit" : "LineEdit") :
        t == typeof(bool) ? "CheckBox" :
        t.IsEnum ? "OptionButton" :
        IsNumeric(t) ? "SpinBox" : "Label";

    private static string GetControlNodeName(Type t, string cleanField, bool multiline = false) =>
        t == typeof(string) ? (multiline ? $"Text_{cleanField}" : $"Input_{cleanField}") :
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