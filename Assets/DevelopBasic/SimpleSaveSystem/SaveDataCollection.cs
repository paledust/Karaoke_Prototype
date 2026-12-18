using System;
using System.Collections.Generic;

namespace SimpleSaveSystem
{
    [Serializable]
    public class GlobalSaveData
    {
        public string currentScene = string.Empty;
        public int MaxLevelIndex = 0;
    }
    [Serializable]
    public class SettingSaveData{}

    [Serializable]
    public class SaveData
    {
        public List<WhisperSaveData> learnedWhispers = new List<WhisperSaveData>();
    }
    [Serializable]
    public class WhisperSaveData
    {
        public string whisperKey;
        public int[] whisperNotes;

        public WhisperSaveData(string whisperKey, int[] whisperNotes)
        {
            this.whisperKey = whisperKey;
            this.whisperNotes = whisperNotes;
        }
    }
}