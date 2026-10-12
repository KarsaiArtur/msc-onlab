using UnityEngine;
using UnityEngine.UI;

public class IHGraphConnection : MonoBehaviour
{
    public IHTaskNode fromNode;
    public IHTaskNode toNode;
    private RectTransform rectTransform;
    private RectTransform parentRect;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = transform.parent as RectTransform;

        GetComponent<Button>().onClick.AddListener(OnClicked);
    }

    public void Initialize(IHTaskNode fromNode, IHTaskNode toNode)
    {
        this.fromNode = fromNode;
        this.toNode = toNode;

        Update();
    }

    private void Update()
    {
        if (fromNode == null || toNode == null)
            return;

        RectTransform fromButton = fromNode.OutButtonRect;
        RectTransform toButton = toNode.InButtonRect;

        Vector2 start = parentRect.InverseTransformPoint(fromButton.position);

        Vector2 end = parentRect.InverseTransformPoint(toButton.position);

        Vector2 direction = end - start;
        float length = direction.magnitude;

        Vector2 middle = (start + end) * 0.5f;

        rectTransform.anchoredPosition = middle;
        rectTransform.sizeDelta = new Vector2(length, rectTransform.sizeDelta.y);

        float angle = Mathf.Atan2( direction.y, direction.x) * Mathf.Rad2Deg;

        rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnClicked()
    {
        IHGraphController.Instance.DeleteConnection(this);
    }
}