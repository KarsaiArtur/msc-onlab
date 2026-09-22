using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class IHTabsView : InfoHubView
{
    [SerializeField] List<InfoHubView> tabViews;
    [SerializeField] IHTabButton tabButtonPrefab;
    [SerializeField] RectTransform tabsPanel;
    InfoHubView currentView;
    List<IHTabButton> tabButtons;

    public async override void BuildView(List<IHViewElement> elements)
    {
        tabButtons = new List<IHTabButton>();
        foreach (var tabView in tabViews)
        {
            var tabButton = Instantiate(tabButtonPrefab, tabsPanel);
            Utilities.ResetTransform(tabButton.transform, tabsPanel);

            tabButton.Initialize(tabView.buttonName, tabView.buttonIcon, () => _ = BuildEmbededView(tabView));
            tabButtons.Add(tabButton);
        }


        await BuildEmbededView(tabViews[0]);
    }

    async Task BuildEmbededView(InfoHubView view)
    {
        EnableTabButtons(false);
        if (currentView != null)
        {
            Destroy(currentView.gameObject);
        }
        currentView = Instantiate(view, transform);
        Utilities.ResetTransform(currentView.transform, transform);
        currentView.transform.localScale *= 1.0f;//0.88f;

        var elements = await view.GetElements();
        currentView.BuildView(elements);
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
}
