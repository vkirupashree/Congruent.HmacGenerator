
using System.Security.Cryptography;
using System.Text;

namespace Congruent.HmacGenerator.Services;

public sealed class CanonicalRequestBuilder
{
    public string Build(
    string method,
    string path,
    string timestamp,
    string nonce,
    byte[] bodyBytes)
    {
        // Hash the exact bytes received from the browser.
        var bodyHashBytes = SHA256.HashData(bodyBytes);

        var bodyHash = Convert.ToHexString(bodyHashBytes)
            .ToLowerInvariant();

        Console.WriteLine($"HMAC Body Bytes: {bodyBytes.Length}");
        Console.WriteLine($"HMAC Body Hash: {bodyHash}");

        return string.Join("\n",
            method.ToUpperInvariant(),
            path,
            timestamp,
            nonce,
            bodyHash);
    }
}
