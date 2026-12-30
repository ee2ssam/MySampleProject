using UnityEngine;

namespace MySample.ClickAndMove
{
    public class TopDownCamera : MonoBehaviour
    {
        #region Variables       
        public Transform cinemachineCameraTarget;

        [SerializeField] private float angleX = 45f;     //플레이어로 부터의 회전각도
        [SerializeField] private float angleY = 45f;     //플레이어로 부터의 회전각도
        [SerializeField] private float smoothSpeed = 0.5f;  //카메라 이동 속도        
        #endregion

        private void Start()
        {   
            transform.rotation = Quaternion.Euler(angleX, 0f, 0f);            
        }

        private void LateUpdate()
        {
            HandleCamera();
        }

        void HandleCamera()
        {            
            Quaternion finalRoation = Quaternion.Euler(transform.rotation.eulerAngles.x,
                cinemachineCameraTarget.rotation.eulerAngles.y + angleY, transform.rotation.eulerAngles.z);
            transform.rotation = Quaternion.Slerp(transform.rotation, finalRoation, smoothSpeed * Time.deltaTime);
        }
    }
}