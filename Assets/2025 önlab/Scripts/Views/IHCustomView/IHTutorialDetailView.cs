using System;
using System.Collections.Generic;
using System.Linq;
using Mirror;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHTutorialDetailView : InfoHubView
{
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TMP_InputField tutorialNameField;
    [SerializeField] TMP_InputField tutorialDescriptionField;
    [SerializeField] Button saveButton;
    [SerializeField] Button createButton;
    [SerializeField] SwitchViewButton removeButton;
    [SerializeField] SwitchViewButton startLobbyButton;
    [SerializeField] Button startTutorialButton;
    [SerializeField] VersionWidget versionWidget;
    [SerializeField] Button setSpawnButton;
    [SerializeField] GameObject setSpawnPanel;
    [SerializeField] Button saveAndExitButton;
    [SerializeField] Button exitButton;
    private IHTutorial selectedTutorial;
    private DateTime? serverLastModifiedAt;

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

    void Awake()
    {
        tutorialNameField.onValueChanged.AddListener((value) =>
        {
            DisableButton(createButton, tutorialNameField.text.Length > 0);
        });

        createButton.onClick.AddListener(Create);
        versionWidget.SetUploadAction(UploadTutorial);
        versionWidget.SetUpdateAction(UpdateTutorial);
        saveButton.onClick.AddListener(Save);
        exitButton.onClick.AddListener(Exit);
        saveAndExitButton.onClick.AddListener(SaveAndExit);

        startLobbyButton.AddListener(StartLobby);
        startTutorialButton.onClick.AddListener(StartPlayMode);

        setSpawnButton.onClick.AddListener(SetSpawnPoint);

        removeButton.AddListener(Remove);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        if (!IsInPlayMode() && !IsInTutorialEditor()) {
            BuildMainMenuView(elements);
        } else if (IsInTutorialEditor())
        {
            BuildEditorView();
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        tutorialTaskPresenter.AddListenerOnAdded(OnTaskAdded);
        tutorialTaskPresenter.AddListenerOnRemoved(OnTaskRemoved);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        tutorialTaskPresenter.RemoveListenerOnAdded(OnTaskAdded);
        tutorialTaskPresenter.RemoveListenerOnRemoved(OnTaskRemoved);
    }

    public void OnTaskAdded(TutorialTaskAddedEventArgs args)
    {
        ReBuildView(new List<IHViewElement>() { selectedTutorial });
    }

    public void OnTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        ReBuildView(new List<IHViewElement>() { selectedTutorial });
    }

    private void BuildEditorView()
    {
        //selectedTutorial = TutorialEditorManager.Instance.currentTutorial;
        selectedTutorial = IHTutorial.FromData(tutorialPresenter.GetTutorial());
        tutorialNameField.text = selectedTutorial.title;
        tutorialDescriptionField.text = selectedTutorial.description;

        startLobbyButton.gameObject.SetActive(false);
        startTutorialButton.gameObject.SetActive(true);
        saveButton.gameObject.SetActive(true);
        saveAndExitButton.gameObject.SetActive(true);
        exitButton.gameObject.SetActive(true);
        createButton.gameObject.SetActive(false);
        removeButton.gameObject.SetActive(false);
        versionWidget.gameObject.SetActive(false);
        setSpawnPanel.SetActive(true);

        DisableButton(saveButton, tutorialNameField.text.Length > 0);
        DisableButton(startTutorialButton, tutorialTaskPresenter.GetAllTutorialTasks().Count != 0);

        titleText.text = "Edit tutorial";
    }

    private void BuildMainMenuView(List<IHViewElement> elements)
    {
        if (elements.All(e => e is IHTutorial))
        {
            if (elements.Count != 0)
            {
                selectedTutorial = elements[0] as IHTutorial;
                serverLastModifiedAt = selectedTutorial?.lastModifiedAt;
            }
        }
        else
        {
            Debug.LogError($"IHTutorialDetailView csak IHTutorial elemekkel használható! ${elements[0].GetType()}");
        }

        if (selectedTutorial == null)
        {
            selectedTutorial = new IHTutorial("", "", new());
        }

        tutorialNameField.text = selectedTutorial.title;
        tutorialDescriptionField.text = selectedTutorial.description;

        exitButton.gameObject.SetActive(false);
        saveAndExitButton.gameObject.SetActive(false);
        startLobbyButton.gameObject.SetActive(selectedTutorial.id != null);
        startTutorialButton.gameObject.SetActive(false);
        saveButton.gameObject.SetActive(!IsInPlayMode() && selectedTutorial.id != null);
        createButton.gameObject.SetActive(!IsInTutorialEditor() && !IsInPlayMode() && selectedTutorial.id == null);
        removeButton.gameObject.SetActive(!IsInTutorialEditor() && !IsInPlayMode() && selectedTutorial.id != null);
        setSpawnPanel.SetActive(false);
        var tutorialTaskCount = tutorialTaskPresenter.GetAllTutorialTasks().Count;
        DisableButton(startTutorialButton, tutorialTaskCount != 0 && selectedTutorial.id != null);

        if (!IsInPlayMode() && selectedTutorial.id != null)
        {
            versionWidget.BuildWidget(serverLastModifiedAt, selectedTutorial.lastModifiedAt);
        } else
        {
            versionWidget.gameObject.SetActive(false);
        }

        DisableButton(saveButton, tutorialNameField.text.Length > 0);
        DisableButton(createButton, tutorialNameField.text.Length > 0);

        titleText.text = selectedTutorial.id == null ? "Create tutorial" : "Edit tutorial";
    }

    private void DisableButton(Button button, bool enabled)
    {
        button.enabled = enabled;
        var colors = button.colors;
        colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
    }

    private void Remove()
    {
        tutorialPresenter.DeleteTutorialLocally(selectedTutorial.id);
    }

    private void UploadTutorial()
    {
        /*var savedTutorial = HttpService.Instance.UploadTutorial(selectedTutorial);
        var updatedTutorial = new IHTutorialList();
        updatedTutorial.downloadedTutorial = savedTutorial;
        updatedTutorial.lastModifiedAt = savedTutorial.lastModifiedAt;
        ReBuildView(new List<IHViewElement>(){ updatedTutorial });*/
    }

    private void UpdateTutorial()
    {
        /*var updatedTutorial = HttpService.Instance.LoadTutorialFromJsonById(selectedTutorial.id);
        HttpService.Instance.SaveTutorialLocal(updatedTutorial);
        var updatedTutorialList = new IHTutorialList();
        updatedTutorialList.downloadedTutorial = updatedTutorial;
        updatedTutorialList.lastModifiedAt = updatedTutorial.lastModifiedAt;
        ReBuildView(new List<IHViewElement>(){ updatedTutorialList });*/
    }

    private void Create()
    {
        var tutorial = new TutorialDto(tutorialNameField.text, tutorialDescriptionField.text, MongoIdGenerator.Generate(), DateTime.Now,  new Vector3Data(new Vector3(0, 0, 0)), false);

        tutorialPresenter.SetTutorial(tutorial);
        Save();
    }

    private void Save()
    {
        var currentTutorial = tutorialPresenter.GetTutorial();
        var tutorial = new TutorialDto(currentTutorial, tutorialNameField.text, tutorialDescriptionField.text);

        tutorialPresenter.SetTutorial(tutorial);
        tutorialPresenter.SaveTutorialRequested();
    }

    private void Exit()
    {
        ObjectManager.Instance.ClearAllObjects();
        PartyLeaveManager.Leave();
        //TutorialEditorManager.Instance.ExitTutorial();
    }

    private void SaveAndExit()
    {
        Save();
        Exit();
    }

    private void StartLobby()
    {
        Save();

        var manager = NetworkManager.singleton;
        manager.StartHost();
    }

    private void StartPlayMode()
    {
        Save();
        TutorialPlayModeManager.Instance.StartTutorialPlayMode();
    }

    public bool IsInTutorialEditor()
    {
        return TutorialEditorManager.Instance.IsInTutorialEditor;
        
    }

    public bool IsInPlayMode()
    {
        return TutorialPlayModeManager.Instance.IsInTutorialPlayMode;
    }

    public void SetSpawnPoint()
    {
        TutorialEditorManager.Instance.SetSpawnPoint();
    }

    private IHTutorial SetTutorialValues(IHTutorial tutorial)
    {
        tutorial.title = tutorialNameField.text;
        tutorial.description = tutorialDescriptionField.text;
        return tutorial;
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }
}
