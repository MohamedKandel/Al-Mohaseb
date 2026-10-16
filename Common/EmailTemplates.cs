using System;

namespace Al_Mohaseb_API.Common;

public class EmailTemplates
{
    private static EmailTemplates? _instance;

    private EmailTemplates(){}

    public static EmailTemplates GetTemplates()
    {
        if(_instance == null)
        {
            _instance = new EmailTemplates();
        }
        return _instance;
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
}