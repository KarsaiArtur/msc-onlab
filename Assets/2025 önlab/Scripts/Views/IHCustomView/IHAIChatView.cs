using DG.Tweening;
using LLMUnity;
using Meta.WitAi.Dictation;
using Meta.WitAi.TTS.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UglyToad.PdfPig;
using UnityEngine;
using UnityEngine.UI;

public class IHAIChatView : InfoHubView
{
    [SerializeField] TMP_InputField questionField;
    [SerializeField] TMP_InputField answerField;
    [SerializeField] Button enterButton;
    [SerializeField] Toggle toggleTTS;
    [SerializeField] Button stopButton;
    [SerializeField] Button buttonSTT;
    [SerializeField] Image image;
    [SerializeField] TTSSpeaker speaker;
    [SerializeField] DictationService dictation;

    private string question = "";
    private string answer = "";
    private LLMAgent llmAgent;
    public RAG rag;
    private bool micOn = false;
    private bool isReady = false;

    void Awake()
    {
        enterButton.onClick.AddListener(EnterButtonpressedAsync);
        stopButton.onClick.AddListener(StopTTS);
        buttonSTT.onClick.AddListener(ToggleSTT);
    }

    async void Start()
    {
        enterButton.interactable = false;

        llmAgent = GameObject.FindGameObjectWithTag("LLMAgent").GetComponent<LLMAgent>();
        rag = GameObject.FindGameObjectWithTag("RAG").GetComponent<RAG>();

        rag.ReturnChunks(true);
        await LoadDocument(Application.streamingAssetsPath + "/manual.pdf");

        isReady = true;
        enterButton.interactable = true;
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        //if (elements.All(e => e is IHTask))
        //{
        //    if (elements.Count != 0)
        //    {
        //        selectedTask = elements[0] as IHTask;
        //    }
        //}
        //else
        //{
        //    Debug.LogError($"IHAIChatView csak ? elemekkel haszn?lhat?! ${elements[0].GetType()}");
        //}
    }

    void Update()
    {
        if (!dictation.MicActive && micOn)
        {
            ToggleSTT();
        }
    }

    private void StopTTS()
    {
        speaker.Stop();
    }

    private void ToggleSTT()
    {
        micOn = !micOn;
        if (micOn)
        {
            dictation.Activate();
            image.color = Color.green;
        }
        else
        {
            dictation.Deactivate();
            image.color = Color.red;
        }
    }

    private async void EnterButtonpressedAsync()
    {
        if (!isReady)
        {
            Debug.LogWarning("Az AI még nem áll készen.");
            return;
        }

        question = questionField.text;
        (string[] results, float[] distances) = await rag.Search(question, 3);
        /*for(int i = 0; i < results.Length; i++)
        {
            Debug.Log($"Result {i}: {results[i]} (distance: {distances[i]})");
        }*/

        string context = string.Join("\n\n", results);

        string prompt =
    $@"Answer the question using the following document.

Document:
{context}

Question:
{question}";

        //Debug.Log(context);
        //Debug.Log(question);
        //Debug.Log(prompt);

        await llmAgent.Chat(prompt, SetAnswer, AnswerCompleted);
    }

    private void SetAnswer(string response)
    {
        answer = response;
        answerField.text = answer;
    }

    private void AnswerCompleted()
    {
        if (toggleTTS.isOn)
            speaker.Speak(answer);
    }

    public async Task LoadDocument(string path)
    {
        //string text = System.IO.File.ReadAllText(path);
        string text = "";

        using (var document = PdfDocument.Open(path))
        {
            foreach (var page in document.GetPages())
            {
                text += page.Text;
            }
        }

        rag.Clear();
        await rag.Add(text);

        //Debug.Log("document loaded");
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
    }
}
