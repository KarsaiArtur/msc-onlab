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

  public static Color HexToColor(string hex)
    {
      hex = hex ?? "";
      if (hex.StartsWith("#"))
          hex = hex.Substring(1);

      if (hex.Length == 6)
      {
          byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
          byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
          byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);

          return new Color(r / 255f, g / 255f, b / 255f);
      }
      else if (hex.Length == 8)
      {
          byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
          byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
          byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
          byte a = byte.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber);

          return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
      }
      else
      {
          return Color.white;
      }
    }
}
