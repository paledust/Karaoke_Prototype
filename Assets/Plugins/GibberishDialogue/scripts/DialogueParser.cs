using UnityEngine;

namespace DialogueDemo
{
    public class Dialogue
    {
        public string speakerID;
        public string content;
        public Dialogue(string id, string speakingContent)
        {
            speakerID = id;
            content = speakingContent;
        }
    }
    public static class DialogueParser
    {
        private const char SEPARATER = ':';
        public static Dialogue[] ParseDialogue(TextAsset dialogueText)
        {
            Dialogue[] result = null;
            string content = dialogueText.text;
            content = content.Replace("\r", string.Empty);
            string[] lines = content.Split('\n', System.StringSplitOptions.RemoveEmptyEntries);

            if(lines != null && lines.Length > 0)
            {
                result = new Dialogue[lines.Length];
                for(int i=0; i<result.Length; i++)
                {
                    string[] kv = lines[i].Split(SEPARATER);
                    result[i] = new Dialogue(kv[0], kv[1]);
                }
            }

            return result;
        }
    }
}
