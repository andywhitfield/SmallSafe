using Microsoft.Extensions.Logging;
using Moq;
using SmallSafe.Secure.Dictionary;

namespace SmallSafe.Secure.Test;

[TestClass]
public class RandomPasswordGeneratorTest
{
    [TestMethod]
    public async Task GeneratePasswordsWithExpectedLengths()
    {
        WordDictionary dict = new(Mock.Of<ILogger<WordDictionary>>());
        await dict.LoadAsync();
        RandomPasswordGenerator randomPasswordGenerator = new(dict);

        randomPasswordGenerator.MaximumLength = 0;
        randomPasswordGenerator.MinimumLength = 12;
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.IsGreaterThanOrEqualTo(12, password.Length);


        randomPasswordGenerator.MinimumLength = 24;
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.IsGreaterThanOrEqualTo(24, password.Length);


        randomPasswordGenerator.MinimumLength = 10;
        randomPasswordGenerator.MaximumLength = 15;
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.IsInRange(10, 15, password.Length);

        randomPasswordGenerator.MinimumLength = 20;
        randomPasswordGenerator.MaximumLength = 30;
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.IsInRange(20, 30, password.Length);
    }

    [TestMethod]
    public async Task GeneratePasswordsWithAllowedValues()
    {
        WordDictionary dict = new(Mock.Of<ILogger<WordDictionary>>());
        await dict.LoadAsync();
        RandomPasswordGenerator randomPasswordGenerator = new(dict);

        randomPasswordGenerator.AllowNumbers = false;
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.DoesNotContain(c => char.IsDigit(c), password, $"Password contains number! ${password}");

        randomPasswordGenerator.AllowNumbers = true;
        randomPasswordGenerator.AllowPunctuation = false;
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.IsTrue(password.All(c => char.IsLetterOrDigit(c)), $"Password contains punctunation! ${password}");
    }

    [TestMethod]
    public async Task GeneratePasswordsWithoutSpaces()
    {
        WordDictionary dict = new(Mock.Of<ILogger<WordDictionary>>());
        await dict.LoadAsync();
        RandomPasswordGenerator randomPasswordGenerator = new(dict) { MinimumLength = 30 };
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.Contains(" ", password, $"Password does not contain a space! ${password}");

        randomPasswordGenerator.AllowSpaces = false;
        foreach (var password in GeneratePasswords(randomPasswordGenerator))
            Assert.DoesNotContain(" ", password, $"Password contains a space! ${password}");
    }

    private static IEnumerable<string> GeneratePasswords(RandomPasswordGenerator generator) =>
        Enumerable.Range(1, 100).Select(_ => generator.Generate());
}