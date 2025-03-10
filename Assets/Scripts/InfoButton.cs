using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InfoButton : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] Transform rotateObject;
    [SerializeField] Transform textBackground;
    [SerializeField] Position position;
    Transform cam;
    [SerializeField] string text;

    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        
        rotateObject.rotation = rotateObject.rotation * Quaternion.Euler(0, 0, position.Rotation());
        textBackground.rotation = textBackground.rotation * Quaternion.Euler(0, 0, -position.Rotation());
        
        textBackground.localPosition += transform.right * position.Offset(textBackground.GetComponent<RectTransform>().sizeDelta.x);

        textField.text = text;
    }

    void LateUpdate()
    {

        Vector3 direction = transform.position + cam.forward;

        direction.y = transform.position.y;

        transform.LookAt(direction);
    }
}

public enum Position{
    TopLeft,
    BottomLeft,
    TopRight,
    BottomRight
}

public static class PositionExtensions
{
    public static int Rotation(this Position position)
    {
        return position switch
        {
            Position.TopLeft => 25,
            Position.BottomLeft => 155,
            Position.TopRight => -25,
            Position.BottomRight => -155,
            _ => 0
        };
    }

    public static float Offset(this Position position, float xOffset)
    {
        return position switch
        {
            Position.TopLeft or Position.BottomLeft => -xOffset,
            _ => 0,
        };
    }
}
