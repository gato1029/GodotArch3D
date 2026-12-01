// AUTO-GENERATED FILE. DO NOT EDIT.
using Godot;
using System;

public partial class WindowCustomCharacter : Window
{
    public delegate void EventNotifyChangued(WindowCustomCharacter objectControl);
    public event EventNotifyChangued OnNotifyChangued;


    public void InitializeUI()
    {
        CloseRequested += CloseRequestedWindow;
    }

    private void CloseRequestedWindow()
    {
        QueueFree();
    }

}