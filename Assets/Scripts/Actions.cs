using UnityEngine;

public class Actions : MonoBehaviour
{
  public static void OpenAnimations(){
    Debug.Log("animation");
  }

  public static void CloseItem(GameObject gameObject){
    Destroy(gameObject);
  }

  public static void PlayAnimation(string animation){
    Debug.Log(animation);
  }

  public static void ToggleGameObject(GameObject gameObject){
    gameObject.SetActive(!gameObject.activeSelf);
  }

  public static void ToggleCollider(Collider collider){
    collider.enabled = !collider.enabled;
  }
}
