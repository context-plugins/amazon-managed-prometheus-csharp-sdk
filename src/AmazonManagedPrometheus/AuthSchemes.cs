using AmazonManagedPrometheus.Core;
using AmazonManagedPrometheus.Core.Authentication;
using AmazonManagedPrometheus.Core.Authentication.ApiKey;

namespace AmazonManagedPrometheus;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonManagedPrometheusClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_MANAGED_PROMETHEUS_SIGV4"));
    }
}
