using System;
using UnityEngine;

[Serializable]
public class Question
{
    [TextArea]
    public string questionText;

    public string[] options;   // isi pilihan jawaban (3–5)
    public int correctIndex;   // index jawaban benar
}
