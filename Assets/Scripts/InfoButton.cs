using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoButton : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] Transform rotateObject;
    [SerializeField] Image textBackground;
    [SerializeField] Image line;
    Transform cam;

    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
    }

    Color calculateColorMix(Color color1, Color color2){
        float r = color1.r * color2.r;
        float g = color1.g * color2.g;
        float b = color1.b * color2.b;
        return new Color(r,g,b);
    }

    Vector3 MoveOnY(float hypotenuse, float angle)
    {
        float angleRad = angle * Mathf.Deg2Rad;

        float x = hypotenuse * Mathf.Cos(angleRad);
        float y = hypotenuse * Mathf.Sin(angleRad);

        return new Vector3(x, y, 0);
    }

    void LateUpdate()
    {

        Vector3 direction = transform.position + cam.forward;

        direction.y = transform.position.y;

        transform.LookAt(direction);
    }

    public void SetData(InfoButtonData infoButtonData){
        Color color = Actions.HexToColor(infoButtonData.color);
        Color textColor = Actions.HexToColor(infoButtonData.textColor);

        name = infoButtonData.buttonName;

        textField.text = infoButtonData.text;
        textField.color = textColor;
        
        rotateObject.rotation = rotateObject.rotation * Quaternion.Euler(0, 0, infoButtonData.direction.Rotation());
        textBackground.transform.rotation = textBackground.transform.rotation * Quaternion.Euler(0, 0, -infoButtonData.direction.Rotation());

        textBackground.transform.localPosition += MoveOnY(infoButtonData.direction.Offset(textBackground.GetComponent<RectTransform>().sizeDelta.x), textBackground.transform.localRotation.eulerAngles.z);

        var lineColor = calculateColorMix(color, line.color);
        line.color = new Color(lineColor.r, lineColor.g, lineColor.b, line.color.a);
        textBackground.color = new Color(color.r, color.g, color.b,line.color.a);

    }
}


[JsonConverter(typeof(StringEnumConverter))]
public enum Direction{
    [EnumMember(Value = "topLeft")]
    TopLeft,
    [EnumMember(Value = "bottomLeft")]
    BottomLeft,
    [EnumMember(Value = "topRight")]
    TopRight,
    [EnumMember(Value = "bottomRight")]
    BottomRight
}

public static class PositionExtensions
{
    public static int Rotation(this Direction position)
    {
        return position switch
        {
            Direction.TopLeft => 25,
            Direction.BottomLeft => 155,
            Direction.TopRight => -25,
            Direction.BottomRight => -155,
            _ => 0
        };
    }

    public static float Offset(this Direction position, float xOffset)
    {
        return position switch
        {
            Direction.TopLeft or Direction.BottomLeft => -xOffset,
            _ => 0,
        };
    }
}
