

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class VersionWidget : MonoBehaviour
{
  
    [SerializeField] TextMeshProUGUI versionText;
    [SerializeField] Button uploadButton;
    [SerializeField] Button updateButton;

    public void SetUploadAction(UnityAction unityAction)
    {
        uploadButton.onClick.AddListener(unityAction);
    }

    public void SetUpdateAction(UnityAction unityAction)
    {
        updateButton.onClick.AddListener(unityAction);
    }

    public void SetVersionText(string text)
    {
        versionText.text = text;
    }

    public void BuildWidget(DateTime? serverLastModifiedAt, DateTime? localLastModifiedAt)
    {
        if (serverLastModifiedAt == null && localLastModifiedAt == null)
        {
            gameObject.SetActive(false);
            return;
        }
        
        gameObject.SetActive(false);
        //gameObject.SetActive(true);

        if (serverLastModifiedAt == null || serverLastModifiedAt < localLastModifiedAt)
        {
            versionText.text = "Local save has a newer version";
            uploadButton.gameObject.SetActive(true);
            updateButton.gameObject.SetActive(false);
        } else if (serverLastModifiedAt > localLastModifiedAt)
        {
            versionText.text = "Server has a newer version";
            uploadButton.gameObject.SetActive(false);
            updateButton.gameObject.SetActive(true);
        } else
        {
            versionText.text = "Current version is up to date";
            uploadButton.gameObject.SetActive(false);
            updateButton.gameObject.SetActive(false);
        }
      
    }
}