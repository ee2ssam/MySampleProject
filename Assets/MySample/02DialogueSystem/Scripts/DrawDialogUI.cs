using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

namespace MySample
{
    /// <summary>
    /// 대화창 그리기
    /// </summary>
    public class DrawDialogUI : MonoBehaviour
    {
        #region Variables
        [SerializeField] private DialogueDataSO _dialogSO;

        //[SerializeField] private UIDialogueChoicesManager _choicesManager = default;
        //[Header("Listening to channels")]
        //public DialogueDataChannelSO _ToggleDialogUIEvent;

        [Header("UI")]
        [SerializeField] private TextMeshProUGUI _lineText = default;
        [SerializeField] private TextMeshProUGUI _actorNameText = default;
        [SerializeField] private GameObject _actorNamePanel = default;
        //[SerializeField] private GameObject _playerNamePanel = default;
        
        [SerializeField] private GameObject _npcImage;
        [SerializeField] private GameObject _nextButton;

        [Tooltip("타이핑 문자 간 간격(초)")]
        public float typingSpeed = 0.03f;

        [Tooltip("Resources 폴더 내 캐릭터 이미지가 들어있는 폴더 이름(예: NpcImage)")]
        public string npcImageFolder = "Dialogue/NpcImage";

        Image _npcImageComponent;
        Coroutine _typingCoroutine;

        string _fullSentence = "";
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            if (_npcImage != null)
                _npcImageComponent = _npcImage.GetComponent<Image>();

            //이벤트 등록                
            if (_dialogSO != null)
            {   
                _dialogSO._ToggleDialogUIEvent += ToggleDialogueUI;
            }
            /*if (_ToggleDialogUIEvent != null)
            {
                _ToggleDialogUIEvent.OnEventRaised += ToggleDialogueUI;
            }*/
        }

        private void Start()
        {
            ToggleDialogueUI(null);
        }

        private void OnDestroy()
        {
            //이벤트 제거
            if (_dialogSO != null)
            {   
                _dialogSO._ToggleDialogUIEvent -= ToggleDialogueUI;
            }
            /*if (_ToggleDialogUIEvent != null)
            {
                _ToggleDialogUIEvent.OnEventRaised -= ToggleDialogueUI;
            }*/
        }
        #endregion

        #region Custom Method
        //대화 계속
        public void DrawNextDialogue()
        {
            DrawDialogue(_dialogSO.NextDialogue());
        }

        //대화 빨리 넘기기
        public void QuickDialgue()
        {
            //타이핑 연출 체크
            if (_fullSentence == "")
            {
                //다음 대사 계속
                DrawDialogue(_dialogSO.NextDialogue());
            }
            else
            {
                //타이핑 연출 끝내기
                FinishTypingNow();
            }
        }

        //대화창 토글
        private void ToggleDialogueUI(Dialog dialog)
        {
            //dialog 대화창 셋팅
            if (dialog == null)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
                DrawDialogue(dialog);
            }
        }

        /// <summary>
        /// 전달된 Dialog 데이터를 UI에 적용하고 타이핑 연출을 시작합니다.
        /// 이미지 로드는 Resources/{npcImage}/{파일이름} 형태로 시도합니다.
        /// </summary>
        public void DrawDialogue(Dialog dialog)
        {
            if (dialog == null)
                return;

            //npc Image
            if (dialog.character > 0)
            {
                if (_npcImage != null)
                    _npcImage.SetActive(true);

                if (_npcImageComponent != null)
                {
                    Sprite s = LoadNpcSpriteForCharacter(dialog.character);
                    if (s != null)
                        _npcImageComponent.sprite = s;
                }
            }
            else //dialog.charater <= 0
            {
                if (_npcImage != null)
                    _npcImage.SetActive(false);
            }

            //name Panel
            _actorNamePanel.SetActive(true);
            //_playerNamePanel.SetActive(false);
            _actorNameText.text = dialog.name;

            //Choic Button

            // 타이핑 시작
            if (_typingCoroutine != null)
                StopCoroutine(_typingCoroutine);
            _typingCoroutine = StartCoroutine(TypingSentence(dialog.sentence));
        }

        IEnumerator TypingSentence(string typingText)
        {
            if (_lineText == null)
                yield break;

            // 연출 시작
            if (_nextButton != null)
                _nextButton.SetActive(false);

            _fullSentence = typingText;
            _lineText.text = "";

            foreach (char latter in typingText)
            {
                _lineText.text += latter;
                yield return new WaitForSeconds(typingSpeed);
            }

            // 연출 끝나면
            if (_nextButton != null)
                _nextButton.SetActive(true);

            _fullSentence = "";
            _typingCoroutine = null;
        }


        /// <summary>
        /// 타이핑 중이면 즉시 전체 문장을 표시합니다.
        /// (예: 사용자가 빠르게 넘기기 원할 때 호출)
        /// </summary>
        private void FinishTypingNow()
        {
            if (_lineText == null || _fullSentence == "")
                return;

            _lineText.text = _fullSentence;

            if (_nextButton != null)
                _nextButton.SetActive(true);

            _fullSentence = "";

            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }
        }

        Sprite LoadNpcSpriteForCharacter(int characterIndex)
        {
            var path = $"{npcImageFolder}/{characterIndex}";
            var sprite = ResourcesManager1.Load<Sprite>(path);

            return sprite;
        }
        #endregion
    }
}