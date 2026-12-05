using Godot;
using System;

public partial class WindowCustomBuilding : Window
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{	    InitializeTabVisibility(); // Generado de forma automatica
	    InitializeListAddButtons(); // Generado de forma automatica
	    InitializeSelectors(); // Generado de forma automatica

        
  
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        InitializeUI(); // Insertado por el generador de UI
	}
}
