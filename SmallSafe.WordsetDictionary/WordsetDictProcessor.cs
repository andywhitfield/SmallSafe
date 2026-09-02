using System.IO.Compression;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace SmallSafe.WordsetDictionary;

public class WordsetDictProcessor(ILogger<WordsetDictProcessor> logger)
{
    public async Task ProcessDictionaryFileAsync(string? sourceFilename, string? targetFilename)
    {
        FileInfo sourceFile = new(sourceFilename ?? Path.Combine(Environment.CurrentDirectory, "SmallSafe.WordsetDictionary", "allwords_wordset.json.gz"));
        if (!sourceFile.Exists)
        {
            logger.LogError("Source file {SourceFilename} does not exist. Provide an absolute path to a valid source file.", sourceFilename);
            return;
        }
        FileInfo targetFile = new(targetFilename ?? Path.Combine(Environment.CurrentDirectory, "SmallSafe.Secure", "Dictionary", "allwords_wordset.txt.gz"));
        if (targetFile.Exists)
        {
            logger.LogWarning("Target file {TargetFilename} already exists. Overwrite this file [N]? ", targetFile.FullName);
            var overwrite = Console.ReadLine() ?? "";
            if (!string.Equals(overwrite.Trim(), "Y", StringComparison.InvariantCultureIgnoreCase))
                return;
        }

        await using var sourceFileStream = sourceFile.OpenRead();
        await using GZipStream inputGZipStream = new(sourceFileStream, CompressionMode.Decompress);
        var allWords = await JsonSerializer.DeserializeAsync<Dictionary<string, object>>(inputGZipStream) ?? [];
        logger.LogInformation("Read {Count} words, writing to {Target}", allWords.Count, targetFile.Name);

        await using var targetFileStream = targetFile.OpenWrite();
        await using GZipStream outputGZipStream = new(targetFileStream, CompressionMode.Compress);
        await using StreamWriter outputWriter = new(outputGZipStream);
        int wordCount = 0;
        foreach (var word in allWords.Keys.Where(w => !w.Contains(' ')))
        {
            await outputWriter.WriteLineAsync(word);
            wordCount++;
        }

        logger.LogInformation("Dictionary file [{TargetFile}] created with {WordCount} entries", targetFile.FullName, wordCount);
    }
}