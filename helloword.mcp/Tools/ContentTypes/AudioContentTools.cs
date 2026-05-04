using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Audio content örneği: PCM ses verisi WAV formatında döner.
/// AudioContentBlock.FromBytes() ham ses baytlarını MIME tipi ile sarar.
/// </summary>
internal class AudioContentTools
{
    [McpServerTool]
    [Description("440 Hz sinüs sesi (La notası, 1 saniyelik) WAV formatında döner.")]
    public static AudioContentBlock GetSineWave()
    {
        const int sampleRate = 8000;  // 8 kHz mono
        const double frequency = 440; // Hz - La notası
        const int durationMs = 1000;  // 1 saniye
        const double amplitude = 0.5;

        int sampleCount = sampleRate * durationMs / 1000;
        byte[] wavBytes = BuildWav(sampleRate, sampleCount, frequency, amplitude);

        return AudioContentBlock.FromBytes(wavBytes, "audio/wav");
    }

    [McpServerTool]
    [Description("Belirtilen frekans ve sürede sinüs ses dalgası üretir.")]
    public static AudioContentBlock GetCustomTone(
        [Description("Frekans (Hz), örn. 440 = La, 523 = Do")] int frequencyHz = 440,
        [Description("Süre (milisaniye), örn. 500 = yarım saniye")] int durationMs = 500)
    {
        const int sampleRate = 8000;
        int safeFreq = Math.Clamp(frequencyHz, 20, 4000);
        int safeDuration = Math.Clamp(durationMs, 100, 5000);

        int sampleCount = sampleRate * safeDuration / 1000;
        byte[] wavBytes = BuildWav(sampleRate, sampleCount, safeFreq, 0.4);

        return AudioContentBlock.FromBytes(wavBytes, "audio/wav");
    }

    /// <summary>
    /// 8-bit mono PCM WAV dosyası üretir (WAV başlığı + PCM ses verisi).
    /// </summary>
    private static byte[] BuildWav(int sampleRate, int sampleCount, double frequency, double amplitude)
    {
        // Her örnek 1 bayt (8-bit unsigned PCM, 0-255 arası, 128 = sessizlik)
        byte[] pcm = new byte[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            double t = (double)i / sampleRate;
            double sample = amplitude * Math.Sin(2 * Math.PI * frequency * t);
            pcm[i] = (byte)(128 + (int)(sample * 127));
        }

        // WAV dosyası: RIFF başlığı (44 bayt) + PCM verisi
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);

        int dataSize = pcm.Length;
        int chunkSize = 36 + dataSize;

        w.Write(new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
        w.Write(chunkSize);                 // toplam dosya boyutu - 8
        w.Write(new byte[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });

        // fmt alt-chunk
        w.Write(new byte[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
        w.Write(16);          // fmt chunk boyutu
        w.Write((short)1);    // PCM = 1
        w.Write((short)1);    // mono
        w.Write(sampleRate);  // örnek hızı
        w.Write(sampleRate);  // bayt hızı (sampleRate * 1 kanal * 1 bayt/örnek)
        w.Write((short)1);    // blok hizalama
        w.Write((short)8);    // bit başına örnek

        // data alt-chunk
        w.Write(new byte[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
        w.Write(dataSize);
        w.Write(pcm);

        return ms.ToArray();
    }
}
