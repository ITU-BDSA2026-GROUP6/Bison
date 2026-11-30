namespace Bison.Domain.Models;

public class Picture
{
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47];

    public int pictureId { get; set; }
    public byte[] Data { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
    public string? License { get; set; }

    public static string? DetectContentType(byte[] data)
    {
        if (data.Take(Jpeg.Length).SequenceEqual(Jpeg))
        {
            return ("image/jpeg");
        }
        return data.Take(Png.Length).SequenceEqual(Png) ? "image/png" : null;
    }
    public static readonly IReadOnlyDictionary <string, string > Licenses = new Dictionary<string, string>
    {
        ["CC BY 4.0"] = "https://creativecommons.org/licenses/by/4.0/",
        ["CC BY-SA 4.0"] = "https://creativecommons.org/licenses/by-sa/4.0/",
        ["CC BY-NC 4.0"] = "https://creativecommons.org/licenses/by-nc/4.0/",
        ["CC BY-NC-SA 4.0"] = "https://creativecommons.org/licenses/by-nc-sa/4.0/",
        ["CC BY-ND 4.0"] = "https://creativecommons.org/licenses/by-nd/4.0/",
        ["CC BY-NC-ND 4.0"] = "https://creativecommons.org/licenses/by-nc-nd/4.0/",
    };
}