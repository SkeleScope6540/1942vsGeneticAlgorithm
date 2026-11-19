using System;
using System.IO;
using System.Text;
using UnityEngine;

public class GeneticOutputLogger : IDisposable
{
    private StreamWriter writer;
    public string FilePath { get; private set; }

    public GeneticOutputLogger(string folderPath, string baseFileName = "output", string extension = ".txt")
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        int version = 1;
        string candidatePath;
        do
        {
            candidatePath = Path.Combine(folderPath, $"{baseFileName}{version}{extension}");
            version++;
        }
        while (File.Exists(candidatePath));

        FilePath = candidatePath;

        writer = new StreamWriter(FilePath, append: false, Encoding.UTF8)
        {
            AutoFlush = true
        };

        Debug.Log($"[OutputLogger] Output creato in: {FilePath}");
    }

    public void WriteLine(string text)
    {
        writer?.WriteLine(text);
    }

    public void Dispose()
    {
        if (writer != null)
        {
            writer.Flush();
            writer.Close();
            writer.Dispose();
            writer = null;
        }
    }
}