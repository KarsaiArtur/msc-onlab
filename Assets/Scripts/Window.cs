
using UnityEngine;

public class Window : MonoBehaviour
{
    [SerializeField] protected Color defaultCategoryColor;
    [SerializeField] protected Color activeCategoryColor;
    [SerializeField] protected Color defaultCategoryTitleColor;
    [SerializeField] protected Color activeCategoryTitleColor;
  public virtual void OnGrab()
  {

  }

  public virtual void OnTutorialComplete()
  {

  }

  public virtual string GetName()
  {
    return "Window";
  }
}