using System;
using System.Globalization;
using System.Net;
using System.Text;
using Al_Mohaseb_API.Models;

namespace Al_Mohaseb_API.Common;

public class EmailTemplates
{
    private static EmailTemplates? _instance;

    private EmailTemplates() { }

    public static EmailTemplates GetTemplates()
    {
        if (_instance == null)
        {
            _instance = new EmailTemplates();
        }
        return _instance;
    }

    public string GenerateNewReviewAdminEmailTemplate(
    string platformName,
    string customerName,
    string? customerCompany,   // optional
    decimal rating,            // 1 - 5, e.g. 3.5
    string? comment,
    ReviewType reviewType,     // Location = 1, Service = 2
    string targetName)         // location name OR service name, depending on reviewType
    {
        if (string.IsNullOrWhiteSpace(targetName))
            throw new ArgumentException("targetName is required.", nameof(targetName));

        // Label and badge depend on the review type
        var (targetLabel, badgeText) = reviewType switch
        {
            ReviewType.Location => ("الموقع", "تقييم موقع"),
            ReviewType.Service => ("الخدمة", "تقييم خدمة"),
            _ => throw new ArgumentOutOfRangeException(nameof(reviewType), reviewType, "Invalid review type.")
        };

        // Encode all user-provided values (prevents HTML injection)
        var safePlatform = WebUtility.HtmlEncode(platformName);
        var safeName = WebUtility.HtmlEncode(customerName);
        var safeCompany = WebUtility.HtmlEncode(customerCompany?.Trim() ?? string.Empty);
        var safeTarget = WebUtility.HtmlEncode(targetName.Trim());
        var safeComment = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(comment) ? "—" : comment.Trim())
                            .Replace("\r\n", "<br>").Replace("\n", "<br>");

        // Rating
        rating = Math.Clamp(rating, 1m, 5m);
        var stars = BuildStarsHtml(rating);
        var ratingText = rating.ToString("0.#", CultureInfo.InvariantCulture);

        // Details rows (company row only if available)
        var rows = new List<(string Label, string Value)>
    {
        ("العميل", safeName)
    };
        if (!string.IsNullOrWhiteSpace(safeCompany))
            rows.Add(("الشركة", safeCompany));
        rows.Add((targetLabel, safeTarget));

        var rowsHtml = new StringBuilder();
        for (var i = 0; i < rows.Count; i++)
        {
            var border = i < rows.Count - 1 ? "border-bottom:1px solid #eee;" : "";
            rowsHtml.Append($@"
                                <tr>
                                    <td style='padding:12px 15px; background:#f9f9f9; color:#777; width:30%; {border}'>{rows[i].Label}</td>
                                    <td style='padding:12px 15px; color:#333; font-weight:bold; {border}'>{rows[i].Value}</td>
                                </tr>");
        }

        return $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>تقييم جديد</title>

    <link rel='preconnect' href='https://fonts.googleapis.com'>
    <link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>
    <link href='https://fonts.googleapis.com/css2?family=Cairo:wght@400;600;700&display=swap' rel='stylesheet'>
</head>

<body style='margin:0; padding:0; font-family:Arial, Tahoma, sans-serif; background-color:#f4f4f4; direction:rtl;'>

    <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='padding:20px 0;'>
        <tr>
            <td align='center'>

                <table width='500' cellpadding='0' cellspacing='0' dir='rtl' style='width:100%; max-width:500px; background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 10px rgba(0,0,0,0.1);'>

                    <!-- Header -->
                    <tr>
                        <td style='background:#0E5A6F; padding:20px; text-align:center; color:#ffffff; font-size:20px; font-weight:bold; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                            {safePlatform}
                        </td>
                    </tr>

                    <!-- Body -->
                    <tr>
                        <td style='padding:30px; font-family:Arial, Tahoma, sans-serif;'>

                            <h2 style='color:#333; text-align:center; margin:0 0 12px; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                                تقييم جديد
                            </h2>

                            <!-- Badge: service or location -->
                            <div style='text-align:center; margin-bottom:20px;'>
                                <span style='display:inline-block; background:#e6f1f4; color:#0E5A6F; padding:5px 16px; border-radius:20px; font-size:13px; font-weight:bold; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                                    {badgeText}
                                </span>
                            </div>

                            <!-- Rating -->
                            <div dir='ltr' style='text-align:center; margin:10px 0 4px; font-size:0; line-height:0;'>
                                {stars}
                            </div>
                            <p dir='ltr' style='text-align:center; color:#333; font-size:14px; margin:0 0 22px; font-weight:bold;'>
                                {ratingText} / 5
                            </p>

                            <!-- Details -->
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='border:1px solid #eee; border-radius:8px; border-collapse:separate; font-size:14px;'>{rowsHtml}
                            </table>

                            <!-- Comment -->
                            <p style='color:#777; font-size:13px; margin:25px 0 8px;'>التعليق:</p>
                            <div style='background:#f4f9fb; border-right:4px solid #0E5A6F; padding:15px; border-radius:6px; color:#333; font-size:14px; line-height:1.9;'>
                                {safeComment}
                            </div>

                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td style='background:#f0f0f0; padding:15px; text-align:center; font-size:12px; color:#777; font-family:Arial, Tahoma, sans-serif;'>
                            هذه رسالة تلقائية، يرجى عدم الرد عليها.<br>
                            © {DateTime.Now.Year} منصة {safePlatform}. جميع الحقوق محفوظة.
                        </td>
                    </tr>

                </table>

            </td>
        </tr>
    </table>

</body>
</html>";
    }

    /// <summary>
    /// Builds 5 stars. Each star is split into a gold left part and a gray right part,
    /// so decimals like 3.5 show as half a star (no overlapping needed).
    /// </summary>
    private static string BuildStarsHtml(decimal rating)
    {
        const int box = 30;      // px, width of one star box
        const int fontSize = 28; // px, glyph size
        var sb = new StringBuilder();

        for (var i = 0; i < 5; i++)
        {
            // fraction of this star that is filled (0 to 1)
            var fraction = Math.Clamp(rating - i, 0m, 1m);
            var fill = (int)Math.Round(fraction * box, MidpointRounding.AwayFromZero);
            var rest = box - fill;

            // Same inner box for both pieces: fixed width, glyph centered
            var inner = $"display:inline-block; width:{box}px; height:{box}px; line-height:{box}px; " +
                        $"font-size:{fontSize}px; text-align:center; font-family:Segoe UI Symbol, Arial, sans-serif;";

            // Left piece (gold): ltr, so the LEFT part of the star box is visible
            if (fill > 0)
                sb.Append($"<span style='display:inline-block; width:{fill}px; height:{box}px; overflow:hidden; vertical-align:top; direction:ltr;'>" +
                          $"<span style='{inner} color:#F5A623;'>★</span></span>");

            // Right piece (gray): rtl, so the RIGHT part of the star box is visible
            if (rest > 0)
                sb.Append($"<span style='display:inline-block; width:{rest}px; height:{box}px; overflow:hidden; vertical-align:top; direction:rtl;'>" +
                          $"<span style='{inner} color:#dddddd;'>★</span></span>");

            // Gap between stars
            if (i < 4)
                sb.Append("<span style='display:inline-block; width:4px; height:1px;'></span>");
        }

        return sb.ToString();
    }

    public string GenerateOtpEmailTemplate(string otp, string platformName)
    {
        return $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>رمز التحقق</title>

    <link rel='preconnect' href='https://fonts.googleapis.com'>
    <link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>
    <link href='https://fonts.googleapis.com/css2?family=Cairo:wght@400;600;700&display=swap' rel='stylesheet'>
</head>

<body style='margin:0; padding:0; font-family:Arial, Tahoma, sans-serif; background-color:#f4f4f4; direction:rtl;'>

    <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='padding:20px 0;'>
        <tr>
            <td align='center'>

                <table width='500' cellpadding='0' cellspacing='0' dir='rtl' style='background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 10px rgba(0,0,0,0.1);'>

                    <!-- Header (Cairo) -->
                    <tr>
                        <td style='background:#0E5A6F; padding:20px; text-align:center; color:#ffffff; font-size:20px; font-weight:bold; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                            منصة {platformName}
                        </td>
                    </tr>

                    <!-- Body -->
                    <tr>
                        <td style='padding:30px; text-align:center; font-family:Arial, Tahoma, sans-serif;'>

                            <h2 style='color:#333; font-family:Arial, Tahoma, sans-serif;'>التحقق من البريد الإلكتروني</h2>

                            <p style='color:#666; font-size:14px; line-height:1.8; font-family:Arial, Tahoma, sans-serif;'>
                                استخدم رمز التحقق أدناه لتأكيد حسابك. هذا الرمز صالح لمدة <b>5 دقائق</b>.
                            </p>

                            <!-- OTP (Cairo) -->
                            <div dir='ltr' style='margin:25px 0; font-size:28px; letter-spacing:6px; font-weight:bold; color:#0E5A6F; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                                {otp}
                            </div>

                            <p style='color:#999; font-size:12px; font-family:Arial, Tahoma, sans-serif;'>
                                إذا لم تطلب هذا الرمز، يرجى تجاهل هذه الرسالة.
                            </p>

                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td style='background:#f0f0f0; padding:15px; text-align:center; font-size:12px; color:#777; font-family:Arial, Tahoma, sans-serif;'>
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

    public string GenerateReceiptEmailTemplate(
    string platformName,
    string serviceName,
    string categoryName,
    decimal depositAmount,
    decimal remainingAmount,
    decimal totalAmount,
    string currency = "ج.م")
    {
        // Encode text values so special characters can't break the HTML
        platformName = WebUtility.HtmlEncode(platformName);
        serviceName = WebUtility.HtmlEncode(serviceName);
        categoryName = WebUtility.HtmlEncode(categoryName);
        currency = WebUtility.HtmlEncode(currency);

        // Current date & time (Latin digits, Arabic AM/PM)
        var now = DateTime.Now;
        var date = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var time = now.ToString("hh:mm", CultureInfo.InvariantCulture) + (now.Hour < 12 ? " ص" : " م");

        string Money(decimal v) => $"{v.ToString("N2", CultureInfo.InvariantCulture)} {currency}";

        return $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>إيصال دفع</title>

    <link rel='preconnect' href='https://fonts.googleapis.com'>
    <link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>
    <link href='https://fonts.googleapis.com/css2?family=Cairo:wght@400;600;700&display=swap' rel='stylesheet'>
</head>

<body style='margin:0; padding:0; font-family:Arial, Tahoma, sans-serif; background-color:#f4f4f4; direction:rtl;'>

    <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='padding:20px 10px;'>
        <tr>
            <td align='center'>

                <table cellpadding='0' cellspacing='0' dir='rtl' style='width:100%; max-width:520px; background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 10px rgba(0,0,0,0.1);'>

                    <!-- Header -->
                    <tr>
                        <td style='background:#0E5A6F; padding:20px; text-align:center; color:#ffffff; font-size:20px; font-weight:bold; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                            منصة {platformName}
                        </td>
                    </tr>

                    <!-- Title -->
                    <tr>
                        <td style='padding:30px 30px 10px 30px; text-align:center;'>
                            <div style='width:56px; height:56px; line-height:56px; margin:0 auto 12px auto; border-radius:50%; background:#e6f4ea; color:#2e7d32; font-size:30px; font-weight:bold;'>&#10003;</div>
                            <h2 style='margin:0; color:#333; font-size:22px; font-family:Cairo, Tahoma, Arial, sans-serif;'>إيصال دفع</h2>
                            <p style='margin:8px 0 0 0; color:#666; font-size:14px; line-height:1.8;'>تم استلام دفعتك بنجاح. هذه تفاصيل العملية:</p>
                        </td>
                    </tr>

                    <!-- Date & Time -->
                    <tr>
                        <td style='padding:10px 30px;'>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='background:#f7f9fa; border-radius:8px;'>
                                <tr>
                                    <td style='padding:12px 15px; font-size:13px; color:#777; text-align:right;'>التاريخ</td>
                                    <td style='padding:12px 15px; font-size:13px; color:#333; font-weight:bold; text-align:left;' dir='ltr'>{date}</td>
                                </tr>
                                <tr>
                                    <td style='padding:0 15px 12px 15px; font-size:13px; color:#777; text-align:right;'>الوقت</td>
                                    <td style='padding:0 15px 12px 15px; font-size:13px; color:#333; font-weight:bold; text-align:left;'>{time}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Service details -->
                    <tr>
                        <td style='padding:15px 30px 5px 30px;'>
                            <div style='font-size:15px; font-weight:bold; color:#0E5A6F; padding-bottom:8px; border-bottom:2px solid #0E5A6F; font-family:Cairo, Tahoma, Arial, sans-serif;'>تفاصيل الخدمة</div>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl'>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; border-bottom:1px solid #eee; text-align:right;'>التصنيف</td>
                                    <td style='padding:12px 0; font-size:14px; color:#333; font-weight:bold; border-bottom:1px solid #eee; text-align:left;'>{categoryName}</td>
                                </tr>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; text-align:right;'>الخدمة المطلوبة</td>
                                    <td style='padding:12px 0; font-size:14px; color:#333; font-weight:bold; text-align:left;'>{serviceName}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Payment summary -->
                    <tr>
                        <td style='padding:15px 30px 5px 30px;'>
                            <div style='font-size:15px; font-weight:bold; color:#0E5A6F; padding-bottom:8px; border-bottom:2px solid #0E5A6F; font-family:Cairo, Tahoma, Arial, sans-serif;'>ملخص الدفع</div>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl'>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; border-bottom:1px solid #eee; text-align:right;'>المبلغ الإجمالي</td>
                                    <td style='padding:12px 0; font-size:14px; color:#333; font-weight:bold; border-bottom:1px solid #eee; text-align:left;' dir='ltr'>{Money(totalAmount)}</td>
                                </tr>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; border-bottom:1px solid #eee; text-align:right;'>المبلغ المدفوع (العربون)</td>
                                    <td style='padding:12px 0; font-size:14px; color:#2e7d32; font-weight:bold; border-bottom:1px solid #eee; text-align:left;' dir='ltr'>{Money(depositAmount)}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Remaining amount (highlighted) -->
                    <tr>
                        <td style='padding:10px 30px 20px 30px;'>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='background:#0E5A6F; border-radius:8px;'>
                                <tr>
                                    <td style='padding:15px; font-size:15px; color:#ffffff; text-align:right; font-family:Cairo, Tahoma, Arial, sans-serif;'>المبلغ المُستكمل</td>
                                    <td style='padding:15px; font-size:18px; color:#ffffff; font-weight:bold; text-align:left; font-family:Cairo, Tahoma, Arial, sans-serif;' dir='ltr'>{Money(remainingAmount)}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Final message -->
                    <tr>
                        <td style='padding:5px 30px 30px 30px; text-align:center;'>
                            <p style='margin:0; color:#555; font-size:14px; line-height:2;'>
                                شكراً لثقتكم بمنصة {platformName}. يسعدنا خدمتكم ونتمنى لكم تجربة مميزة.
                                يرجى الاحتفاظ بهذا الإيصال للرجوع إليه عند الحاجة، ولأي استفسار لا تترددوا في التواصل معنا.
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

    public string GenerateRemainingReceiptEmailTemplate(
    string platformName,
    string serviceName,
    string categoryName,
    decimal depositAmount,
    decimal remainingAmount,
    decimal totalAmount,
    string currency = "ج.م")
    {
        // Encode text values so special characters can't break the HTML
        platformName = WebUtility.HtmlEncode(platformName);
        serviceName = WebUtility.HtmlEncode(serviceName);
        categoryName = WebUtility.HtmlEncode(categoryName);
        currency = WebUtility.HtmlEncode(currency);

        // Current date & time (Latin digits, Arabic AM/PM)
        var now = DateTime.Now;
        var date = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var time = now.ToString("hh:mm", CultureInfo.InvariantCulture) + (now.Hour < 12 ? " ص" : " م");

        string Money(decimal v) => $"{v.ToString("N2", CultureInfo.InvariantCulture)} {currency}";

        return $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>إيصال دفع</title>

    <link rel='preconnect' href='https://fonts.googleapis.com'>
    <link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>
    <link href='https://fonts.googleapis.com/css2?family=Cairo:wght@400;600;700&display=swap' rel='stylesheet'>
</head>

<body style='margin:0; padding:0; font-family:Arial, Tahoma, sans-serif; background-color:#f4f4f4; direction:rtl;'>

    <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='padding:20px 10px;'>
        <tr>
            <td align='center'>

                <table cellpadding='0' cellspacing='0' dir='rtl' style='width:100%; max-width:520px; background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 10px rgba(0,0,0,0.1);'>

                    <!-- Header -->
                    <tr>
                        <td style='background:#0E5A6F; padding:22px 20px 18px 20px; text-align:center; color:#ffffff; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                            <div style='font-size:20px; font-weight:bold;'>منصة {platformName}</div>
                            <div style='font-size:13px; margin-top:6px; color:#cfe6ec;'>إيصال سداد الدفعة النهائية</div>
                        </td>
                    </tr>

                    <!-- Paid stamp -->
                    <tr>
                        <td style='padding:28px 30px 10px 30px; text-align:center;'>
                            <table cellpadding='0' cellspacing='0' align='center' style='margin:0 auto;'>
                                <tr>
                                    <td style='border:3px solid #2e7d32; border-radius:10px; padding:8px 28px; color:#2e7d32; font-size:22px; font-weight:bold; letter-spacing:1px; font-family:Cairo, Tahoma, Arial, sans-serif;'>
                                        &#10003; مدفوع بالكامل
                                    </td>
                                </tr>
                            </table>
                            <p style='margin:14px 0 0 0; color:#666; font-size:14px; line-height:1.8;'>
                                تم استلام دفعتك الأخيرة بنجاح، وتم سداد كامل قيمة الخدمة.
                            </p>
                        </td>
                    </tr>

                    <!-- Amount paid now (hero) -->
                    <tr>
                        <td style='padding:10px 30px 5px 30px;'>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='background:#e6f4ea; border-radius:10px;'>
                                <tr>
                                    <td style='padding:18px 15px; text-align:center;'>
                                        <div style='font-size:13px; color:#2e7d32; font-family:Cairo, Tahoma, Arial, sans-serif;'>المبلغ الذي تم سداده الآن</div>
                                        <div dir='ltr' style='margin-top:6px; font-size:30px; font-weight:bold; color:#1b5e20; font-family:Cairo, Tahoma, Arial, sans-serif;'>{Money(remainingAmount)}</div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Date & Time -->
                    <tr>
                        <td style='padding:15px 30px 5px 30px;'>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl' style='background:#f7f9fa; border-radius:8px;'>
                                <tr>
                                    <td style='padding:12px 15px; font-size:13px; color:#777; text-align:right;'>تاريخ السداد</td>
                                    <td style='padding:12px 15px; font-size:13px; color:#333; font-weight:bold; text-align:left;' dir='ltr'>{date}</td>
                                </tr>
                                <tr>
                                    <td style='padding:0 15px 12px 15px; font-size:13px; color:#777; text-align:right;'>الوقت</td>
                                    <td style='padding:0 15px 12px 15px; font-size:13px; color:#333; font-weight:bold; text-align:left;'>{time}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Service details -->
                    <tr>
                        <td style='padding:15px 30px 5px 30px;'>
                            <div style='font-size:15px; font-weight:bold; color:#0E5A6F; padding-bottom:8px; border-bottom:2px solid #0E5A6F; font-family:Cairo, Tahoma, Arial, sans-serif;'>تفاصيل الخدمة</div>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl'>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; border-bottom:1px solid #eee; text-align:right;'>التصنيف</td>
                                    <td style='padding:12px 0; font-size:14px; color:#333; font-weight:bold; border-bottom:1px solid #eee; text-align:left;'>{categoryName}</td>
                                </tr>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; text-align:right;'>الخدمة المطلوبة</td>
                                    <td style='padding:12px 0; font-size:14px; color:#333; font-weight:bold; text-align:left;'>{serviceName}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Payments breakdown -->
                    <tr>
                        <td style='padding:15px 30px 5px 30px;'>
                            <div style='font-size:15px; font-weight:bold; color:#0E5A6F; padding-bottom:8px; border-bottom:2px solid #0E5A6F; font-family:Cairo, Tahoma, Arial, sans-serif;'>تفاصيل الدفعات</div>
                            <table width='100%' cellpadding='0' cellspacing='0' dir='rtl'>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; border-bottom:1px solid #eee; text-align:right;'>الدفعة الأولى (العربون)</td>
                                    <td style='padding:12px 0; font-size:14px; color:#333; font-weight:bold; border-bottom:1px solid #eee; text-align:left;' dir='ltr'>{Money(depositAmount)}</td>
                                </tr>
                                <tr>
                                    <td style='padding:12px 0; font-size:14px; color:#777; border-bottom:1px solid #eee; text-align:right;'>الدفعة الأخيرة (اليوم)</td>
                                    <td style='padding:12px 0; font-size:14px; color:#2e7d32; font-weight:bold; border-bottom:1px solid #eee; text-align:left;' dir='ltr'>{Money(remainingAmount)}</td>
                                </tr>
                                <tr>
                                    <td style='padding:14px 0 12px 0; font-size:15px; color:#0E5A6F; font-weight:bold; text-align:right; font-family:Cairo, Tahoma, Arial, sans-serif;'>إجمالي المبلغ المدفوع</td>
                                    <td style='padding:14px 0 12px 0; font-size:17px; color:#0E5A6F; font-weight:bold; text-align:left; font-family:Cairo, Tahoma, Arial, sans-serif;' dir='ltr'>{Money(totalAmount)}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!-- Final message -->
                    <tr>
                        <td style='padding:15px 30px 30px 30px; text-align:center;'>
                            <div style='border-top:1px dashed #ccc; padding-top:20px;'>
                                <p style='margin:0; color:#555; font-size:14px; line-height:2;'>
                                    شكراً لثقتكم بمنصة {platformName}. يسعدنا خدمتكم ونتمنى لكم تجربة مميزة.
                                    يرجى الاحتفاظ بهذا الإيصال للرجوع إليه عند الحاجة، ولأي استفسار لا تترددوا في التواصل معنا.
                                </p>
                            </div>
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