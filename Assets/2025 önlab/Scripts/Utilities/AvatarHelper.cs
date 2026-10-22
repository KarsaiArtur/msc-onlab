using System.Collections.Generic;
using UnityEngine;

public class AvatarHelper : MonoBehaviour
{
    public static AvatarHelper Instance { get; private set; }

    [SerializeField] AvatarIcon[] avatarIcons;
    [SerializeField] AvatarColor[] avatarColors;

    Dictionary<AvatarIconType, AvatarIcon> iconDictionary;
    Dictionary<AvatarColorType, AvatarColor> colorDictionary;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        iconDictionary = new Dictionary<AvatarIconType, AvatarIcon>();

        foreach (var avatarIcon in avatarIcons)
        {
            if (avatarIcon == null) continue;

            if (iconDictionary.ContainsKey(avatarIcon.IconType))
            {
                Debug.LogWarning($"Duplicate avatar icon type: {avatarIcon.IconType}");
                continue;
            }

            iconDictionary.Add(avatarIcon.IconType, avatarIcon);
        }

        colorDictionary = new Dictionary<AvatarColorType, AvatarColor>();
        
        foreach (var avatarColor in avatarColors)
        {
            if (avatarColor == null) continue;

            if (colorDictionary.ContainsKey(avatarColor.ColorType))
            {
                Debug.LogWarning($"Duplicate avatar color type: {avatarColor.ColorType}");
                continue;
            }

            colorDictionary.Add(avatarColor.ColorType, avatarColor);
        }
    }

    public Sprite GetSprite(AvatarIconType iconType)
    {
        if (iconDictionary.TryGetValue(iconType, out var avatarIcon))
        {
            return avatarIcon.Sprite;
        }

        Debug.LogWarning($"Avatar icon not found: {iconType}");
        return null;
    }

    public Color GetColor(AvatarColorType iconType)
    {
        if (colorDictionary.TryGetValue(iconType, out var avatarColor))
        {
            return avatarColor.Color;
        }

        Debug.LogWarning($"Avatar color not found: {iconType}");
        return Color.white;
    }

    public AvatarIcon[] GetAvatarIcons()
    {
        return avatarIcons;
    }

    public AvatarColor[] GetAvatarColors()
    {
        return avatarColors;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}