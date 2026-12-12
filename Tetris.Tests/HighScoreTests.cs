using Tetris.Core;
using Xunit;

namespace Tetris.Tests;

public class HighScoreTests
{
    private static string TempFile()
    {
        return Path.Combine(Path.GetTempPath(), "tetris-" + Guid.NewGuid().ToString("N") + ".xml");
    }

    [Fact]
    public void Load_ReturnsDefault_WhenFileIsMissing()
    {
        XmlHighScoreRepository repository = new(TempFile());

        HighScore score = repository.Load();

        Assert.Equal(0, score.Score);
    }

    [Fact]
    public void SaveAndLoad_RoundTripsTheScore()
    {
        string path = TempFile();
        XmlHighScoreRepository repository = new(path);

        bool saved = repository.TrySave(new HighScore { Score = 1234, Player = "Tester" }, out string error);
        HighScore loaded = repository.Load();

        Assert.True(saved, error);
        Assert.Equal(1234, loaded.Score);
        Assert.Equal("Tester", loaded.Player);

        File.Delete(path);
    }

    [Fact]
    public void Load_ReturnsDefault_WhenFileIsCorrupted()
    {
        string path = TempFile();
        File.WriteAllText(path, "this is not xml <<<");

        XmlHighScoreRepository repository = new(path);
        HighScore score = repository.Load();

        Assert.Equal(0, score.Score);
        Assert.True(File.Exists(path + ".broken"));

        File.Delete(path);
        File.Delete(path + ".broken");
    }

    [Fact]
    public void TrySave_ReportsFailure_WhenPathIsInvalid()
    {
        XmlHighScoreRepository repository = new(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "sub", "score\u0000.xml"));

        bool saved = repository.TrySave(new HighScore { Score = 10 }, out string error);

        Assert.False(saved);
        Assert.False(string.IsNullOrEmpty(error));
    }
}
