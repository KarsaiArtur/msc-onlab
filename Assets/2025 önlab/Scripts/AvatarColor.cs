using UnityEngine;

public class AvatarColor : MonoBehaviour
{
    [SerializeField] AvatarColorType colorType;
    [SerializeField] Color color;

    public AvatarColorType ColorType
    {
        get
        {
            return colorType;
        }
    }

    public Color Color
    {
        get
        {
            return color;
        }
    }
}