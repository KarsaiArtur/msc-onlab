using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DarkEffect : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] float offset;

    void Start()
    {
        var boundary = transform.GetComponentInParent<Boundary>();
        var size = boundary.GetSize();
        size = new Vector2((size.x - offset) / size.x, (size.y - offset) / size.y);
        
        var middle = boundary.GetMiddle();

        transform.localPosition = new Vector3(middle.x, transform.localPosition.y, middle.y);
        transform.localScale = new Vector3(size.x, transform.localScale.y, size.y);
    }
    private void OnTriggerEnter(Collider other){
        if (other.gameObject.CompareTag("MainCamera"))
        {
            FadeIn();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("MainCamera"))
        {
            FadeOut();
        }
    }
    public float fadeDuration = 5f;

    private Coroutine currentFadeCoroutine;
    public void FadeOut() => FadeTo(1f);
    public void FadeIn() => FadeTo(0f);

    public void FadeTo(float targetAlpha)
    {
        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }

        currentFadeCoroutine = StartCoroutine(FadeRoutine(targetAlpha));
    }

    private IEnumerator FadeRoutine(float targetAlpha)
    {
        Color color = image.color;
        float startAlpha = color.a;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            image.color = new Color(color.r, color.g, color.b, newAlpha);
            yield return null;
        }

        image.color = new Color(color.r, color.g, color.b, targetAlpha);
        currentFadeCoroutine = null;
    }
}
