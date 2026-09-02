using System.IO.Compression;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace SmallSafe.Secure.Dictionary;

public class WordDictionary(ILogger<WordDictionary> logger) : IWordDictionary
{
    private const string DictionaryResourcePath = "SmallSafe.Secure.Dictionary.allwords_wordset.txt.gz";

    private List<string> _words = [];

    public ICollection<string> Words => _words;

    public async Task<int> LoadAsync()
    {
        List<string> dictWords = new(100_000);
        logger.LogDebug("Using dictionary resource {DictionaryResourcePath}", DictionaryResourcePath);

        await using var resourceStream = typeof(WordDictionary).GetTypeInfo().Assembly.GetManifestResourceStream(DictionaryResourcePath) ?? throw new InvalidOperationException($"Cannot load word dictionary resource {DictionaryResourcePath}");
        await using GZipStream inputGZipStream = new(resourceStream, CompressionMode.Decompress);
        using StreamReader dictStream = new(inputGZipStream);

        string? line;
        while ((line = await dictStream.ReadLineAsync()) != null)
            dictWords.Add(line);

        _words = dictWords;
        logger.LogInformation("Successfully loaded dictionary {Dict}. Word count: {Count}", DictionaryResourcePath, _words.Count);
        return _words.Count;
    }
}