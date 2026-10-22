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

    public async override void BuildView(List<IHViewElement> elements)
    {
        tabButtons = new List<IHTabButton>();
        foreach (var tabView in tabViews)
        {
            var tabButton = Instantiate(tabButtonPrefab, tabsPanel);
            Utilities.ResetTransform(tabButton.transform, tabsPanel);

            tabButton.Initialize(tabView.buttonName, tabView.buttonIcon, () => BuildEmbededView(tabView, tabButton));
            tabButtons.Add(tabButton);
        }


        await BuildEmbededView(tabViews[0], tabButtons[0]);
    }

    async Task BuildEmbededView(InfoHubView view, IHTabButton tabButton)
    {
        SelectTabButton(tabButton);
        EnableTabButtons(false);
        if (currentView != null)
        {
            currentView.DestroyView();
        }
        currentView = Instantiate(view, contentPanel);
        Utilities.ResetTransform(currentView.transform, contentPanel);
        currentView.transform.localScale *= 1.0f;//0.88f;

        var elements = await view.GetElements();
        currentView.BuildView(elements);
        currentView.InitListeners(infoHub);
        EnableTabButtons(true);
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }

    private void EnableTabButtons(bool enable)
    {
        tabButtons.ForEach(b => b.SetInteractable(enable));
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
