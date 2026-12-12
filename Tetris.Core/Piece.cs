namespace Tetris.Core;

public sealed class Piece
{
    private readonly bool[,] cells;

    public TetrominoType Type { get; }
    public int X { get; }
    public int Y { get; }
    public int Size => cells.GetLength(0);

    internal Piece(TetrominoType type, bool[,] cells, int x, int y)
    {
        Type = type;
        this.cells = cells;
        X = x;
        Y = y;
    }

    public bool IsFilled(int row, int col)
    {
        return cells[row, col];
    }

    public Piece Moved(int dx, int dy)
    {
        return new Piece(Type, cells, X + dx, Y + dy);
    }

    public Piece Rotated()
    {
        int size = cells.GetLength(0);
        bool[,] rotated = new bool[size, size];

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                rotated[col, size - 1 - row] = cells[row, col];
            }
        }

        return new Piece(Type, rotated, X, Y);
    }

    public IEnumerable<(int Row, int Col)> OccupiedCells()
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                if (cells[row, col])
                {
                    yield return (Y + row, X + col);
                }
            }
        }
    }
}
