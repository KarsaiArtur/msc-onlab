using UnityEngine;
using UnityEngine.UI;

public class IHAvatarWidget : MonoBehaviour
{
    [SerializeField] Image avatarIconImage;
    [SerializeField] Image avatarBackgroundImage;


    public void Initialize(CachedUserData cachedUserData)
    {
        var avatarIcon = AvatarHelper.Instance.GetSprite(cachedUserData.avatarIcon);
        var avatarPrimaryColor = AvatarHelper.Instance.GetColor(cachedUserData.primaryColor);
        var avatarSecondaryColor = AvatarHelper.Instance.GetColor(cachedUserData.secondaryColor);

        avatarIconImage.sprite = avatarIcon;
        avatarBackgroundImage.color = avatarSecondaryColor;
        avatarIconImage.color = avatarPrimaryColor;
    }
}