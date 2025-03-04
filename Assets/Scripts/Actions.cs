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
}
