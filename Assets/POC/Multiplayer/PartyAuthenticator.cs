using Mirror;
using UnityEngine;
using System.Linq;

public struct AuthRequestMessage : NetworkMessage
{
    public string playerId;
    public string partyCode;
}

public struct AuthResponseMessage : NetworkMessage
{
    public bool accepted;
    public string reason;
}

public class PartyAuthenticator : NetworkAuthenticator
{
    public PartyPresenter PartyPresenter => AppInit.Instance.PartyPresenter;
    public PlayerPresenter PlayerPresenter => AppInit.Instance.PlayerPresenter;
    public TutorialPresenter TutorialPresenter => AppInit.Instance.TutorialPresenter;

    public override void OnStartServer()
    {
        NetworkServer.RegisterHandler<AuthRequestMessage>(OnAuthRequest, false);
    }

    public override void OnStartClient()
    {
        NetworkClient.RegisterHandler<AuthResponseMessage>(OnAuthResponse, false);
    }

    public override void OnClientAuthenticate()
    {
        NetworkClient.Send(new AuthRequestMessage
        {
            playerId = PlayerPresenter.GetCurrentPlayer().id,
            partyCode = PartyPresenter.GetEnteredPartyCode()
        });
    }

    void OnAuthRequest(NetworkConnectionToClient conn, AuthRequestMessage msg)
    {
        bool alreadyJoined = PartyPresenter.GetPartyMembers().Any(p => p.id == msg.playerId);
        bool partyCodeMatches = PartyPresenter.GetPartyCode() == msg.partyCode;
        bool hasPartyStarted = TutorialPresenter.GetTutorialMode() != TutorialMode.Hub;
        Debug.Log(alreadyJoined + " " + partyCodeMatches + " " + hasPartyStarted);

        if (alreadyJoined)
        {
            conn.Send(new AuthResponseMessage
            {
                accepted = false,
                reason = "Player already in party."
            });

            conn.Disconnect();
            return;
        }

        if (!partyCodeMatches)
        {
            conn.Send(new AuthResponseMessage
            {
                accepted = false,
                reason = "Party code does not match."
            });

            conn.Disconnect();
            return;
        }

        if (hasPartyStarted)
        {
            conn.Send(new AuthResponseMessage
            {
                accepted = false,
                reason = "Party has already started."
            });

            conn.Disconnect();
            return;
        }

        conn.authenticationData = msg.playerId;

        conn.Send(new AuthResponseMessage
        {
            accepted = true
        });

        ServerAccept(conn);
    }

    void OnAuthResponse(AuthResponseMessage msg)
    {
        if (!msg.accepted)
        {
            Debug.Log(msg.reason);
            NetworkClient.Disconnect();
            return;
        }

        ClientAccept();
    }
}