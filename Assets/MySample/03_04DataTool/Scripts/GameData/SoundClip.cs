using System.Collections.Generic;
using UnityEngine;
using System;

namespace MySample
{
    /// <summary>
    /// SoundClip 데이터 묶음 리스트
    /// </summary>
    [Serializable]
    public class SoundData
    {
        public List<SoundClip> data;
    }


    /// <summary>
    /// 사운드 클립 속성 관리하는 클래스
    /// 속성 : 사운드 아이디, 이름, 타입, 오디오 클립 어쎗 이름, 오디오 클립 어쎗 경로
    /// 속성 : 볼륨, 피치, 루프, 3D사운드, 최소거리, 최대거리
    /// 기능 : 오디오 클립 어쎗 로딩, 어쎗 해제, 오디오 클립 가져오기
    /// </summary>
    [Serializable]
    public class SoundClip
    {
        #region Variables
        private AudioClip audioClip = null;     //오디오 클립 어쎗 경로 있는 오디오 클립

        public int Id;
        public string Name;
        public SoundType Type;
        public string ClipPath;      //오디오 클립 저장 경로
        public string ClipName;      //오디오 클립 이름

        public bool isLoop;
        public float volume;
        public float pitch;
        public float spatialBlend;
        public float minDistance;
        public float maxDistance;
        #endregion

        #region Constructor
        public SoundClip()
        {
            isLoop = false;
            volume = 1f;
            pitch = 1f;
            spatialBlend = 0f;
            minDistance = 1f;
            maxDistance = 500f;
        }

        public SoundClip(string clipPath, string clipName)
        {
            this.ClipPath = clipPath;
            this.ClipName = clipName;

            isLoop = false;
            volume = 1f;
            pitch = 1f;
            spatialBlend = 0f;
            minDistance = 1f;
            maxDistance = 500f;
        }
        #endregion

        #region Custom Method
        //프리팹 어쎗 경로 있는 프리팹 어쎗 가져오기
        public void PreLoad()
        {
            //어쎗 경로
            var clipFullPath = ClipPath + ClipName;
            //경로가 있고 아직 effectPrefab을 로딩하지 않았으면
            if (clipFullPath != string.Empty && audioClip == null)
            {
                audioClip = Resources.Load<AudioClip>(clipFullPath);
            }
        }

        //프리팹 어쎗 해제
        public void ReleaseClip()
        {
            if (audioClip != null)
            {
                audioClip = null;
            }
        }

        //오디오 클립 가져오기
        public AudioClip GetAudioClip()
        {
            //audioClip 체크해서 null 이면 리소드 로드
            if (this.audioClip == null)
            {
                PreLoad();
            }

            return audioClip;
        }

        //오디오 셋팅값 설정하기
        public void ApplyTo(AudioSource audioSource)
        {
            audioSource.loop = this.isLoop;
            audioSource.volume = this.volume;
            audioSource.pitch = this.pitch;
            audioSource.spatialBlend = this.spatialBlend;
            audioSource.minDistance = this.minDistance;
            audioSource.maxDistance = this.maxDistance;
        }
        #endregion
    }
}