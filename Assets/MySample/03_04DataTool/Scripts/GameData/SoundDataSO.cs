using UnityEngine;
using System.Collections.Generic;
using System.IO;
using MySample;

namespace MySample
{
    /// <summary>
    /// 사운드 클립 리스트를 관리하는 ScriptableObject
    /// BaseData 상속받아 BaseData의 속성과 기능을 상속
    /// 속성 : 사운드 클립 리스트
    /// 기능 : 사운드 클립 데이터 파일(xml, json)로 저장, 로드
    /// </summary>
    [CreateAssetMenu(fileName = "New SoundData", menuName = "Data/Sound Data")]
    public class SoundDataSO : BaseData
    {
        #region Variables
        //툴에서 사용하는 사운드 데이터 리스트
        public List<SoundClip> data;

        //파일 (xml, json)
        //Asset 폴더 이하 경로
        public const string dataPath_Asset = "/MySample/DataTool/Resources/Data/";
        //리소스 폴더 이하 경로 + 파일 이름 - Resources.Load 경로
        public const string dataPath = "Data/SoundData";
        //리소스 파일 이름, 확장자
        public const string fileName = "SoundData.json";
        #endregion

        #region Controctor
        public SoundDataSO() { }
        #endregion

        #region Custom Method
        //이펙트 데이터 파일(xml)로 저장
        public void SaveData()
        {
            //저장 경로
            //xml
            /*xmlFilePath = Application.dataPath + dataDirectory;
            Debug.Log($"xmlFilePath: {xmlFilePath}");

            using (XmlTextWriter xml = new XmlTextWriter(xmlFilePath + xmlFileName, System.Text.Encoding.Unicode))
            {
                //직렬화 
                var xs = new XmlSerializer(typeof(List<SoundClip>));
                //데이터 클립 리스트의 아이디와 이름 셋팅
                int length = GetDataCount();
                for (int i = 0; i < length; i++)
                {
                    data[i].Id = i;
                    data[i].Name = this.names[i];
                }
                //저장
                xs.Serialize(xml, data);
            }*/

            //json            
            int length = this.names.Count;
            for (int i = 0; i < length; i++)
            {
                data[i].Id = i;
                data[i].Name = this.names[i];
            }
            SoundData database = new SoundData();
            database.data = data;

            string jsonOutput = JsonUtility.ToJson(database, true);
            // 파일 생성 및 저장
            string jsonPath = Application.dataPath + dataPath_Asset + fileName;
            File.WriteAllText(jsonPath, jsonOutput);
        }

        //이펙트 데이터 파일(xml) 로드
        [ContextMenu("Load")]
        public void LoadData()
        {
            //데이터 파일(xml) 가져오기
            TextAsset asset = ResourcesManager.Load<TextAsset>(dataPath);

            //데이터 파일 체크
            if (asset == null || asset.text == null)
            {
                //데이터가 없을때 무조건 새로운 데이터 하나 추가
                AddData("NewSound");
                return;
            }

            //xml
            /*
            using (XmlTextReader reader = new XmlTextReader(new StringReader(asset.text)))
            {
                //직렬화
                var xs = new XmlSerializer(typeof(List<SoundClip>));
                data = (List<SoundClip>)xs.Deserialize(reader);

                //읽어들인 내용을 이름 목록에 셋팅
                int length = data.Count;
                this.names = new List<string>();
                for (int i = 0; i < length; i++)
                {
                    this.names.Add(data[i].Name);
                }
            }
            */

            //json
            SoundData database = JsonUtility.FromJson<SoundData>(asset.text);
            data = database.data;

            int length = data.Count;
            this.names = new List<string>();
            for (int i = 0; i < length; i++)
            {
                this.names.Add(data[i].Name);
            }
        }

        //새로운 데이터 추가하기
        public override int AddData(string newName)
        {
            //데이터 파일 체크
            if (this.names == null)
            {
                this.names = new List<string>() { newName };
                this.data = new List<SoundClip>() { new SoundClip() };
            }
            else
            {
                this.names.Add(newName);                //데이터 이름 리스트에 새로운 이름 추가
                data.Add(new SoundClip());      //데이터 클립 리스트에 새로운 클립 추가
            }

            return GetDataCount();
        }

        //데이터 제거하기
        public override void RemoveData(int index)
        {
            this.names.Remove(names[index]);
            //마지막 이름을 제거하면
            if (this.names.Count == 0)
            {
                this.names = null;
            }

            this.data.Remove(data[index]);
            //마지막 클립 데이터를 제거하면
            if (this.data.Count == 0)
            {
                this.data = null;
            }
        }

        //지정된 인덱스의 데이터 복사하기
        public override void CopyData(int index)
        {
            //names[index] 을 복사
            this.names.Add(names[index]);
            //sounddata[index]를 복사
            data.Add(GetCopy(index));
        }

        //sounddata[index]의 속성을 복사한 sounddata 반환
        public SoundClip GetCopy(int index)
        {
            //index 체크
            if (index < 0 || index >= this.data.Count)
            {
                return null;
            }

            SoundClip original = this.data[index];
            SoundClip newClip = new SoundClip();
            newClip.Name = original.Name;
            newClip.Type = original.Type;
            newClip.ClipPath = original.ClipPath;
            newClip.ClipName = original.ClipName;

            //추가된 속성도 복사
            newClip.isLoop = original.isLoop;
            newClip.volume = original.volume;
            newClip.pitch = original.pitch;
            newClip.spatialBlend = original.spatialBlend;
            newClip.minDistance = original.minDistance;
            newClip.maxDistance = original.maxDistance;

            return newClip;
        }

        //데이터 클리어
        public void ClearData()
        {
            foreach (var clip in data)
            {
                //해제
                clip.ReleaseClip();
            }
            this.data = null;

            this.names = null;
        }

        //지정된 인덱스의 클립 가져오기
        public SoundClip GetSoundClip(int index)
        {
            //index 체크
            if (index < 0 || index >= data.Count)
            {
                return null;
            }

            //로드하기
            this.data[index].PreLoad();
            return this.data[index];
        }
        #endregion
    }
}