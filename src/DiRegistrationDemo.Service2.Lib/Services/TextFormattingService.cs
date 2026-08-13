using DiRegistrationDemo.Service2.Lib.Abstractions;

namespace DiRegistrationDemo.Service2.Lib.Services;

/// <summary>
/// Default implementation of <see cref="ITextFormattingService"/>.
/// Stateless apart from its <see cref="InstanceId"/>, and safe for concurrent use.
/// </summary>
public sealed class TextFormattingService : ITextFormattingService
{
    /// <inheritdoc />
    public Guid InstanceId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public string Reverse(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        char[] characters = input.ToCharArray();
        Array.Reverse(characters);
        return new string(characters);
    }

    /// <inheritdoc />
    public int CountWords(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
