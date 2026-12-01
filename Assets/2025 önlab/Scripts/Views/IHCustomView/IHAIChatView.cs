using LLMUnity;
using Meta.WitAi.Dictation;
using Meta.WitAi.TTS.Utilities;
using System.Collections.Generic;
using System.Linq;
using TMPro;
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
    public TutorialTaskPresenter tutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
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
    private bool isActive;

    CoopTaskPlayerType currentPlayerType;

    void Awake()
    {
        enterButton.onClick.AddListener(EnterButtonpressedAsync);
        stopButton.onClick.AddListener(StopTTS);
        buttonSTT.onClick.AddListener(ToggleSTT);

        currentPlayerType = AppInit.Instance.PartyPresenter.GetPartyMembers().FirstOrDefault(p => p.id == AppInit.Instance.PlayerPresenter.GetCurrentPlayer().id).coopTaskPlayerType;
    }

    async void Start()
    {
        enterButton.interactable = false;

        llmAgent = GameObject.FindGameObjectWithTag("LLMAgent").GetComponent<LLMAgent>();
        rag = GameObject.FindGameObjectWithTag("RAG").GetComponent<RAG>();

        await LLM.WaitUntilModelSetup();
        await llmAgent.llm.WaitUntilReady();

        enterButton.interactable = true;
    }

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
        if (string.IsNullOrEmpty(question))
        {
            answerField.text = "Please enter a question.";
            return;
        }
        
        var tutorial = tutorialPresenter.GetTutorial();
        var tasks = tutorialTaskPresenter.GetAllTutorialTasks();

        string coopInfo = "";
        if (tutorial.isCoop)
        {
            string playerTypeString = currentPlayerType == CoopTaskPlayerType.PLAYER_ONE ? "Player One" : "Player Two";
            coopInfo = $"The tutorial is cooperative. The question is by {playerTypeString}.\n";
        }

        string completedTasks = TaskInfosToString(tasks.Where(t => t.isCompleted).ToList(), tutorial.isCoop);
        string currentTasks = TaskInfosToString(tasks.Where(t => t.isActive).ToList(), tutorial.isCoop);
        string futureTasks = TaskInfosToString(tasks.Where(t => !t.isCompleted && !t.isActive).ToList(), tutorial.isCoop);

        string context = $@"tutorial title: {tutorial.title}
description: {tutorial.description}

{coopInfo}
completed tasks:
{completedTasks}
current tasks:
{currentTasks}
future tasks:
{futureTasks}";

        (string[] results, float[] distances) = await rag.Search(question, 3);

        string ragResult = string.Join("\n\n", results);

        string prompt =
    $@"Answer the question using the results from the RAG system and the context. Your reply should only contain the answer to the question. Do not include any other information.

Question:
{question}

RAG Results:
{ragResult}

Context:
{context}";

        await llmAgent.Chat(prompt, SetAnswer, AnswerCompleted);
    }

    string TaskInfosToString(List<TutorialTaskDto> tasks, bool isCoop)
    {
        string result = "";

        foreach (var task in tasks)
        {
            string playerString = "";
            if (isCoop)
            {
                string playerTypeString = task.taskPlayerType == CoopTaskPlayerType.PLAYER_ONE ? "Player One" : "Player Two";
                playerString = $"this task is for {playerTypeString}\n";
            }
            result += $@"{task.title}:
description: {task.description}
{playerString}
";
        }

        return result;
    }

    private void SetAnswer(string response)
    {
        if (!isActive)
            return;

        answer = response;
        answerField.text = answer;
    }

    private void AnswerCompleted()
    {
        if (!isActive)
            return;

        if (toggleTTS != null && toggleTTS.isOn)
            speaker.Speak(answer);
    }

    private void OnEnable()
    {
        isActive = true;
    }

    private void OnDisable()
    {
        isActive = false;

        if (speaker != null)
            speaker.Stop();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
    }
}
