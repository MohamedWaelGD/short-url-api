using System.Security.Cryptography;
using ShortUrl.Application.Abstractions;

namespace ShortUrl.Infrastructure.Services;

public sealed class ShortCodeGenerator : IShortCodeGenerator
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    public string Generate()
    {
        var length = RandomNumberGenerator.GetInt32(6, 9);
        Span<char> buffer = stackalloc char[length];

        for (var index = 0; index < buffer.Length; index++)
        {
            buffer[index] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }

        return new string(buffer);
    }
}
