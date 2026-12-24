using System.Collections.Generic;

namespace WhisperPrototype
{
    public static class WhisperParser
    {
        private const char SEPARATER = '.';
        public static string[] ParseWhisper(string whisperPronounce)
        {
            string[] words = whisperPronounce.Split(SEPARATER);
            return words;
        }
    }
}
