using System.Runtime.InteropServices;
using AudioAnalysis;
using UnityEngine;
using WhisperPrototype;
using WhisperPrototype.Book;

public class VoiceDebugger : MonoBehaviour
{
    [SerializeField] private AudioAnalyzer audioAnalyzer;
    [SerializeField] private BookWhisperRecorder whisperRecorder;
    [SerializeField] private bool showGUI;

    [Header("Draw Line")]
    [SerializeField] private Material mat;
    
    [DllImport("AudioPluginDemo")]
    private static extern float PitchDetectorGetFreq(int index);
    [DllImport("AudioPluginDemo")]
    private static extern int PitchDetectorDebug(float[] data);

    private GUIStyle debugStyle;
    private float[] history = new float[1000];
    private float[] debug = new float[65536];

    void Awake()
    {
        debugStyle = new GUIStyle();
        debugStyle.fontSize = 36;
        debugStyle.normal.textColor = Color.red;
    }

    void OnGUI()
    {
        if(!showGUI)
            return;
        var notes = whisperRecorder.GetNotes();
        if(notes!=null)
        {
            string noteKeys = "";
            for(int i=0; i<notes.Count; i++)
            {
                noteKeys += notes[i] + " ";
            }
            GUILayout.Label("Note: " + noteKeys, debugStyle);
        }
        GUILayout.Label("Freq: " + audioAnalyzer.m_freq.ToString() + "Hz", debugStyle);
        GUILayout.Label("Note: " + audioAnalyzer.m_note, debugStyle);
        GUILayout.Label("Volume Level: " + audioAnalyzer.m_volumeLevel.ToString(), debugStyle);
        GUILayout.Label("Smooth Pitch Index :" + audioAnalyzer.m_smoothRawPitch.ToString(), debugStyle);
        GUILayout.Label("Note Index :" + audioAnalyzer.m_noteIndex.ToString(), debugStyle);
    }
    Vector3 Plot(float[] data, int num, float x0, float y0, float w, float h, Color col, float thr)
    {
        GL.Begin(GL.LINES);
        GL.Color(col);
        float xs = w / num, ys = h;
        float px = 0, py = 0;
        for (int n = 1; n < num; n++)
        {
            float nx = x0 + n * xs, ny = y0 + data[n] * ys;
            if (n > 1 && data[n] > thr && data[n - 1] > thr)
            {
                GL.Vertex3(px, py, 0);
                GL.Vertex3(nx, ny, 0);
            }
            px = nx;
            py = ny;
        }
        GL.End();
        return new Vector3(x0 + w, py, 0);
    }
    void OnRenderObject()
    {
        mat.SetPass(0);

        GL.Begin(GL.LINES);
        GL.Color(Color.green);
        GL.Vertex3(-5, 0, 0);
        GL.Vertex3(5, 0, 0);
        GL.End();

        for (int n = 1; n < history.Length; n++)
            history[n - 1] = history[n];
        history[history.Length - 1] = PitchDetectorGetFreq(0);
        transform.position = Plot(history, history.Length, -45.0f, 0.0f, 50.0f, 0.01f, Color.white, 0.1f);
        int num = PitchDetectorDebug(debug);
        Plot(debug, num, -5.0f, 1.0f, 10.0f, 0.0002f, Color.red, 0.1f);
    }
}
