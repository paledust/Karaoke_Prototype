using System;

namespace WhisperPrototype
{
    public static class PlayerWhisperingEvent
    {
        public static event Action<AudioAnalysis.AudioAnalyzer> E_OnPlayerStartWhispering;
        public static void Call_OnPlayerStartWhispering(AudioAnalysis.AudioAnalyzer analyzer)=>E_OnPlayerStartWhispering?.Invoke(analyzer);
        public static event Action E_OnPlayerStopWhispering;
        public static void Call_OnPlayerStopWhispering()=>E_OnPlayerStopWhispering?.Invoke();
        public static event Action<WhisperData_SO> E_OnPlayerHearingNewWhisper;
        public static void Call_OnPlayerHearingNewWhisper(WhisperData_SO whisper) => E_OnPlayerHearingNewWhisper?.Invoke(whisper);
        public static event Action<WhisperData_SO> E_OnPlayerLearnedNewWhisper;
        public static void Call_OnPlayerLearnedNewWhisper(WhisperData_SO whisper) => E_OnPlayerLearnedNewWhisper?.Invoke(whisper);
        public static event Action<WhisperData_SO> E_OnPlayerEndLeanredNewWhisper;
        public static void Call_OnPlayerEndLeanredNewWhisper(WhisperData_SO whisper) => E_OnPlayerEndLeanredNewWhisper?.Invoke(whisper);
        public static event Action<int> E_OnPlayerUseWhisperAtIndex;
        public static void Call_OnPlayerUseWhisperAtIndex(int index) => E_OnPlayerUseWhisperAtIndex?.Invoke(index);
        public static event Action E_OnPlayerBeginListen;
        public static void Call_OnPlayerBeginListen() => E_OnPlayerBeginListen?.Invoke();
        public static event Action E_OnPlayerStopListen;
        public static void Call_OnPlayerStopListen() => E_OnPlayerStopListen?.Invoke();
        public static event Action<bool> E_OnWhisperDetected;
        public static void Call_OnWhisperDetected(bool isDetected) => E_OnWhisperDetected?.Invoke(isDetected);
    }
}