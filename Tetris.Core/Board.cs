namespace Tetris.Core;

public sealed class Board
{
    public const int Width = 12;
    public const int Height = 16;

    private readonly TetrominoType?[,] cells;

    public Board()
    {
        cells = new TetrominoType?[Height, Width];
    }

    private Board(TetrominoType?[,] cells)
    {
        this.cells = cells;
    }

    public TetrominoType? this[int row, int col]
    {
        get { return cells[row, col]; }
    }

    public void Set(int row, int col, TetrominoType? type)
    {
        if (row >= 0 && row < Height && col >= 0 && col < Width)
        {
            cells[row, col] = type;
        }
    }

    public bool IsEmpty(int row, int col)
    {
        return row >= 0 && row < Height && col >= 0 && col < Width && cells[row, col] is null;
    }

    public bool CanPlace(Piece piece)
    {
        foreach ((int row, int col) in piece.OccupiedCells())
        {
            if (row >= Height || col < 0 || col >= Width || row < 0)
            {
                return false;
            }

            if (cells[row, col] is not null)
            {
                return false;
            }
        }

        return true;
    }

    public void Lock(Piece piece)
    {
        foreach ((int row, int col) in piece.OccupiedCells())
        {
            if (row >= 0 && row < Height && col >= 0 && col < Width)
            {
                cells[row, col] = piece.Type;
            }
        }
    }

    public int ClearFullLines()
    {
        int cleared = 0;
        int writeRow = Height - 1;

        for (int readRow = Height - 1; readRow >= 0; readRow--)
        {
            if (IsRowFull(readRow))
            {
                cleared++;
                continue;
            }

            if (writeRow != readRow)
            {
                for (int col = 0; col < Width; col++)
                {
                    cells[writeRow, col] = cells[readRow, col];
                }
            }

            writeRow--;
        }

        for (int row = writeRow; row >= 0; row--)
        {
            for (int col = 0; col < Width; col++)
            {
                cells[row, col] = null;
            }
        }

        return cleared;
    }

    public bool IsRowFull(int row)
    {
        for (int col = 0; col < Width; col++)
        {
            if (cells[row, col] is null)
            {
                return false;
            }
        }

        return true;
    }

    public int ColumnHeight(int col)
    {
        for (int row = 0; row < Height; row++)
        {
            if (cells[row, col] is not null)
            {
                return Height - row;
            }
        }

        return 0;
    }

    public int Holes()
    {
        int holes = 0;

        for (int col = 0; col < Width; col++)
        {
            bool seenBlock = false;

            for (int row = 0; row < Height; row++)
            {
                if (cells[row, col] is not null)
                {
                    seenBlock = true;
                }
                else if (seenBlock)
                {
                    holes++;
                }
            }
        }

        return holes;
    }

    public int RowTransitions()
    {
        int count = 0;

        for (int row = 0; row < Height; row++)
        {
            bool previous = true;

            for (int col = 0; col < Width; col++)
            {
                bool filled = cells[row, col] is not null;

                if (filled != previous)
                {
                    count++;
                }

                previous = filled;
            }

            if (!previous)
            {
                count++;
            }
        }

        return count;
    }

    public int ColumnTransitions()
    {
        int count = 0;

        for (int col = 0; col < Width; col++)
        {
            bool previous = false;

            for (int row = 0; row < Height; row++)
            {
                bool filled = cells[row, col] is not null;

                if (filled != previous)
                {
                    count++;
                }

                previous = filled;
            }

            if (!previous)
            {
                count++;
            }
        }

        return count;
    }

    public int Wells()
    {
        int score = 0;

        for (int col = 0; col < Width; col++)
        {
            int depth = 0;

            for (int row = 0; row < Height; row++)
            {
                bool filled = cells[row, col] is not null;
                bool leftFilled = col == 0 || cells[row, col - 1] is not null;
                bool rightFilled = col == Width - 1 || cells[row, col + 1] is not null;

                if (!filled && leftFilled && rightFilled)
                {
                    depth++;
                }
                else
                {
                    score += depth * (depth + 1) / 2;
                    depth = 0;
                }
            }

            score += depth * (depth + 1) / 2;
        }

        return score;
    }

    public Board Clone()
    {
        TetrominoType?[,] copy = new TetrominoType?[Height, Width];
        Array.Copy(cells, copy, cells.Length);

        return new Board(copy);
    }

    public void Clear()
    {
        Array.Clear(cells);
    }
}
