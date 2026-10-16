using System;
using System.Buffers.Text;
using System.Security.Cryptography;
using Encryptor;

namespace Al_Mohaseb_API.Utils;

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

    public string GenerateOtpEmailTemplate(string otp, string platformName)
    {
        return $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <title>رمز التحقق</title>
</head>

<body style='margin:0; padding:0; font-family:Tahoma, Arial, sans-serif; background-color:#f4f4f4; direction:rtl;'>

    <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='padding:20px 0;'>
        <tr>
            <td align='center'>

                <table width='500' cellpadding='0' cellspacing='0' dir='rtl' style='background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 10px rgba(0,0,0,0.1);'>

                    <!-- Header -->
                    <tr>
                        <td style='background:#0E5A6F; padding:20px; text-align:center; color:#ffffff; font-size:20px; font-weight:bold;'>
                            منصة {platformName}
                        </td>
                    </tr>

                    <!-- Body -->
                    <tr>
                        <td style='padding:30px; text-align:center;'>

                            <h2 style='color:#333;'>التحقق من البريد الإلكتروني</h2>

                            <p style='color:#666; font-size:14px; line-height:1.8;'>
                                استخدم رمز التحقق أدناه لتأكيد حسابك. هذا الرمز صالح لمدة <b>5 دقائق</b>.
                            </p>

                            <div dir='ltr' style='margin:25px 0; font-size:28px; letter-spacing:6px; font-weight:bold; color:#0E5A6F;'>
                                {otp}
                            </div>

                            <p style='color:#999; font-size:12px;'>
                                إذا لم تطلب هذا الرمز، يرجى تجاهل هذه الرسالة.
                            </p>

                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td style='background:#f0f0f0; padding:15px; text-align:center; font-size:12px; color:#777;'>
                            © {DateTime.Now.Year} منصة {platformName}. جميع الحقوق محفوظة.
                        </td>
                    </tr>

                </table>

            </td>
        </tr>
    </table>

</body>
</html>";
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

    private void SetupCipher(out Encryption cipher)
    {
        var key = Environment.GetEnvironmentVariable("APP_ENC_KEY")
          ?? throw new InvalidOperationException("APP_ENC_KEY is not set.");

        cipher = Encryption.FromBase64Key(key);
    }

    public string Encrypt(string plainText, string purpose)
    {
        SetupCipher(out var cipher);

        return cipher.Encrypt(plainText, purpose);
    }

    public string Decrypt(string encryptedText, string purpose)
    {
        SetupCipher(out var cipher);

        return cipher.Decrypt(encryptedText, purpose);
    }
}