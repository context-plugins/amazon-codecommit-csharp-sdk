using AmazonCodecommit.Core;
using AmazonCodecommit.Core.Authentication;
using AmazonCodecommit.Core.Authentication.ApiKey;

namespace AmazonCodecommit;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCodecommitClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CODECOMMIT_SIGV4"));
    }
}
