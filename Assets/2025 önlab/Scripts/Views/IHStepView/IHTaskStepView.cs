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
    int currentStepIndex = 0;
    int stepsDone = 0;
    [SerializeField] Image targetImage;
    int lastStepIndex = 0;
    IHTaskStep currentElement;

    public override void BuildView(Transform parent, List<IHViewElement> elements)
    {
        var transformCopy = Utilities.CopyTransform(transform);
        transform.SetParent(parent);
        Utilities.ResetTransformFromCopy(transform, transformCopy);

        lastStepIndex = elements.Count - 1;
        
        if (lastStepIndex + 1> 0 && elements.All(e => e is IHTaskStep))
        {
            this.elements = elements;
            doneButton.onClick.AddListener(() => TaskDone());

            backwardButton.onClick.AddListener(() => Step(-1));
            forwardButton.onClick.AddListener(() => Step(1));
            extraButton.onClick.AddListener(() => LoadImage());
            
            extraButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Help";
            allStepText.text = (lastStepIndex + 1).ToString();
            
            BuildStep();
        }
        else
        {
            Debug.LogError("IHTaskStepView csak IHTaskStep elemekkel használható!");
        }
    }

    void Step(int stepCount)
    {
        currentStepIndex += stepCount;
        BuildStep();
    }

    void TaskDone()
    {
        currentElement.completed = true;
        if (!isLastElement())
        {
            Step(1);
        }
    }

    void BuildStep()
    {
        currentElement = elements[currentStepIndex] as IHTaskStep;
        descriptionText.text = currentElement.description;
        currentStepText.text = (currentStepIndex + 1).ToString();

        backwardButton.gameObject.SetActive(currentStepIndex > 0);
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
        return currentStepIndex == lastStepIndex;
    }
}