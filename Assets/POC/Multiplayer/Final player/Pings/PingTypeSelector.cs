using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class PingTypeSelector : MonoBehaviour
{
    [Header("Ping Visuals")]
    [SerializeField] private PingVisualCollection visualCollection;

    [Header("Controller Input")]
    [SerializeField] private InputActionProperty leftThumbstickAction;

    [SerializeField] private float deadzone = 0.3f;
    [SerializeField] private float changeInterval = 0.5f;

    [Header("Selector UI")]
    [SerializeField] private PingTypeSelectorItem itemPrefab;
    [SerializeField] private RectTransform imageContainer;

    [SerializeField] private float startOffsetX = 8f;
    [SerializeField] private float spacing = 21f;
    [SerializeField] private float verticalOffset = -20f;

    [SerializeField] private float smallSize = 10f;
    [SerializeField] private float bigSize = 40f;
    [SerializeField] private float animationDuration = 0.15f;[Header("Visibility")]
    [SerializeField] private GameObject selectorRoot;
    private bool isVisible;

    private void SetVisible(bool visible)
    {
        if (isVisible == visible)
            return;

        isVisible = visible;

        if (selectorRoot != null)
            selectorRoot.SetActive(visible);
    }

    private readonly List<PingTypeSelectorItem> items = new();

    private IReadOnlyList<PingVisual> pingVisuals;

    private int currentIndex;
    private float lastChangeTime;

    private TutorialPresenter tutorialPresenter => AppInit.Instance.TutorialPresenter;

    private int CenterIndex => items.Count / 2;

    private void Awake()
    {
        leftThumbstickAction.action?.Enable();

        isVisible = false;

        if (selectorRoot != null)
            selectorRoot.SetActive(false);
    }

    private void Start()
    {
        InitializeSelector();
    }

    private void Update()
    {
        bool canSelect = CanSelectPingType();

        SetVisible(canSelect);

        if (!canSelect)
            return;

        float thumbstickX = GetThumbstickX();

        if (Mathf.Abs(thumbstickX) < deadzone)
            return;

        if (Time.time - lastChangeTime < changeInterval)
            return;

        ChangePingType(thumbstickX > 0f);

        lastChangeTime = Time.time;
    }

    private bool CanSelectPingType()
    {
        TestPlayer localPlayer = TestPlayer.LocalPlayer;

        if (localPlayer == null || AppInit.Instance == null)
            return false;

        return localPlayer.CanPlacePing() && tutorialPresenter.IsPingModeActive();
    }

    private float GetThumbstickX()
    {
        return leftThumbstickAction.action != null ? leftThumbstickAction.action.ReadValue<Vector2>().x : 0f;
    }

    private void InitializeSelector()
    {
        if (AppInit.Instance == null)
        {
            Debug.LogError("AppInit is not initialized!");
            return;
        }

        if (visualCollection == null)
        {
            Debug.LogError("PingVisualCollection is not assigned!");
            return;
        }

        if (itemPrefab == null || imageContainer == null)
        {
            Debug.LogError("Item Prefab or Image Container is not assigned!");
            return;
        }

        pingVisuals = visualCollection.Visuals;

        if (pingVisuals == null || pingVisuals.Count == 0)
        {
            Debug.LogError("No PingVisuals found in PingVisualCollection!");
            return;
        }

        // Ellenőrizzük a vizuális elemeket.
        foreach (PingVisual visual in pingVisuals)
        {
            if (visual == null)
            {
                Debug.LogError("PingVisualCollection contains a null PingVisual!");
                return;
            }
        }

        // Létrehozzuk az UI elemeket.
        foreach (PingVisual visual in pingVisuals)
        {
            PingTypeSelectorItem item = Instantiate(
                itemPrefab,
                imageContainer,
                false
            );

            item.name = $"{visual.Type} Selector Item";

            items.Add(item);
        }

        // Megkeressük a korábban kiválasztott PingType indexét.
        PingType selectedType = tutorialPresenter.GetPingType();

        currentIndex = 0;

        for (int i = 0; i < pingVisuals.Count; i++)
        {
            if (pingVisuals[i].Type == selectedType)
            {
                currentIndex = i;
                break;
            }
        }

        tutorialPresenter.SetPingType(pingVisuals[currentIndex].Type);

        UpdateImages();
    }

    private void ChangePingType(bool next)
    {
        if (pingVisuals == null || pingVisuals.Count <= 1)
            return;

        currentIndex = Mod(
            currentIndex + (next ? 1 : -1),
            pingVisuals.Count
        );

        tutorialPresenter.SetPingType(pingVisuals[currentIndex].Type);

        RearrangeItems(next);
    }

    private void RearrangeItems(bool next)
    {
        int count = items.Count;

        if (count <= 1)
            return;

        int middleIndex = CenterIndex;

        // Az elemek új pozícióinak és méreteinek animálása.
        for (int i = 0; i < count; i++)
        {
            int targetIndex = Mod(
                i + (next ? -1 : 1),
                count
            );

            PingTypeSelectorItem item = items[i];

            item.RectTransform.DOKill();

            item.RectTransform.DOAnchorPos(
                new Vector2(
                    GetPositionX(targetIndex),
                    verticalOffset
                ),
                animationDuration
            ).SetEase(Ease.OutQuad);

            item.SetSelected(
                targetIndex == middleIndex,
                smallSize,
                bigSize,
                animationDuration,
                true
            );
        }

        if (next)
        {
            PingTypeSelectorItem first = items[0];

            items.RemoveAt(0);
            items.Add(first);
        }
        else
        {
            int lastIndex = items.Count - 1;
            PingTypeSelectorItem last = items[lastIndex];

            items.RemoveAt(lastIndex);
            items.Insert(0, last);
        }

        UpdateSprites();
    }

    private void UpdateImages()
    {
        for (int i = 0; i < items.Count; i++)
        {
            PingTypeSelectorItem item = items[i];

            item.RectTransform.anchoredPosition = new Vector2(
                GetPositionX(i),
                verticalOffset
            );

            item.SetSelected(
                i == CenterIndex,
                smallSize,
                bigSize,
                0f,
                false
            );
        }

        UpdateSprites();
    }

    private void UpdateSprites()
    {
        if (pingVisuals == null || pingVisuals.Count == 0)
            return;

        for (int i = 0; i < items.Count; i++)
        {
            int visualIndex = Mod(
                currentIndex + i - CenterIndex,
                pingVisuals.Count
            );

            items[i].SetVisual(pingVisuals[visualIndex]);
        }
    }

  private float GetPositionX(int index)
  {
      return startOffsetX + index * spacing;
  }

    private int Mod(int value, int modulo)
    {
        return (value % modulo + modulo) % modulo;
    }

    private void OnDestroy()
    {
        foreach (PingTypeSelectorItem item in items)
        {
            if (item != null)
                item.KillTweens();
        }

        leftThumbstickAction.action?.Disable();
    }
}