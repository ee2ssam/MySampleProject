using UnityEngine;

namespace MySample
{
    /// <summary>
    /// 이펙트 데이터 활용 예제 클래스
    /// </summary>
    public class EffectDataTest : MonoBehaviour
    {
        [Header("Broadcasting on channels")]
        public EffectEventChannelSO _EffectOneShotEvent;

        private void Start()
        {
            PlayEffect();
        }

        public void PlayEffect()
        {
            Vector3 position = new Vector3(0, 0, 0);
            //EffectManager.Instance.EffectOneShot(EffectList.SpereEffect, position);
            _EffectOneShotEvent.RaiseEvent(EffectList.SpereEffect, position);
        }

    }
}