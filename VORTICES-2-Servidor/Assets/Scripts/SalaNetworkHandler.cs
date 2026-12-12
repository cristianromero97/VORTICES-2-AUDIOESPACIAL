using UnityEngine;
using Mirror;

public class SalaNetworkHandler : NetworkBehaviour
{
    public static SalaNetworkHandler Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Sincronización de posición de jugadores 

    [Command(requiresAuthority = false)]
    public void CmdUpdatePlayerPosition(int connId, Vector3 position, Quaternion rotation)
    {
        RpcUpdatePlayerPosition(connId, position, rotation);
    }

    [ClientRpc]
    void RpcUpdatePlayerPosition(int connId, Vector3 position, Quaternion rotation)
    {
        string playerName = $"Player [connId={connId}]";
        GameObject player = GameObject.Find(playerName);
        if (player == null)
        {
            Debug.LogWarning($"[SalaNetworkHandler] Prefab de jugador '{playerName}' no encontrado.");
            return;
        }

        // Evitar que el servidor mueva al jugador local, ya que este se mueve por su propio tracking
        NetworkIdentity ni = player.GetComponent<NetworkIdentity>();
        if (ni != null && ni.isLocalPlayer) return;

        player.transform.position = position;
        player.transform.rotation = rotation;
    }
}
