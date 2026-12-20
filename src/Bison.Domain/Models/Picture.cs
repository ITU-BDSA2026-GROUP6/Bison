namespace Bison.Domain.Models;

/// <summary>A picture attached to an observation. 
/// The image is stored as bytes in the database.</summary>
public class Picture
{
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47];

    public int pictureId { get; set; }
    public byte[] Data { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
    /// <summary>Name of the Creative Commons license the uploader chose, or null.</summary>
    public string? License { get; set; }

    /// <summary>Returns the content type from the first bytes of the file (JPEG or PNG), or null if it is neither.</summary>
    public static string? DetectContentType(byte[] data)
    {
        if (data.Take(Jpeg.Length).SequenceEqual(Jpeg))
        {
            return ("image/jpeg");
        }
        return data.Take(Png.Length).SequenceEqual(Png) ? "image/png" : null;
    }
    /// <summary>The licenses an uploader can choose, each with a link to its text.</summary>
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