using UnityEngine;
using UnityEngine.InputSystem;

namespace MySample.CameraSystem
{
    public class CameraController : MonoBehaviour
    {
        #region Variables
        protected PlayerInput m_Input;                 // Reference used to determine how Ellen should move.

        [Header("Cinemachine")]
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        public Transform CinemachineCameraTarget;

        [Tooltip("How far in degrees can you move the camera up")]
        public float TopClamp = 70.0f;

        [Tooltip("How far in degrees can you move the camera down")]
        public float BottomClamp = -30.0f;

        [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
        public float CameraAngleOverride = 0.0f;

        [Tooltip("For locking the camera position on all axis")]
        public bool LockCameraPosition = false;

        // cinemachine
        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;

        //private GameObject _mainCamera;

        private const float _threshold = 0.01f;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            
        }

        private void Start()
        {
            m_Input = GetComponent<PlayerInput>();
            _cinemachineTargetYaw = CinemachineCameraTarget.rotation.eulerAngles.y;            
        }

        private void LateUpdate()
        {
            CameraRotation();
        }
        #endregion

        #region Custom Method
        private void CameraRotation()
        {
            // if there is an input and camera position is not fixed
            if (m_Input.Look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
                //Don't multiply mouse input by Time.deltaTime;
                //float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;
                float deltaTimeMultiplier = 1.0f;

                _cinemachineTargetYaw += m_Input.Look.x * deltaTimeMultiplier;
                _cinemachineTargetPitch += m_Input.Look.y * deltaTimeMultiplier;
            }

            // clamp our rotations so our values are limited 360 degrees
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

            // Cinemachine will follow this target
            CinemachineCameraTarget.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
                _cinemachineTargetYaw, 0.0f);
        }

        private float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f) lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);
        }
        #endregion
    }
}