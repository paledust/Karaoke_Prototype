using System.Collections.Generic;
using UnityEngine;

namespace WhisperPrototype
{
    [CreateAssetMenu(fileName = "all_whispers", menuName = "Whisper_Word/WhisperDataCollection_SO")]
    public class WhisperDataCollection_SO : DataCollection<WhisperData_SO>
    {
        private Dictionary<string, WhisperData_SO> dictWhisper;
        void OnEnable()
        {
            dictWhisper = new Dictionary<string, WhisperData_SO>();
            foreach(var whisper in DataList)
                dictWhisper.TryAdd(whisper.GetKey(), whisper);
        }
        public override WhisperData_SO GetDataByKey(string key) => dictWhisper[key];
    }
}
