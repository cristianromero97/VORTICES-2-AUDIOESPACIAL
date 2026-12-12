using UnityEngine;
using Mirror;

public class PlayerConnId : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnConnIdChanged))]
    public int connId = -1;

    // Desactivar en caso de volver a la versión anterior
    // Eliminar VivoxOclusionManager.cs en caso de volver a la versión anterior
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

        if (isLocalPlayer)
        {
            if (!Application.isEditor)
            {
                foreach (var r in GetComponentsInChildren<Renderer>())
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                Debug.Log($"[PlayerConnId] Prefab del jugador (connId={newId}) → ShadowsOnly (build VR).");
            }
            else
            {
                Debug.Log($"[PlayerConnId] Prefab del jugador (connId={newId}) → visible (Editor).");
            }
        }
    }
}
