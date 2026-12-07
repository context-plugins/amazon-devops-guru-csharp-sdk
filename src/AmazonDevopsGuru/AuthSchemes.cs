using AmazonDevopsGuru.Core;
using AmazonDevopsGuru.Core.Authentication;
using AmazonDevopsGuru.Core.Authentication.ApiKey;

namespace AmazonDevopsGuru;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDevopsGuruClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DEVOPS_GURU_SIGV4"));
    }
}
