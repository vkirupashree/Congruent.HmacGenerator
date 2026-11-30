
using System.Text;
using System.Security.Cryptography;

namespace Congruent.HmacGenerator.Services;

public sealed class HmacGeneratorService
{
    private readonly ApiClientSecretProvider _secretProvider;
    private readonly CanonicalRequestBuilder _canonicalBuilder;
    private readonly HmacSigningService _signingService;

    public HmacGeneratorService(
        ApiClientSecretProvider secretProvider,
        CanonicalRequestBuilder canonicalBuilder,
        HmacSigningService signingService)
    {
        _secretProvider = secretProvider;
        _canonicalBuilder = canonicalBuilder;
        _signingService = signingService;
    }

    public HmacGeneratorResponse Generate(
        string clientId,
        string method,
        string path,
        byte[] bodyBytes)
    {
        var secret = _secretProvider.GetSecret(clientId);

        var timestamp = DateTimeOffset.UtcNow.ToString("O");
        var nonce = Guid.NewGuid().ToString();
        var idempotencyKey = Guid.NewGuid().ToString();
        var correlationId = Guid.NewGuid().ToString();

        var canonicalRequest = _canonicalBuilder.Build(
            method,
            path,
            timestamp,
            nonce,
            bodyBytes);

        var signature = _signingService.Sign(
            canonicalRequest,
            secret);

        return new HmacGeneratorResponse
        {
            ClientId = clientId,
            Timestamp = timestamp,
            Nonce = nonce,
            Signature = signature,
            IdempotencyKey = idempotencyKey,
            CorrelationId = correlationId,
            CanonicalRequest = canonicalRequest
        };
    }
}

public sealed class HmacGeneratorResponse
{
    public string ClientId { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string Nonce { get; set; } = string.Empty;
    public string Signature { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string CanonicalRequest { get; set; } = string.Empty;
}
