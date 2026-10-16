using System;

namespace Al_Mohaseb_API.Common;

public class Files
{
    private static Files? _instance;
    private Files() { }
    
    public static Files GetFiles()
    {
        if (_instance == null)
        {
            _instance = new Files();
        }
        return _instance;
    }

    public async Task<byte[]> ConvertToByteArray(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return null;

        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }
}
