using UnityEngine;

public class AvatarIcon : MonoBehaviour
{
    [SerializeField] AvatarIconType iconType;
    [SerializeField] Sprite sprite;

    public AvatarIconType IconType
    {
        get
        {
            return iconType;
        }
    }

    public Sprite Sprite
    {
        get
        {
            return sprite;
        }
    }
}