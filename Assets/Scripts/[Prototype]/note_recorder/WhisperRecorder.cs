using System;
using System.Collections.Generic;
using UnityEngine;
using WhisperPrototype;

namespace WhisperPrototype
{
    public class NoteRecorderWhisper : NoteRecorder
    {
        [SerializeField] private WhisperHandler whisperHandler;
        public event Action<WhisperWordData_SO> OnNoteMatchingWhisper;
        protected override void ConsumeNotes(List<int> notes)
        {
            var whisper = whisperHandler.DecodeWhisperFromNote(notes.ToArray());
            if(whisper != null)
            {
                whisperHandler.TryCastWhisper(whisper);
                OnNoteMatchingWhisper?.Invoke(whisper);
            }
        }
    }
}
