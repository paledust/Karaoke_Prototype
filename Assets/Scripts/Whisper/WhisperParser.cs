using System.Collections.Generic;

namespace WhisperPrototype
{
    public static class WhisperParser
    {
        private const char SEPARATER = '.';
        private static readonly Dictionary<string, int> PronounceDict = new Dictionary<string, int>()
        {
            {"ah", 1},
            {"ee", 2},
            {"ii", 3},
            {"oo", 4},
            {"uu", 5},
            {"fa", 6},
            {"fe", 7},
            {"ha", 8},
            {"he", 9},
            {"ta", 10},
            {"te", 11},
            {"la", 12},
            {"le", 13},
            {"li", 14},
            {"pe", 15},
            {"pi", 16},
            {"wa", 17}
        };
        
        public static int[] ParseWhisper(string whisperPronounce)
        {
            string[] words = whisperPronounce.Split(SEPARATER);
            int[] result = new int[words.Length];

            for(int i=0; i<words.Length; i++)
            {
                var word = words[i];
                result[i] = 0;
                PronounceDict.TryGetValue(word, out result[i]);
            }

            return result;
        }
    }
}
