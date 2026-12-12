namespace Tetris.Core;

public sealed class GameEngine
{
    private static readonly int[] WallKickOffsets = { 0, -1, 1, -2, 2 };

    private readonly TetrominoBag bag;

    public GameState State { get; private set; }

    public GameEngine(int seed)
    {
        bag = new TetrominoBag(seed);
        Reset();
    }

    public GameEngine() : this(Environment.TickCount)
    {
    }

    public int GravityIntervalMs => Math.Max(80, 700 - (State.Level - 1) * 60);

    public void Reset()
    {
        Board board = new Board();
        Piece first = Tetromino.Create(bag.Next(), Board.Width / 2 - 2, 0);
        Piece second = Tetromino.Create(bag.Next(), Board.Width / 2 - 2, 0);

        State = new GameState(board, first, second);
    }

    public bool MoveLeft()
    {
        return TryMove(-1, 0);
    }

    public bool MoveRight()
    {
        return TryMove(1, 0);
    }

    public bool SoftDrop()
    {
        return TryMove(0, 1);
    }

    public bool TryMove(int dx, int dy)
    {
        if (State.IsGameOver || State.IsPaused)
        {
            return false;
        }

        Piece moved = State.Current.Moved(dx, dy);

        if (!State.Board.CanPlace(moved))
        {
            return false;
        }

        State.Current = moved;
        return true;
    }

    public bool Rotate()
    {
        if (State.IsGameOver || State.IsPaused)
        {
            return false;
        }

        Piece rotated = State.Current.Rotated();

        foreach (int offset in WallKickOffsets)
        {
            Piece candidate = rotated.Moved(offset, 0);

            if (State.Board.CanPlace(candidate))
            {
                State.Current = candidate;
                return true;
            }
        }

        return false;
    }

    public int HardDrop()
    {
        if (State.IsGameOver || State.IsPaused)
        {
            return 0;
        }

        int dropped = 0;

        while (TryMove(0, 1))
        {
            dropped++;
        }

        LockCurrent();
        return dropped;
    }

    public void Tick()
    {
        if (State.IsGameOver || State.IsPaused)
        {
            return;
        }

        if (!TryMove(0, 1))
        {
            LockCurrent();
        }
    }

    public void TogglePause()
    {
        if (!State.IsGameOver)
        {
            State.IsPaused = !State.IsPaused;
        }
    }

    private void LockCurrent()
    {
        State.Board.Lock(State.Current);

        int cleared = State.Board.ClearFullLines();

        if (cleared > 0)
        {
            State.Score += 100 * cleared;
            State.Lines += cleared;
        }

        State.Current = State.Next;
        State.Next = Tetromino.Create(bag.Next(), Board.Width / 2 - 2, 0);

        if (!State.Board.CanPlace(State.Current))
        {
            State.IsGameOver = true;
        }
    }

}
