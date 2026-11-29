using System.Text;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>Tanınan metni ve zaman damgalı kayıtları .txt dosyasına yazar.</summary>
public static class TranscriptFileWriter
{
    public static void Save(string path, string text, IEnumerable<TranscriptEntry> entries)
    {
        using var writer = new StreamWriter(path, append: false, new UTF8Encoding(true));

        writer.WriteLine("SpeechApp - Konuşma Tanıma Sonucu");
        writer.WriteLine($"Kayıt zamanı: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine();
        writer.WriteLine("METİN");
        writer.WriteLine(text.Trim());
        writer.WriteLine();
        writer.WriteLine("ZAMAN DAMGALI KAYITLAR");

        foreach (TranscriptEntry entry in entries)
        {
            writer.WriteLine(entry);
        }
    }
}