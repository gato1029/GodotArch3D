using System;
using System.Collections.Generic;
using Godot;
using GodotEcsArch.sources.WindowsDataBase.Materials;

namespace GodotEcsArch.sources.WindowsDataBase.Generic.Facade;


internal class FacadeWindowDataSearch<T> where T : class
{
    public delegate void EventNotifySelected(T objectSelected);
    public event EventNotifySelected OnNotifySelected;

    private readonly PackedScene packedSceneNew;
    private readonly PackedScene packedSceneWindowData =
        GD.Load<PackedScene>("res://sources/WindowsDataBase/Generic/WindowDataSearch.tscn");

    public WindowDataSearch windowDataSearch;

    private WindowType windowType = WindowType.CREATOR;
    private bool gridView = false;
    private GroupingData filterGrouping = null;

    public void EnableFilterGrouping(bool enable)
    {
        windowDataSearch.HBoxContainerAgrupador.Visible = enable;
    }

    public FacadeWindowDataSearch(
        string pathWindowNew,
        Node node,
        WindowType pWindowType = WindowType.CREATOR,
        bool ForcedTop = false,
        bool GridView = false)
    {
        windowType = pWindowType;

        if (!string.IsNullOrWhiteSpace(pathWindowNew))
            packedSceneNew = GD.Load<PackedScene>(pathWindowNew);

        windowDataSearch = packedSceneWindowData.Instantiate<WindowDataSearch>();
        windowDataSearch.AlwaysOnTop = ForcedTop;
        node.AddChild(windowDataSearch);
        windowDataSearch.PopupCentered();
        windowDataSearch.LineEditSearch.TextChanged += LineEditSearch_TextChanged;
        windowDataSearch.ItemListView.GuiInput += ItemListView_GuiInput;
        if (!string.IsNullOrWhiteSpace(pathWindowNew))
        {
            windowDataSearch.ButtonNew.Pressed += ButtonNew_Pressed;
        }
       
        
        windowDataSearch.ControlGroupingSearch.OnNotifyChangued += ControlGroupingSearch_OnNotifyChangued;

        gridView = GridView;
        if (GridView)
        {
            float itemWidth = 30.0f;
            float spacing = 0.0f;
            float totalItemWidth = itemWidth + spacing;
            float availableWidth = 880f;
            int maxColumns = Mathf.Max(1, (int)(availableWidth / totalItemWidth));

            windowDataSearch.ItemListView.MaxColumns = maxColumns;
            windowDataSearch.ItemListView.IconMode = ItemList.IconModeEnum.Top;
        }

        LoadAll();
    }

    public FacadeWindowDataSearch(Node node, WindowType pWindowType = WindowType.SELECTED, bool ForcedTop = false)
    {
        windowType = pWindowType;
        windowDataSearch = packedSceneWindowData.Instantiate<WindowDataSearch>();
        windowDataSearch.AlwaysOnTop = ForcedTop;
        node.AddChild(windowDataSearch);
        windowDataSearch.PopupCentered();
        windowDataSearch.LineEditSearch.TextChanged += LineEditSearch_TextChanged;
        windowDataSearch.ItemListView.GuiInput += ItemListView_GuiInput;
        windowDataSearch.ButtonNew.Pressed += ButtonNew_Pressed;
        LoadAll();
    }

    private void ControlGroupingSearch_OnNotifyChangued(ControlGrouping objectControl)
    {
        filterGrouping = objectControl.GetData();
        LineEditSearch_TextChanged("");
    }

    public void ForcedTop()
    {
        windowDataSearch.AlwaysOnTop = true;
    }

    private void LoadAll()
    {
        windowDataSearch.ItemListView.Clear();
        List<T> result = DataBaseManager.Instance.FindAll<T>();
        foreach (T item in result)
        {
            ResolveData(item);
        }
    }

    private void ResolveData(T item)
    {
        switch (item)
        {
            case IdData data:
                {
                    if (gridView)
                    {
                        int id = windowDataSearch.ItemListView.AddIconItem(data.textureVisual);
                        windowDataSearch.ItemListView.SetItemMetadata(id, data.id);
                        windowDataSearch.ItemListView.SetItemTooltip(id, data.name);
                    }
                    else
                    {
                        int id = windowDataSearch.ItemListView.AddItem(
                            $"{data.id}:{data.name}",
                            data.textureVisual
                        );
                        windowDataSearch.ItemListView.SetItemMetadata(id, data.id);
                        windowDataSearch.ItemListView.SetItemTooltip(id, data.name);
                    }
                    break;
                }

            case IdDataLong datalong:
                {
                    if (gridView)
                    {
                        int id = windowDataSearch.ItemListView.AddIconItem(datalong.textureVisual);
                        windowDataSearch.ItemListView.SetItemMetadata(id, datalong.id);
                        windowDataSearch.ItemListView.SetItemTooltip(id, datalong.name);
                    }
                    else
                    {
                        int id = windowDataSearch.ItemListView.AddItem(
                            $"{datalong.name}:{datalong.id}",
                            datalong.textureVisual
                        );
                        windowDataSearch.ItemListView.SetItemMetadata(id, datalong.id);
                        windowDataSearch.ItemListView.SetItemTooltip(id, datalong.name);
                    }
                    break;
                }

            default:
                GD.Print($"Tipo no manejado: {item.GetType().Name}");
                break;
        }
    }

    private T GetResolveData(int index)
    {
        if (typeof(IdData).IsAssignableFrom(typeof(T)))
        {
            int idInternal = (int)windowDataSearch.ItemListView.GetItemMetadata(index);
            return DataBaseManager.Instance.FindById<T>(idInternal);
        }

        if (typeof(IdDataLong).IsAssignableFrom(typeof(T)))
        {
            long idInternal = (long)windowDataSearch.ItemListView.GetItemMetadata(index);
            return DataBaseManager.Instance.FindById<T>(idInternal);
        }

        GD.Print($"Tipo no manejado: {typeof(T).Name}");
        return null;
    }

    private void ButtonNew_Pressed()
    {
        OpenEditorWindow(existingData: null);
    }

    private void OpenEditorWindow(T existingData)
    {
        if (packedSceneNew == null)
        {
            GD.PrintErr("FacadeWindowDataSearch: packedSceneNew es nulo.");
            return;
        }

        var control = packedSceneNew.Instantiate<Window>();
        windowDataSearch.AddChild(control);
      //  control.PopupExclusiveCentered(windowDataSearch);

        if (control is IGeneratedDataWindow<T> generatedWindow)
        {
            if (existingData != null)
                generatedWindow.SetData(existingData);

            Action<T> onDataChanged = _ => RefreshCurrentList();
            generatedWindow.DataSaved += onDataChanged;
            generatedWindow.DataDeleted += onDataChanged;

            control.TreeExiting += () =>
            {
                generatedWindow.DataSaved -= onDataChanged;
                generatedWindow.DataDeleted -= onDataChanged;
            };
            return;
        }

        if (control is IFacadeWindow<T> legacyWindow)
        {
            if (existingData != null)
                legacyWindow.SetData(existingData);

            legacyWindow.OnNotifyChanguedSimple += ControlInternal_OnNotifyChanguedSimple;
            control.TreeExiting += () =>
                legacyWindow.OnNotifyChanguedSimple -= ControlInternal_OnNotifyChanguedSimple;
            return;
        }

        GD.PrintErr($"La ventana '{control.Name}' no implementa IGeneratedDataWindow<{typeof(T).Name}> ni IFacadeWindow<{typeof(T).Name}>.");
    }

    private void RefreshCurrentList()
    {
        LineEditSearch_TextChanged(windowDataSearch.LineEditSearch.Text);
    }

    private void LineEditSearch_TextChanged(string newText)
    {
        string text = windowDataSearch.LineEditSearch.Text;
        windowDataSearch.ItemListView.Clear();
        List<T> result;

        if (filterGrouping != null)
        {
            result = DataBaseManager.Instance.FindAllByGroupName<T>(filterGrouping.id, text);
        }
        else if (!string.IsNullOrEmpty(text))
        {
            result = DataBaseManager.Instance.FindAllByName<T>(text);
        }
        else
        {
            result = DataBaseManager.Instance.FindAll<T>();
        }

        foreach (T item in result)
        {
            ResolveData(item);
        }
    }

    private void ItemListView_GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent &&
            mouseEvent.ButtonIndex == MouseButton.Left &&
            mouseEvent.DoubleClick)
        {
            int itemIndex = windowDataSearch.ItemListView.GetItemAtPosition(mouseEvent.Position, true);
            if (itemIndex < 0)
                return;

            var objectData = GetResolveData(itemIndex);
            if (objectData == null)
                return;

            switch (windowType)
            {
                case WindowType.SELECTED:
                    OnNotifySelected?.Invoke(objectData);
                    windowDataSearch.QueueFree();
                    break;

                case WindowType.CREATOR:
                    OpenEditorWindow(objectData);
                    break;
            }
        }
    }

    private void ControlInternal_OnNotifyChanguedSimple()
    {
        RefreshCurrentList();
    }
}