using System;
using System.Collections.Generic;

namespace MySample
{
    /// <summary>
    /// 대화 종류 정의
    /// </summary>
    public enum DialogType
    {
        None = -1,
        Quest,
        Shop
    }


    /// <summary>
    /// Dialog 데이터 묶음 리스트 - json 파일을 읽기위한 데이터 리스트 클래스
    /// </summary>
    [Serializable]
    public class DialogData
    {
        //json 데이터의 key name 과  List<Dialog> 변수명이 동일해야 한다
        public List<Dialog> data;           
    }

    /// <summary>
    /// 대화 속성을 관리하는 직렬화된 클래스
    /// </summary>
    [Serializable]
    public class Dialog
    {
        public int id;
        public string name;
        public int number;
        public int character;
        public string charactername;
        public string sentence;
    }
}