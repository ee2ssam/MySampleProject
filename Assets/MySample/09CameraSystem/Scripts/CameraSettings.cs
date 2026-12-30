using Unity.Cinemachine;
using UnityEngine;

public class CameraSettings : MonoBehaviour
{
    public CinemachineCamera freeLookCamera;
    public Transform follow;
    public Transform lookAt;

    public BoolEventChannelSO _CameraEnable_Channel;

    void Awake()
    {
        UpdateCameraSettings();

        //_CameraEnable_Channel.OnEventRaised += CameraEnable;
    }

    void UpdateCameraSettings()
    {
        if (freeLookCamera == null)
            return;

        freeLookCamera.Follow = follow;
        freeLookCamera.LookAt = lookAt;
    }

    void CameraEnable(bool enable)
    {
        freeLookCamera.enabled = enable;
    }

}