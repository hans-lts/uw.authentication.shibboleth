using Microsoft.AspNetCore.Authentication;

namespace UW.AspNetCore.Authentication;

/// <summary>
/// Default values for Shibboleth authentication middleware
/// </summary>
public static class ShibbolethDefaults
{
    /// <summary>
    /// Default value for <see cref="AuthenticationScheme.Name"/>.
    /// </summary>
    public const string AuthenticationScheme = "Shibboleth";

    /// <summary>
    /// Default value for <see cref="AuthenticationScheme.DisplayName"/>.
    /// </summary>
    public const string DisplayName = "Shibboleth";

    /// <summary>
    /// Default value for <see cref="AuthenticationSchemeOptions.ClaimsIssuer"/>.
    /// </summary>
    public const string Issuer = "Shibboleth";

    /// <summary>
    /// Value in the IIS server variables or Apache headers indicating that a Shibboleth session is present
    /// </summary>
    public const string ShibIndexName = "Shib-Session-ID";
}
