using System;
using System.Security.Cryptography;
using System.Text;
using Encryptor;

namespace Al_Mohaseb_API.Common;

public class FileValidationException : Exception
{
    public FileValidationException(string message) : base(message) { }
}

public class FileStorage
{
    private const long MaxBytes = 5 * 1024 * 1024;           // 5 MB per file
    public const int LinkMinutes = 10;                        // signed URL lifetime
    private const string SecretPurpose = "FileLinks:Secret";  // associated data for decrypting the secret

    // Allowed extensions and their real file headers (magic bytes)
    private static readonly Dictionary<string, byte[]> Signatures = new()
    {
        [".jpg"]  = new byte[] { 0xFF, 0xD8, 0xFF },
        [".jpeg"] = new byte[] { 0xFF, 0xD8, 0xFF },
        [".png"]  = new byte[] { 0x89, 0x50, 0x4E, 0x47 },
        [".pdf"]  = new byte[] { 0x25, 0x50, 0x44, 0x46 },
    };

    private readonly string _root;
    private readonly byte[] _key;   // HMAC key used to sign URLs

    public FileStorage(IWebHostEnvironment env, IConfiguration config)
    {
        // Outside wwwroot, so files are never served directly
        _root = Path.GetFullPath(Path.Combine(env.ContentRootPath, "Uploads"));
        Directory.CreateDirectory(_root);

        // Both values come from environment variables: FileLinks__Key and FileLinks__Secret
        var cipherKey = config["FileLinks:Key"];
        var encrypted = config["FileLinks:Secret"];

        if (string.IsNullOrWhiteSpace(cipherKey) || string.IsNullOrWhiteSpace(encrypted))
            throw new InvalidOperationException("FileLinks:Key and FileLinks:Secret must both be set");

        string secret;
        try
        {
            using var cipher = Encryption.FromBase64Key(cipherKey);
            secret = cipher.Decrypt(encrypted, SecretPurpose);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException or ArgumentException)
        {
            throw new InvalidOperationException(
                "FileLinks:Secret could not be decrypted. Check that Key and Secret match.", ex);
        }

        if (secret.Length < 32)
            throw new InvalidOperationException("FileLinks secret must be at least 32 characters");

        _key = Encoding.UTF8.GetBytes(secret);
    }

    // =====================================================
    // SAVE
    // =====================================================

    /// <summary>
    /// Validates and saves the file under a random GUID name.
    /// Returns the relative path (e.g. "2026/12/3f9a...c1.jpg") to store in the database.
    /// </summary>
    public async Task<string> SaveAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new FileValidationException("الملف فارغ");

        if (file.Length > MaxBytes)
            throw new FileValidationException("حجم الملف أكبر من 5 ميجا");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Signatures.TryGetValue(ext, out var signature))
            throw new FileValidationException("نوع الملف غير مسموح (jpg, png, pdf فقط)");

        // Check the real file header, not only the extension
        using (var stream = file.OpenReadStream())
        {
            var header = new byte[signature.Length];
            var read = await stream.ReadAsync(header, 0, header.Length);
            if (read < signature.Length || !header.SequenceEqual(signature))
                throw new FileValidationException("محتوى الملف لا يطابق امتداده");
        }

        var relative = Path.Combine(
            DateTime.UtcNow.ToString("yyyy"),
            DateTime.UtcNow.ToString("MM"),
            $"{Guid.NewGuid():N}{ext}");

        var full = Path.Combine(_root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);

        await using var fs = new FileStream(full, FileMode.CreateNew);
        await file.CopyToAsync(fs);

        return relative.Replace('\\', '/');
    }

    /// <summary>Best-effort delete, used when replacing a file or rolling back a failed save.</summary>
    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return;
        try
        {
            var full = GetFullPath(relativePath);
            if (File.Exists(full)) File.Delete(full);
        }
        catch
        {
            // ignore: a leftover file is better than failing the request
        }
    }

    // =====================================================
    // URL
    // =====================================================

    /// <summary>
    /// Creates a signed URL that expires after LinkMinutes.
    /// Pass downloadName so downloads are saved with the original file name.
    /// </summary>
    public string CreateUrl(string baseUrl, string relativePath, string? downloadName = null)
    {
        var exp = DateTimeOffset.UtcNow.AddMinutes(LinkMinutes).ToUnixTimeSeconds();
        var sig = Sign(relativePath, exp, downloadName);

        var url = $"{baseUrl.TrimEnd('/')}/api/files" +
                  $"?path={Uri.EscapeDataString(relativePath)}&exp={exp}&sig={sig}";

        if (!string.IsNullOrEmpty(downloadName))
            url += $"&name={Uri.EscapeDataString(downloadName)}";

        return url;
    }

    /// <summary>Checks that the URL was issued by this server and has not expired.</summary>
    public bool ValidateUrl(string path, long exp, string? name, string sig)
    {
        if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(sig)) return false;
        if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > exp) return false;

        var expected = Encoding.UTF8.GetBytes(Sign(path, exp, name));
        var actual = Encoding.UTF8.GetBytes(sig);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    // =====================================================
    // READ
    // =====================================================

    /// <summary>Resolves a relative path to a full path and blocks ../ attacks.</summary>
    public string GetFullPath(string relativePath)
    {
        var full = Path.GetFullPath(Path.Combine(_root, relativePath));

        // The separator makes sure "Uploads2" can't pass as being inside "Uploads"
        var rootWithSeparator = _root.EndsWith(Path.DirectorySeparatorChar)
            ? _root
            : _root + Path.DirectorySeparatorChar;

        if (!full.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
            throw new FileValidationException("مسار غير صالح");

        return full;
    }

    // =====================================================
    // PRIVATE
    // =====================================================

    private string Sign(string path, long exp, string? name)
    {
        using var hmac = new HMACSHA256(_key);
        var data = Encoding.UTF8.GetBytes($"{path}|{exp}|{name}");
        return Convert.ToHexString(hmac.ComputeHash(data));
    }
}