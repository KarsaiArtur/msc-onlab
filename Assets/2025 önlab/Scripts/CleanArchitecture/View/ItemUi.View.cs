using UnityEngine;
using UnityEngine.UI;

public class ItemUiView : MonoBehaviour
{
    private GravityPresenter gravityPresenter;

    [SerializeField]
    private ActionButton gravityButton;

    void Start()
    {
        gravityPresenter = AppInit.Instance.GravityPresenter;
        gravityButton.onClick.AddListener(() =>
        {
            gravityPresenter.ToggleGravity(ObjectManager.Instance.ActiveObjectID);
        }
        );
    }
}