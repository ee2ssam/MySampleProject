using UnityEngine;

namespace MySample
{
    /// <summary>
    /// 대화시스템 예제 UI 매니저
    /// </summary>
    public class DialogueUIManager : MonoBehaviour
    {
        #region Variables
        [SerializeField] private DialogueDataSO _dialogSO;
        #endregion

        #region Custom Method
        //대화 시작
        public void StartDialogue(int dialogNumber)
        {
            _dialogSO.StartDialogue(dialogNumber);
        }
        #endregion
    }
}