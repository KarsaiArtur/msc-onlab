using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHAuthenticationView : InfoHubView
{
    [SerializeField] TMP_InputField userNameField;
    [SerializeField] TMP_InputField passwordField;
    [SerializeField] Button logInButton;
    [SerializeField] TextMeshProUGUI errorText;
    public PlayerPresenter playerPresenter 
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }

    void Awake()
    {
        userNameField.onValueChanged.AddListener((value) =>
        {
            DisableButton(logInButton, userNameField.text.Length > 0 && passwordField.text.Length > 0);
        });
        passwordField.onValueChanged.AddListener((value) =>
        {
            DisableButton(logInButton, userNameField.text.Length > 0 && passwordField.text.Length > 0);
        });

        logInButton.onClick.AddListener(async() =>
        {
            await LogIn();
        });
        errorText.text = "";

        tmpBackendIpInput.onValueChanged.AddListener((value) =>
        {
            Variables.BackendUrl = value;
        });
        tmpMultiplayerIpInput.onValueChanged.AddListener((value) =>
        {
            Variables.PublicId = value;
        });
    }

    public override void BuildView(List<IHViewElement> elements){}

    private void DisableButton(Button button, bool enabled)
    {
        button.enabled = enabled;
        var colors = button.colors;
        colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
    }

    private void OnUserLoggedin(UserLoggedinEventArgs args)
    {
        if (!args.success && !string.IsNullOrEmpty(args.errorMessage))
        {
            errorText.text = args.errorMessage;
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        playerPresenter.AddListenerOnUserLoggedin(OnUserLoggedin);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        playerPresenter.RemoveListenerOnUserLoggedin(OnUserLoggedin);
    }

    private async Task LogIn()
    {
        await playerPresenter.Login(userNameField.text, passwordField.text);
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }

    [SerializeField] TMP_InputField tmpBackendIpInput;
    [SerializeField] TMP_InputField tmpMultiplayerIpInput;
}
