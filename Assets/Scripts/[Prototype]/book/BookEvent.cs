using System;
using UnityEngine;

namespace WhisperPrototype.Book
{
    public static class BookEvent
    {
        public static event Action<int[]> E_OnBookRecordDone;
        public static void Call_OnBookRecordDone(int[] recordNote) => E_OnBookRecordDone?.Invoke(recordNote);
    }
}
