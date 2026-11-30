

#if TOOLS
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

        // Si en la escena tienes un nodo llamado "FormTarget", genera ahí; si no, bajo sceneRoot
        Node targetParent = sceneRoot.GetNodeOrNull("FormTarget") ?? sceneRoot;

        GenericClassUiGenerator.Generate(
            modelType: targetType,
            targetParent: targetParent,
            sceneOwner: sceneRoot
        );

        GD.Print($"Ventana generada para '{targetType.Name}' en '{targetParent.Name}'.");
    }
}
#endif