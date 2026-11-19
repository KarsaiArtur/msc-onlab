using LLMUnity;
using Meta.WitAi.Dictation;
using Meta.WitAi.TTS.Utilities;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UglyToad.PdfPig;
using UnityEngine;
using UnityEngine.UI;

public class IHAIChatView : InfoHubView
{
    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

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

    void Awake()
    {
        enterButton.onClick.AddListener(EnterButtonpressedAsync);
        stopButton.onClick.AddListener(StopTTS);
        buttonSTT.onClick.AddListener(ToggleSTT);
    }

    private bool isReady = false;

    async void Start()
    {
        Debug.Log("[AI] Start started");

        enterButton.interactable = false;

        try
        {
            GameObject agentObject = GameObject.FindGameObjectWithTag("LLMAgent");
            GameObject ragObject = GameObject.FindGameObjectWithTag("RAG");

            if (agentObject == null)
                throw new System.Exception("LLMAgent GameObject not found!");

            if (ragObject == null)
                throw new System.Exception("RAG GameObject not found!");

            llmAgent = agentObject.GetComponent<LLMAgent>();
            rag = ragObject.GetComponent<RAG>();

            if (llmAgent == null)
                throw new System.Exception("LLMAgent component not found!");

            if (rag == null)
                throw new System.Exception("RAG component not found!");

            Debug.Log("[AI] References assigned");

            bool modelReady = await LLM.WaitUntilModelSetup();

            Debug.Log($"[AI] Model setup completed: {modelReady}");

            if (!modelReady)
                throw new System.Exception("LLM model setup failed!");

            await llmAgent.llm.WaitUntilReady();

            Debug.Log("[AI] LLM service is ready");

            isReady = true;
            enterButton.interactable = true;

            Debug.Log("[AI] Initialization completed successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[AI] Initialization failed: {e}");
            answerField.text = "AI initialization failed. Check logs.";
        }
    }

    /*void Start()
    {
        enterButton.interactable = false;

        llmAgent = GameObject.FindGameObjectWithTag("LLMAgent").GetComponent<LLMAgent>();
        rag = GameObject.FindGameObjectWithTag("RAG").GetComponent<RAG>();

        enterButton.interactable = true;
    }*/

    public override void BuildView(List<IHViewElement> elements)
    {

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
        if (!tutorialPresenter.IsGuideAvailable())
        {
            answerField.text = "No guide available or the system is not ready yet.";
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

    /*public async Task LoadDocument(string path)
    {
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
    }*/

    public override void ReBuildView(List<IHViewElement> elements)
    {
    }
}
