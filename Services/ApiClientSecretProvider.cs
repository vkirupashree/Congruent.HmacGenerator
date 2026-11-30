
namespace Congruent.HmacGenerator.Services;

public sealed class ApiClientSecretProvider
{
    private readonly IConfiguration _configuration;

    public ApiClientSecretProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GetSecret(string clientId)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentException("Client ID is required.");
        }

        var secret = _configuration[
            $"ApiClients:{clientId}:HmacSecret"];

        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                $"No HMAC secret configured for client '{clientId}'.");
        }

        return secret;
    }
}
