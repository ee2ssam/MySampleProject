using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
//using System.IO;
//using System.Xml;
//using System.Xml.Serialization;

/*
엑셀파일을 unity가 읽을 수 있는 xml, json 파일을 AI 이용하여 만들기

1. xml 파일 만들기
- 프롬프트 : 첨부된 엑셀파일의 sheet1번의 데이터를 xml 파일로 만들어 주세요 xml 최상위의 태그 이름을 ArrayOfItem으로 해주세요
- 최상위 태그를 ArrayOf(Item이름) 이어야 List<> 형태로 한번에 읽어 올 수 있다

2. Json 파일 만들기
- List<> 를 속성으로 가진 직렬화된 클래스를 만든다
- json 데이터의 key name과 직렬화된 클래스의 List<> 변수명이 동일해야 한다
- 프롬프트 : 첨부된 엑셀파일 Shee1의 데이터를 JsonUtility.FromJson로 읽기 위한 json 파일로 만들어 주세요 json key name을 "data"(List<> 변수명)로 해주세요
*/

/// <summary>
/// 대화창 그리기
/// </summary>

namespace MySample
{
    /// <summary>
    /// 대화 목록 리스트를 관리하는 스크립터블 오브젝트
    /// </summary>
    [CreateAssetMenu(fileName = "new DialogData", menuName = "Data/Dialog Data")]
    public class DialogueDataSO : ScriptableObject
    {
        #region Variables
        [SerializeField] private string dataPath = "Data/DialogData";
        public DialogType dialogType;
        public List<Dialog> data;

        private Queue<Dialog> _currentDialogs = new Queue<Dialog>();  //현재 진행하는 대화

        //이벤트 함수
        public UnityAction<Dialog> _ToggleDialogUIEvent;

        //[Header("Listening to channels")]
        //[Header("Broadcasting on channels")]
        //public DialogueDataChannelSO _ToggleDialogUIEvent;
        #endregion

        #region Unity Event Method
#if UNITY_EDITOR
        private void OnEnable()
        {
            Load();
        }
#endif
        #endregion

        #region Save/Load Method
        [ContextMenu("Load")]
        public void Load()
        {
            TextAsset asset = ResourcesManager1.Load<TextAsset>(dataPath);
            if (asset == null || asset.text == null)
            {   
                return;
            }

            //xml
            /*using (XmlTextReader reader = new XmlTextReader(new StringReader(asset.text)))
            {
                var xs = new XmlSerializer(typeof(List<Dialog>));
                database = (List<Dialog>)xs.Deserialize(reader);
            }*/

            //json
            DialogData dialogData = JsonUtility.FromJson<DialogData> (asset.text);
            data = dialogData.data;
        }

        // 비우기
        [ContextMenu("Clear")]
        public void Clear()
        {
            this.data.Clear();
        }
        #endregion

        #region Custom Method
        //현재 대화(_currentDialogs) 초기화
        public void InitDialogue()
        {
            _currentDialogs.Clear();
        }

        //매개변수로 받은 index로 현재 대화(_currentDialogs) 셋팅하고 대화 시작하기
        public void StartDialogue(int dialogNumber)
        {
            //초기화
            InitDialogue();

            //_currentDialogs 셋팅
            foreach (var dialog in data)
            {
                if (dialog.number == dialogNumber)
                {
                    _currentDialogs.Enqueue(dialog);
                }
            }

            //UI 열기
            _ToggleDialogUIEvent?.Invoke(NextDialogue());
            //_ToggleDialogUIEvent.RaiseEvent(dialog);
        }

        //큐에서 다음 대화를 꺼내어 반환한다
        public Dialog NextDialogue()
        {
            //_currentDialogs 체크
            if (_currentDialogs.Count <= 0)
            {
                EndDialogue();
                return null;
            }

            //큐에서 현재 대화 꺼내기
            return _currentDialogs.Dequeue();
        }

        //대화 종료
        private void EndDialogue()
        {
            //대화 초기화
            InitDialogue();

            //UI 닫기
            _ToggleDialogUIEvent?.Invoke(null);
            //_ToggleDialogUIEvent.RaiseEvent(null);
        }
        #endregion
    }
}