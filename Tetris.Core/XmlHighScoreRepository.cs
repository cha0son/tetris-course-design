using System.Xml.Serialization;

namespace Tetris.Core;

[XmlRoot("HighScore")]
public sealed class HighScore
{
    public int Score { get; set; }
    public string Player { get; set; } = "Player";
    public DateTime AchievedAt { get; set; } = DateTime.Now;
}

public sealed class XmlHighScoreRepository
{
    private readonly XmlSerializer serializer = new(typeof(HighScore));

    public string FilePath { get; }

    public XmlHighScoreRepository(string filePath)
    {
        FilePath = filePath;
    }

    public HighScore Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return new HighScore();
            }

            using FileStream stream = File.OpenRead(FilePath);
            HighScore loaded = (HighScore)serializer.Deserialize(stream);

            return loaded ?? new HighScore();
        }
        catch (Exception exception) when (exception is IOException
                                          or UnauthorizedAccessException
                                          or InvalidOperationException)
        {
            BackupBrokenFile();
            return new HighScore();
        }
    }

    public bool TrySave(HighScore score, out string error)
    {
        error = string.Empty;

        try
        {
            string directory = Path.GetDirectoryName(FilePath) ?? ".";

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string temporary = FilePath + ".tmp";

            using (FileStream stream = File.Create(temporary))
            {
                serializer.Serialize(stream, score);
            }

            File.Move(temporary, FilePath, true);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            error = "存档目录不可写";
            return false;
        }
        catch (IOException)
        {
            error = "存档文件被占用或写入失败";
            return false;
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException)
        {
            error = "存档路径非法";
            return false;
        }
    }

    private void BackupBrokenFile()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                File.Copy(FilePath, FilePath + ".broken", true);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
