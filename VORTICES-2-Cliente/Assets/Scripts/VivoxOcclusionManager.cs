using UnityEngine;
using Unity.Services.Vivox;

public class VivoxOcclusionManager : MonoBehaviour
{
    private const float CheckInterval = 0.3f;
    private const int OccludedVolume = -30; // rango -50..50, default 0
    private const int ClearVolume = 0;
    private const string OccluderLayerName = "AudioOccluder";

    private float _timer;
    private string _channelName;
    private int _occluderMask;

    public void Init(string positionalChannelName)
    {
        _channelName = positionalChannelName;
        _occluderMask = LayerMask.GetMask(OccluderLayerName);

        if (_occluderMask == 0)
            Debug.LogWarning("[VivoxOcclusion] Layer 'AudioOccluder' no encontrado. " +
                "Créalo en Edit: Project Settings: Tags and Layers y asígnalo a los objetos..");
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < CheckInterval) return;
        _timer = 0f;
        CheckOcclusion();
    }

    private void CheckOcclusion()
    {
        if (string.IsNullOrEmpty(_channelName)) return;
        if (VivoxService.Instance?.ActiveChannels == null) return;
        if (!VivoxService.Instance.ActiveChannels.ContainsKey(_channelName)) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        var participants = VivoxService.Instance.ActiveChannels[_channelName];
        var remotePlayers = FindObjectsOfType<PlayerConnId>();

        foreach (var player in remotePlayers)
        {
            if (player.isLocalPlayer || player.vivoxUserId < 0) continue;

            VivoxParticipant match = FindParticipant(participants, player.vivoxUserId);
            if (match == null) continue;

            bool occluded = _occluderMask != 0 &&
                IsOccluded(cam.transform.position, player.transform.position);
            match.SetLocalVolume(occluded ? OccludedVolume : ClearVolume);
        }
    }

    private static VivoxParticipant FindParticipant(
        System.Collections.Generic.IReadOnlyCollection<VivoxParticipant> participants, int userId)
    {
        string target = userId.ToString();
        foreach (var p in participants)
        {
            if (!p.IsSelf && p.DisplayName == target)
                return p;
        }
        return null;
    }

    private bool IsOccluded(Vector3 from, Vector3 to)
    {
        if (_occluderMask == 0) return false; // layer no configurado → sin oclusión
        Vector3 dir = to - from;
        float dist = dir.magnitude;
        return Physics.Raycast(from, dir.normalized, dist - 0.5f,
            _occluderMask, QueryTriggerInteraction.Ignore);
    }
}
