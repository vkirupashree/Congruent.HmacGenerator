
using System.Security.Cryptography;
using System.Text;

namespace Congruent.HmacGenerator.Services;

public sealed class HmacSigningService
{
    public string Sign(string canonicalRequest, string secret)
    {
        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new ArgumentException("HMAC secret is required.");
        }

        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var messageBytes = Encoding.UTF8.GetBytes(canonicalRequest);

        using var hmac = new HMACSHA256(keyBytes);

        var signatureBytes = hmac.ComputeHash(messageBytes);

        return Convert.ToBase64String(signatureBytes);
    }
}
