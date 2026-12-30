using UnityEngine;

namespace MySample
{
    //게임 사용하는 Enum 정의

    /// <summary>
    /// 이펙트 종류 정의
    /// </summary>
    public enum EffectType
    {
        None = -1,
        NORMAL,
    }

    /// <summary>
    /// 사운드 종류 정의
    /// </summary>
    public enum SoundType
    {
        None = -1,
        MUSIC,          //배경음
        SFX,            //효과음
        VOICE,          //음성
    }
}
