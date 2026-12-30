using UnityEngine;

namespace MySample
{
    /// <summary>
    /// 이펙트 데이터를 가져다가 이펙트 플레이 시킨다
    /// </summary>
    public class EffectManager : MonoBehaviour // Singleton<EffectManager>
    {

        #region Variables
        public EffectDataSO effectDataSo;

        [Header("Listening to channels")]
        public EffectEventChannelSO _EffectOneShotEvent;
        #endregion

        #region Unity Event Method
        private void OnEnable()
        {
            _EffectOneShotEvent.OnEffectPlayRequested += EffectOneShot;
        }

        private void OnDisable()
        {
            _EffectOneShotEvent.OnEffectPlayRequested -= EffectOneShot;
        }
        #endregion

        #region Custom Method
        //이펙트 데이터를 가져다가 이펙트 플레이 시킨다
        public GameObject EffectOneShot(EffectList effectList, Vector3 position)
        {
            EffectClip clip = effectDataSo.GetClip((int)effectList);
            GameObject effectGo = clip.InstantiateEffect(position);
            effectGo.SetActive(true);
            //Destroy(effectGo, clip.lifetime);

            return effectGo;
        }
        #endregion
    }
}