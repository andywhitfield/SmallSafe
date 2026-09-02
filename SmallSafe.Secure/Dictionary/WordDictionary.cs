using System.IO.Compression;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace SmallSafe.Secure.Dictionary;

public class WordDictionary(ILogger<WordDictionary> logger) : IWordDictionary
{
    private const string BaseResourcePath = "SmallSafe.Secure.Dictionary.";

    private List<string> _words = [];

    public ICollection<string> Words => _words;

    public async Task<int> LoadAsync()
    {
        List<string> dictWords = new(100_000);
        var dict = BaseResourcePath + "allwords_wordset.txt.gz";
        logger.LogDebug("Using dictionary resource {Dict}", dict);

        await using var resourceStream = typeof(WordDictionary).GetTypeInfo().Assembly.GetManifestResourceStream(dict) ?? throw new InvalidOperationException($"Cannot load word dictionary resource {dict}");
        await using GZipStream inputGZipStream = new(resourceStream, CompressionMode.Decompress);
        using StreamReader dictStream = new(inputGZipStream);

        string? line;
        while ((line = await dictStream.ReadLineAsync()) != null)
            dictWords.Add(line);

        _words = dictWords;
        logger.LogInformation("Successfully loaded dictionary {Dict}. Word count: {Count}", dict, _words.Count);
        return _words.Count;
    }
}