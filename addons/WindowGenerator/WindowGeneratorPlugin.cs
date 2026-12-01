#if TOOLS
using System;
using Godot;
using GodotEcsArch.sources.WindowsDataBase.Building.DataBase;

[Tool]
public partial class WindowGeneratorPlugin : EditorPlugin
{
  
    private HBoxContainer _toolbarBox;
    private LineEdit _classNameInput;
    private Button _generateButton;

    public override void _EnterTree()
    {
        _toolbarBox = new HBoxContainer();
        _toolbarBox.AddThemeConstantOverride("separation", 6);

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

        _toolbarBox.AddChild(_classNameInput);
        _toolbarBox.AddChild(_generateButton);

        AddControlToContainer(CustomControlContainer.Toolbar, _toolbarBox);
    }

    public override void _ExitTree()
    {
        if (_generateButton != null)
            _generateButton.Pressed -= OnGeneratePressed;

        if (_toolbarBox != null)
        {
            RemoveControlFromContainer(CustomControlContainer.Toolbar, _toolbarBox);
            _toolbarBox.QueueFree();
            _toolbarBox = null;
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
}
#endif