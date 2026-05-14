using Mirror;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class NetworkGrabAuthority : NetworkBehaviour
{
    XRGrabInteractable grab;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();

        grab.selectEntered.AddListener(OnGrab);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        CmdTakeAuthority();
    }

    [Command(requiresAuthority = false)]
    void CmdTakeAuthority(NetworkConnectionToClient sender = null)
    {
        if (netIdentity.connectionToClient != null)
        {
            netIdentity.RemoveClientAuthority();
        }

        netIdentity.AssignClientAuthority(sender);
    }
}