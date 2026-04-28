using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTabsView : InfoHubView
{
    [SerializeField] List<InfoHubView> tabViews;
    [SerializeField] Button tabButtonPrefab;
    [SerializeField] RectTransform tabBackground;
    [SerializeField] RectTransform tabLine;
    [SerializeField] RectTransform tabsPanel;
    InfoHub infoHub;
    InfoHubView currentView;
    List<Button> tabButtons;

    public async override void BuildView(List<IHViewElement> elements)
    {
        var panelWidth = tabsPanel.rect.width;

        var buttonWidth = panelWidth / tabViews.Count;
        tabButtons = new List<Button>();
        for (var i = 0; i < tabViews.Count; i++)
        {
            var tabView = tabViews[i];
            var tabButton = Instantiate(tabButtonPrefab, tabsPanel);
            tabButton.gameObject.name = tabView.buttonName;
            tabButton.GetComponentInChildren<TextMeshProUGUI>().text = tabView.buttonName;
            Utilities.ResetTransform(tabButton.transform, tabsPanel);

            tabButton.onClick.AddListener(() => SelectTab(tabButton, tabView));
            tabButton.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, buttonWidth);
            tabButtons.Add(tabButton);
        }

        await BuildEmbededView(tabViews[0]);

        tabBackground.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, buttonWidth);
        tabBackground.transform.localPosition = new Vector3(buttonWidth / 2, 0, 0);
        tabLine.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, buttonWidth);
        infoHub = GetComponentInParent<InfoHub>();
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
        currentView.transform.localScale *= 0.88f;

        //currentView.InitListeners(infoHub);
        var elements = await view.GetElements();
        await Task.Delay(3000);
        currentView.BuildView(elements);
        EnableTabButtons(true);
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }

    private async void SelectTab(Button tab, InfoHubView view){
        var pos = tab.transform.localPosition.x;
        tabBackground.transform.DOLocalMoveX(pos, 0.2f);

        await BuildEmbededView(view);
    }

    private void EnableTabButtons(bool enable)
    {
        tabButtons.ForEach(b => b.interactable = enable);
    }
}
