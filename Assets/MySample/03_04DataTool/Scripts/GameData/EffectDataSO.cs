using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace MySample
{
    /// <summary>
    /// 이펙트 데이터 리스트를 관리하는 ScriptableObject
    /// BaseData 상속받아 BaseData의 속성과 기능을 상속
    /// 속성 : 이펙트 데이터 리스트
    /// 기능 : 데이터 저장하기, 불러오기 
    /// </summary>
    [CreateAssetMenu(fileName = "New EffectData", menuName = "Data/Effect Data")]
    public class EffectDataSO : BaseData
    {
        #region Variables
        //툴에서 사용하는 이펙트 데이터 리스트
        public List<EffectClip> data;

        //파일 (xml, json)
        //Asset 폴더 이하 경로
        public const string dataPath_Asset = "/MySample/DataTool/Resources/Data/";
        //리소스 폴더 이하 경로 + 파일 이름 - Resources.Load 경로
        public const string dataPath = "Data/EffectData";
        //리소스 파일 이름, 확장자
        public const string fileName = "EffectData.json";
        #endregion

        /*#region Unity Event Method
#if UNITY_EDITOR
        private void OnEnable()
        {
            LoadData();
        }
#endif
        #endregion*/

        //생성자
        public EffectDataSO() { }

        //데이터(이펙트 데이터 리스트) 저장하기 
        public void SaveData()
        {
            //json
            //툴 이름 목록 리스트를 읽어서 클립리스트에 있는 이름에 저장
            int length = GetDataCount();
            for (int i = 0; i < length; i++)
            {
                data[i].id = i;
                data[i].name = names[i];
            }

            //파일에 저장할 데이터 준비
            EffectData database = new EffectData();
            database.data = data;
            //저장할 데이터를 json 타입의 텍스트로 변경
            string jsonOutput = JsonUtility.ToJson(database, true);
            
            //파일 저장
            string filePath = Application.dataPath + dataPath_Asset + fileName;
            File.WriteAllText(filePath, jsonOutput);
        }

        //데이터(이펙트 데이터 리스트) 불러오기
        [ContextMenu("Load")]
        public void LoadData()
        {
            TextAsset asset = ResourcesManager.Load<TextAsset>(dataPath);
            if(asset == null || asset.text == null)
            {
                //새로운 빈데이터를 하나 추가
                AddData("New Effect");
                return;
            }

            //json
            EffectData database = JsonUtility.FromJson<EffectData>(asset.text);
            data = database.data;

            //클립리스트에 있는 이름을 읽어서 툴 이름 목록 리스트에 저장
            int length = data.Count;
            names = new List<string>();
            for (int i = 0; i < length; i++)
            {
                names.Add(data[i].name);
            }
        }

        //데이터 추가하기 - 추가 후 데이터 목록 갯수 반환
        public override int AddData(string newName)
        {
            //데이터가 하나도 없을때
            if(names == null)
            {
                //리스트 새로 생성하고 데이터 추가
                names = new List<string>() { newName };
                data = new List<EffectClip>() { new EffectClip() };
            }
            else
            {
                names.Add(newName); //이름 목록에 새로운 이름 추가
                data.Add(new EffectClip());    //이펙트 데이터 리스트 추가
            }

            return GetDataCount();
        }

        //데이터 복사하기
        public override void CopyData(int index)
        {
            names.Add(names[index]);    //이름 목록에 선택한 목록 이름 추가
            data.Add(CopyClip(index)); //선택한 이펙트 데이터를 리스트 추가
        }

        //데이터 제거하기
        public override void RemoveData(int index)
        {
            //이름 목록에 선택한 목록 이름 제거
            names.Remove(names[index]); 
            if (names.Count == 0)
                names = null;

            //선택한 이펙트 데이터를 리스트 제거
            data.Remove(data[index]);
            if(data.Count == 0)
            {
                data = null;
            }
        }

        //매개변수로 들어온 데이터를 복사해서 반환하기
        public EffectClip CopyClip(int index)
        {
            //인덱스 체크
            if(index < 0 || index >= data.Count)
                return null;

            EffectClip originClip = data[index];

            EffectClip newClip = new EffectClip();            
            newClip.effectType = originClip.effectType;
            newClip.effectPath = originClip.effectPath;
            newClip.effectName = originClip.effectName;
            return newClip;
        }

        //매개변수로 들어온 데이터를 반환하기
        public EffectClip GetClip(int index)
        {
            //인덱스 체크
            if (index < 0 || index >= data.Count)
                return null;

            //프리팹 로드
            data[index].PreLoad();

            return data[index];
        }

        //모드 데이터 해제
        public void ClearData()
        {
            foreach(EffectClip clip in data)
            {
                //클립의 프리팹 해제
                clip.Release();
            }
            data = null;
            names = null;
        }
    }
}