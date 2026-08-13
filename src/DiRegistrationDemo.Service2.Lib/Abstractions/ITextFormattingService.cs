namespace DiRegistrationDemo.Service2.Lib.Abstractions;

/// <summary>
/// A simple text-manipulation domain service. Intended to be registered with a
/// <b>transient</b> lifetime: every resolution yields a new instance.
/// </summary>
public interface ITextFormattingService
{
    /// <summary>
    /// Gets the unique identifier assigned to this instance at construction.
    /// Consumers can compare identifiers across resolutions to confirm the
    /// transient lifetime is honored by the container.
    /// </summary>
    Guid InstanceId { get; }

    /// <summary>Returns <paramref name="input"/> with its characters in reverse order (ordinal).</summary>
    /// <param name="input">The text to reverse.</param>
    /// <returns>The reversed text.</returns>
    string Reverse(string input);

    /// <summary>Counts the whitespace-separated words in <paramref name="input"/>.</summary>
    /// <param name="input">The text to inspect.</param>
    /// <returns>The number of words found.</returns>
    int CountWords(string input);
}
