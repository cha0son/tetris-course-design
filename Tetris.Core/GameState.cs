namespace Tetris.Core;

public sealed class GameState
{
    public Board Board { get; }
    public Piece Current { get; set; }
    public Piece Next { get; set; }
    public int Score { get; set; }
    public int Lines { get; set; }
    public bool IsGameOver { get; set; }
    public bool IsPaused { get; set; }

    public int Level => 1 + Lines / 10;

    public string ScoreInHex => Score.ToString("X4");

    public GameState(Board board, Piece current, Piece next)
    {
        Board = board;
        Current = current;
        Next = next;
    }

    public GameState Clone()
    {
        return new GameState(Board.Clone(), Current, Next)
        {
            Score = Score,
            Lines = Lines,
            IsGameOver = IsGameOver,
            IsPaused = IsPaused
        };
    }
}
