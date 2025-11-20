using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class IHTaskStepView : IHStepView
{
    int currentTaskIndex = 0;
    int tasksDone = 0;
    [SerializeField] Image targetImage;
    int lastTaskIndex = 0;
    IHTask currentElement;

    public override void BuildView(List<IHViewElement> elements)
    {
        lastTaskIndex = elements.Count - 1;
        
        if (lastTaskIndex + 1> 0 && elements.All(e => e is IHTask))
        {
            this.elements = elements;
            doneButton.onClick.AddListener(() => TutorialDone());

            backwardButton.onClick.AddListener(() => Step(-1));
            forwardButton.onClick.AddListener(() => Step(1));
            extraButton.onClick.AddListener(() => LoadImage());
            
            extraButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Help";
            allStepText.text = (lastTaskIndex + 1).ToString();
            
            BuildStep();
        }
        else
        {
            Debug.LogError("IHTaskStepView csak IHTask elemekkel használható!");
        }
    }

    void Step(int stepCount)
    {
        currentTaskIndex += stepCount;
        BuildStep();
    }

    void TutorialDone()
    {
        currentElement.completed = true;
        if (!isLastElement())
        {
            Step(1);
        }
    }

    void BuildStep()
    {
        currentElement = elements[currentTaskIndex] as IHTask;
        descriptionText.text = currentElement.description;
        currentStepText.text = (currentTaskIndex + 1).ToString();

        backwardButton.gameObject.SetActive(currentTaskIndex > 0);
        forwardButton.gameObject.SetActive(!isLastElement());
        extraButton.interactable = currentElement.imagePath != null;
        doneButton.interactable = !currentElement.completed;
    }

    void LoadImage()
    {
        StartCoroutine(DownloadImage(currentElement.imagePath));
    }

    private IEnumerator DownloadImage(string url)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + request.error);
        }
        else
        {
            Texture2D texture = DownloadHandlerTexture.GetContent(request);
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );

            targetImage.sprite = sprite;
        }
    }
    
    bool isLastElement()
    {
        return currentTaskIndex == lastTaskIndex;
    }
}