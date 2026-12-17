namespace Services.Utilities;

public static class UrlUtilities
{
    /// <summary>
    /// Combine a base URL and a relative URL path, correctly handling path separators.
    /// The base URL must be an absolute URL.
    /// </summary>
    /// <param name="baseUrl">The base URL.</param>
    /// <param name="relativeUrl">The relative path.</param>
    /// <param name="addTrailingSlash">Whether to add a trailing slash to the returned URL.</param>
    /// <returns>The combined URL.</returns>
    public static Uri UrlCombine(string baseUrl, string? relativeUrl, bool addTrailingSlash = false) =>
        UrlCombine(new Uri(Guard.NotNullOrWhiteSpace(baseUrl)), relativeUrl, addTrailingSlash);

    /// <summary>
    /// Combine a base URL and a relative URL path, correctly handling path separators.
    /// The base URL must be an absolute URL.
    /// </summary>
    /// <param name="baseUrl">The base URL.</param>
    /// <param name="relativeUrl">The relative path.</param>
    /// <param name="addTrailingSlash">Whether to add a trailing slash to the returned URL.</param>
    /// <returns>The combined URL.</returns>
    private static Uri UrlCombine(Uri baseUrl, string? relativeUrl, bool addTrailingSlash = false)
    {
        Guard.NotNull(baseUrl);
        if (!baseUrl.IsAbsoluteUri) throw new ArgumentOutOfRangeException(nameof(baseUrl));

        if (string.IsNullOrEmpty(relativeUrl)) return baseUrl;

        const char separator = '/';
        return new Uri(baseUrl.ToString().TrimEnd(separator)
                       + separator
                       + relativeUrl.Trim(separator)
                       + (addTrailingSlash ? separator : ""));
    }
}
