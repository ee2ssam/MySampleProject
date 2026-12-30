using UnityEngine;

namespace MySample
{
    /// <summary>
    /// 게임에서 사용하는 데이터들을 관리하는 클래스
    /// </summary>
    public class DataManager : MonoBehaviour
    {
        #region Variables
        private static EffectDataSO effectData = null;

        private static SoundDataSO soundData = null;
        #endregion

        #region Unity Event Method
        private void Awake()
        {
            //데이터 사전 로딩
            GetEffectData();
            GetSoundData();
        }
        #endregion

        #region Custom Method
        public static EffectDataSO GetEffectData()
        {
            if(effectData == null)
            {
                effectData = ScriptableObject.CreateInstance<EffectDataSO>();
                effectData.LoadData();
            }
            //effectData.clips

            return effectData;
        }

        public static SoundDataSO GetSoundData()
        {
            if (soundData == null)
            {
                soundData = ScriptableObject.CreateInstance<SoundDataSO>();
                soundData.LoadData();
            }

            return soundData;
        }
        #endregion
    }
}