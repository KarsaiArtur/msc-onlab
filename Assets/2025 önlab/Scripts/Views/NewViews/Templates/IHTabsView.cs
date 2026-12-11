using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class IHTabsView : InfoHubView
{
    [SerializeField] List<InfoHubView> tabViews;
    [SerializeField] IHTabButton tabButtonPrefab;
    [SerializeField] RectTransform tabsPanel;
    [SerializeField] RectTransform contentPanel;
    InfoHubView currentView;
    List<IHTabButton> tabButtons;
    InfoHub infoHub;
    InfoHubView currentViewPrefab;

    public override void BuildView(List<IHViewElement> elements)
    {
        if (tabButtons == null)
        {
            tabButtons = new List<IHTabButton>();

            foreach (var tabView in tabViews)
            {
                var tabButton = Instantiate(tabButtonPrefab, tabsPanel);
                Utilities.ResetTransform(tabButton.transform, tabsPanel);

                tabButton.Initialize(
                    tabView.buttonName,
                    tabView.buttonIcon,
                    () => BuildEmbededView(tabView, tabButton)
                );

                tabButtons.Add(tabButton);
            }
        }

        if (currentView == null && tabViews.Count > 0)
        {
            _ = BuildEmbededView(tabViews[0], tabButtons[0]);
        }
    }

    public bool SetViews(List<InfoHubView> views)
    {
        bool hasChanged = tabViews == null || tabViews.Count != views.Count;

        if (!hasChanged)
        {
            for (int i = 0; i < views.Count; i++)
            {
                if (tabViews[i] != views[i])
                {
                    hasChanged = true;
                    break;
                }
            }
        }

        if (!hasChanged)
            return false;

        tabViews = views;

        if (tabButtons != null)
        {
            foreach (var button in tabButtons)
            {
                if (button != null)
                    Destroy(button.gameObject);
            }

            tabButtons = null;

            currentView?.DestroyView();
            currentView = null;
            currentViewPrefab = null;

            BuildView(new List<IHViewElement>());
        }

        return true;
    }

    async Task BuildEmbededView(InfoHubView view, IHTabButton tabButton)
    {
        currentViewPrefab = view;

        SelectTabButton(tabButton);
        EnableTabButtons(false);

        try
        {
            if (currentView != null)
            {
                currentView.DestroyView();
            }

            currentView = Instantiate(view, contentPanel);
            Utilities.ResetTransform(currentView.transform, contentPanel);
            currentView.transform.localScale *= 1.0f;

            var elements = await view.GetElements();

            currentView.BuildView(elements);
            currentView.InitListeners(infoHub);
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning(exception);
        }
        finally
        {
            EnableTabButtons(true);
        }

    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        if (currentView == null || currentViewPrefab == null)
            return;

        _ = ReBuildEmbeddedView();
    }

    private async Task ReBuildEmbeddedView()
    {
        var targetView = currentView;
        var sourceView = currentViewPrefab;

        EnableTabButtons(false);

        try
        {
            var elements = await sourceView.GetElements();

            if (targetView != currentView)
                return;

            targetView.ReBuildView(elements);
        }
        finally
        {
            EnableTabButtons(true);
        }
    }

    private void EnableTabButtons(bool enable)
    {
        if (tabButtons == null)
            return;

        tabButtons.ForEach(button =>
        {
            if (button != null)
                button.SetInteractable(enable);
        });
    }

    private void SelectTabButton(IHTabButton selectedButton)
    {
        if (selectedButton == null) return;

        foreach (var button in tabButtons)
        {
            button.ToggleButton(button == selectedButton);
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        this.infoHub = infoHub;
    }
    
    public override void DestroyView()
    {
        currentView?.DestroyView();
        base.DestroyView();
    }
}
