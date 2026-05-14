using UnityEngine;

public class ItemUiView : MonoBehaviour
{
    private TutorialObjectPresenter gravityPresenter;

    [SerializeField]
    private ActionButton gravityButton;

    void Start()
    {
        gravityPresenter = AppInit.Instance.TutorialObjectPresenter;
        gravityButton.onClick.AddListener(() =>
        {
            //gravityPresenter.ToggleGravity();
        }
        );
    }
}