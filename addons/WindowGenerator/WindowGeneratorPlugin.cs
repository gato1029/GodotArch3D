#if TOOLS
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Godot;
using GodotEcsArch.sources.WindowsDataBase.Building.DataBase;

[Tool]
public partial class WindowGeneratorPlugin : EditorPlugin
{
    private const string WindowsDataBaseRoot = @"D:\GitKraken\GodotArch3D\sources\WindowsDataBase";

    private HBoxContainer _toolbarBox;
    private OptionButton _classCombo;
    private Button _refreshButton;
    private LineEdit _classNameInput;
    private Button _generateButton;

    private readonly List<Type> _candidateTypes = new();
    private bool _isSyncingCombo;

    public override void _EnterTree()
    {
        _toolbarBox = new HBoxContainer();
        _toolbarBox.AddThemeConstantOverride("separation", 6);

        _classCombo = new OptionButton
        {
            CustomMinimumSize = new Vector2(210, 0),
            TooltipText = "Clases que heredan de IdDataLong en WindowsDataBase"
        };
        _classCombo.ItemSelected += OnClassComboSelected;

        _refreshButton = new Button
        {
            Text = "↻",
            TooltipText = "Actualizar lista de clases IdDataLong"
        };
        _refreshButton.Pressed += RefreshClassCombo;

        _classNameInput = new LineEdit
        {
            PlaceholderText = "Clase (ej. BuildingData)",
            Text = nameof(BuildingData),
            CustomMinimumSize = new Vector2(190, 0)
        };

        _generateButton = new Button
        {
            Text = "Generar Ventana"
        };
        _generateButton.Pressed += OnGeneratePressed;

        _toolbarBox.AddChild(_classCombo);
        _toolbarBox.AddChild(_refreshButton);
        _toolbarBox.AddChild(_classNameInput);
        _toolbarBox.AddChild(_generateButton);

        AddControlToContainer(CustomControlContainer.Toolbar, _toolbarBox);

        RefreshClassCombo();
    }

    public override void _ExitTree()
    {
        if (_classCombo != null)
            _classCombo.ItemSelected -= OnClassComboSelected;

        if (_refreshButton != null)
            _refreshButton.Pressed -= RefreshClassCombo;

        if (_generateButton != null)
            _generateButton.Pressed -= OnGeneratePressed;

        if (_toolbarBox != null)
        {
            RemoveControlFromContainer(CustomControlContainer.Toolbar, _toolbarBox);
            _toolbarBox.QueueFree();
            _toolbarBox = null;
        }
    }

    private void RefreshClassCombo()
    {
        _isSyncingCombo = true;

        string currentInputText = _classNameInput?.Text?.Trim() ?? string.Empty;
        _classCombo.Clear();
        _candidateTypes.Clear();

        List<Type> foundTypes = FindWindowsDataBaseIdDataLongTypes();
        _candidateTypes.AddRange(foundTypes);

        int matchingIndex = -1;

        for (int i = 0; i < _candidateTypes.Count; i++)
        {
            Type type = _candidateTypes[i];
            string relativeFolder = GetRelativeFolder(type.Name);

            string itemLabel = string.IsNullOrEmpty(relativeFolder)
                ? type.Name
                : $"{type.Name} ({relativeFolder})";

            _classCombo.AddItem(itemLabel, i);
            _classCombo.SetItemTooltip(i, type.FullName ?? type.Name);

            if (!string.IsNullOrEmpty(currentInputText) &&
                (string.Equals(type.Name, currentInputText, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(type.FullName, currentInputText, StringComparison.OrdinalIgnoreCase)))
            {
                matchingIndex = i;
            }
        }

        if (_candidateTypes.Count == 0)
        {
            _classCombo.AddItem("(Sin clases IdDataLong)", -1);
            _classCombo.SetItemDisabled(0, true);
            _classCombo.Select(0);
        }
        else if (matchingIndex >= 0)
        {
            _classCombo.Select(matchingIndex);
            _classNameInput.Text = _candidateTypes[matchingIndex].Name;
        }
        else
        {
            _classCombo.Select(0);
            if (string.IsNullOrEmpty(currentInputText))
            {
                _classNameInput.Text = _candidateTypes[0].Name;
            }
        }

        _isSyncingCombo = false;
    }

    private void OnClassComboSelected(long index)
    {
        if (_isSyncingCombo || index < 0)
            return;

        int itemId = _classCombo.GetItemId((int)index);
        if (itemId >= 0 && itemId < _candidateTypes.Count)
        {
            Type selectedType = _candidateTypes[itemId];
            _classNameInput.Text = selectedType.Name;
        }
    }

    private void OnGeneratePressed()
    {
        Node sceneRoot = GetTree()?.EditedSceneRoot;
        if (sceneRoot == null)
        {
            GD.PushWarning("Abre una escena editable antes de generar la ventana.");
            return;
        }

        string className = _classNameInput?.Text?.Trim();
        Type targetType = GenericClassUiGenerator.FindTypeByName(className);
        if (targetType == null)
        {
            GD.PushError($"No se encontró la clase '{className}'. Compila el proyecto C# primero si es nueva.");
            return;
        }

        Node targetParent = sceneRoot.GetNodeOrNull("FormTarget") ?? sceneRoot;

        var binding = GenericClassUiGenerator.Generate(
            modelType: targetType,
            targetParent: targetParent,
            sceneOwner: sceneRoot
        );
        Node targetRoot = sceneRoot;
        string generatedFile = WindowListCodeGenerator.GenerateForModel(
            modelType: targetType,
            rootNodeName: targetRoot.Name.ToString(),
            rootBaseClass: targetRoot.GetClass(),
            referencePath: sceneRoot.SceneFilePath
        );

        GD.Print($"Generado '{generatedFile}' para '{targetType.Name}'.");
    }

    private static List<Type> FindWindowsDataBaseIdDataLongTypes()
    {
        Type baseType = typeof(IdDataLong);
        HashSet<string> classNamesInFolder = GetClassNamesFromFolder(WindowsDataBaseRoot);

        return AppDomain.CurrentDomain
            .GetAssemblies()
            .Where(a => !a.IsDynamic)
            .SelectMany(a =>
            {
                try
                {
                    return a.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    return ex.Types.Where(t => t != null)!;
                }
            })
            .Where(t =>
                t != null &&
                t.IsClass &&
                !t.IsAbstract &&
                baseType.IsAssignableFrom(t) &&
                t != baseType &&
                (
                    (t.Namespace?.Contains("WindowsDataBase", StringComparison.OrdinalIgnoreCase) == true) ||
                    classNamesInFolder.Contains(t.Name)
                )
            )
            .OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static HashSet<string> GetClassNamesFromFolder(string rootPath)
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        if (!Directory.Exists(rootPath))
            return result;

        foreach (string csFile in Directory.EnumerateFiles(rootPath, "*.cs", SearchOption.AllDirectories))
        {
            foreach (string line in File.ReadLines(csFile))
            {
                string trimmed = line.Trim();
                if (!trimmed.Contains("class ", StringComparison.Ordinal))
                    continue;

                int classIdx = trimmed.IndexOf("class ", StringComparison.Ordinal);
                string afterClass = trimmed[(classIdx + 6)..].Trim();
                string className = afterClass
                    .Split(new[] { ' ', ':', '{', '<' }, StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault() ?? string.Empty;

                if (!string.IsNullOrEmpty(className))
                    result.Add(className);
            }
        }

        return result;
    }

    private static string GetRelativeFolder(string className)
    {
        if (!Directory.Exists(WindowsDataBaseRoot) || string.IsNullOrWhiteSpace(className))
            return string.Empty;

        string targetFileName = $"{className}.cs";

        foreach (string csFile in Directory.EnumerateFiles(WindowsDataBaseRoot, "*.cs", SearchOption.AllDirectories))
        {
            if (string.Equals(Path.GetFileName(csFile), targetFileName, StringComparison.OrdinalIgnoreCase))
            {
                string folderPath = Path.GetDirectoryName(csFile) ?? string.Empty;
                string relative = Path.GetRelativePath(WindowsDataBaseRoot, folderPath);
                return relative == "." ? string.Empty : relative.Replace('\\', '/');
            }
        }

        return string.Empty;
    }
}
#endif