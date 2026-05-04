using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.IO.Compression;
using System.Text;

/// <summary>
/// Image content örneği: Base64 kodlanmış görsel veri, MIME tipi ile birlikte döner.
/// ImageContentBlock.FromBytes() PNG/JPEG gibi ham baytları sarar.
/// </summary>
internal class ImageContentTools
{
    [McpServerTool]
    [Description("Küçük kırmızı bir piksel içeren minimal PNG görselini döner.")]
    public static ImageContentBlock GetSampleImage()
    {
        // 1x1 kırmızı piksel PNG - geçerli minimal bir PNG dosyası
        byte[] minimalRedPng =
        [
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, // PNG imzası
            0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52, // IHDR chunk uzunluk + "IHDR"
            0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, // genişlik: 1, yükseklik: 1
            0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53, // bit derinliği, renk tipi
            0xDE, 0x00, 0x00, 0x00, 0x0C, 0x49, 0x44, 0x41, // IDAT chunk
            0x54, 0x08, 0xD7, 0x63, 0xF8, 0xCF, 0xC0, 0x00, // sıkıştırılmış piksel verisi (kırmızı)
            0x00, 0x00, 0x02, 0x00, 0x01, 0xE2, 0x21, 0xBC, // CRC
            0x33, 0x00, 0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, // IEND chunk
            0x44, 0xAE, 0x42, 0x60, 0x82                    // IEND CRC
        ];

        return ImageContentBlock.FromBytes(minimalRedPng, "image/png");
    }

    [McpServerTool]
    [Description("İstenilen renk için saf renk bir PNG döner: 'red', 'green' veya 'blue' yazın.")]
    public static ImageContentBlock GetColoredImage(
        [Description("Renk seçimi: 'red', 'green' veya 'blue'")] string color = "red")
    {
        // Her renk için ayrı minimal PNG baytları üretilir
        // Gerçek uygulamada System.Drawing veya ImageSharp kullanılır
        byte[] pngBytes = color.ToLowerInvariant() switch
        {
            "green" => GenerateMinimalPng(0x00, 0x80, 0x00), // yeşil
            "blue"  => GenerateMinimalPng(0x00, 0x00, 0xFF), // mavi
            _       => GenerateMinimalPng(0xFF, 0x00, 0x00)  // varsayılan kırmızı
        };

        return ImageContentBlock.FromBytes(pngBytes, "image/png");
    }

    /// <summary>
    /// 1x1 piksel PNG oluşturur (verilen R, G, B değerleriyle).
    /// Üretim kodunda gerçek görsel işleme kütüphanesi kullanınız.
    /// </summary>
    private static byte[] GenerateMinimalPng(byte r, byte g, byte b)
    {
        // 1x1 RGB PNG yapısı: imza + IHDR + IDAT (sıkıştırılmış tek piksel) + IEND
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        // PNG imzası
        writer.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });

        // IHDR: 1x1, 8-bit RGB
        WriteChunk(writer, "IHDR", [
            0x00, 0x00, 0x00, 0x01, // genişlik
            0x00, 0x00, 0x00, 0x01, // yükseklik
            0x08, 0x02,             // bit derinliği=8, renk tipi=RGB
            0x00, 0x00, 0x00        // sıkıştırma, filtre, tarama yöntemi
        ]);

        // Ham piksel verisi: filtre baytı + RGB
        byte[] rawPixel = [0x00, r, g, b];
        byte[] compressed = Compress(rawPixel);
        WriteChunk(writer, "IDAT", compressed);

        // IEND
        WriteChunk(writer, "IEND", []);

        return ms.ToArray();
    }

    private static byte[] Compress(byte[] data)
    {
        using var output = new MemoryStream();
        using (var deflate = new ZLibStream(output, CompressionLevel.Fastest))
            deflate.Write(data, 0, data.Length);
        return output.ToArray();
    }

    private static void WriteChunk(BinaryWriter w, string type, byte[] data)
    {
        // Uzunluk (big-endian)
        uint len = (uint)data.Length;
        w.Write((byte)(len >> 24)); w.Write((byte)(len >> 16));
        w.Write((byte)(len >> 8));  w.Write((byte)len);

        byte[] typeBytes = Encoding.ASCII.GetBytes(type);
        w.Write(typeBytes);
        w.Write(data);

        // CRC32
        uint crc = Crc32(typeBytes, data);
        w.Write((byte)(crc >> 24)); w.Write((byte)(crc >> 16));
        w.Write((byte)(crc >> 8));  w.Write((byte)crc);
    }

    private static uint Crc32(byte[] type, byte[] data)
    {
        uint crc = 0xFFFFFFFF;
        foreach (byte b in type)  crc = UpdateCrc(crc, b);
        foreach (byte b in data)  crc = UpdateCrc(crc, b);
        return crc ^ 0xFFFFFFFF;
    }

    private static uint UpdateCrc(uint crc, byte b)
    {
        crc ^= b;
        for (int i = 0; i < 8; i++)
            crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
        return crc;
    }

    [McpServerTool]
    [Description("Projedeki picture.jpg dosyasını okuyarak ImageContentBlock olarak döner.")]
    public static ImageContentBlock GetPictureFromFile()
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "picture.jpg");

        if (!File.Exists(filePath))
            throw new FileNotFoundException("picture.jpg bulunamadı.", "picture.jpg");

        byte[] imageBytes = File.ReadAllBytes(filePath);
        return ImageContentBlock.FromBytes(imageBytes, "image/jpeg");
    }
}
