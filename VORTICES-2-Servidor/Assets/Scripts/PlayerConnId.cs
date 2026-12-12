using UnityEngine;
using Mirror;

public class PlayerConnId : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnConnIdChanged))]
    public int connId = -1;

    [SyncVar]
    public int vivoxUserId = -1;

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        var sm = Vortices.SessionManager.instance;
        if (sm != null) CmdSetVivoxUserId(sm.userId);
    }

    [Command]
    private void CmdSetVivoxUserId(int id) => vivoxUserId = id;

    private void OnConnIdChanged(int _, int newId)
    {
        if (newId < 0) return;
        gameObject.name = $"Player [connId={newId}]";
        Debug.Log($"[PlayerConnId] Player renombrado a 'Player [connId={newId}]'");

        // Si es el jugador local, ajusta la visibilidad de las sombras según el entorno (Editor o Build VR)
        if (isLocalPlayer)
        {
            if (!Application.isEditor)
            {
                foreach (var r in GetComponentsInChildren<Renderer>())
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                Debug.Log($"[PlayerConnId] Blob local (connId={newId}) → ShadowsOnly (build VR).");
            }
            else
            {
                Debug.Log($"[PlayerConnId] Blob local (connId={newId}) → visible (Editor).");
            }
        }
    }
}
