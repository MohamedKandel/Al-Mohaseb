using System;
using System.Buffers.Text;
using System.Security.Cryptography;
using Encryptor;

namespace Al_Mohaseb_API.Common;

public class Utils
{
    private static Utils? _instance;

    private Utils()
    {
    }

    public static Utils Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new Utils();
            }

            return _instance;
        }
    }

    
    public string GenerateId()
    {
        Span<byte> bytes = stackalloc byte[15];
        RandomNumberGenerator.Fill(bytes);

        long ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        bytes[0] = (byte)(ts >> 40);
        bytes[1] = (byte)(ts >> 32);
        bytes[2] = (byte)(ts >> 24);
        bytes[3] = (byte)(ts >> 16);
        bytes[4] = (byte)(ts >> 8);
        bytes[5] = (byte)ts;

        return Base64Url.EncodeToString(bytes); // 6 bytes time + 9 bytes random
    }

    
}