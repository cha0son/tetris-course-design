namespace Tetris.Core;

public static class Tetromino
{
    private static readonly Dictionary<TetrominoType, string[]> Spawns = new()
    {
        [TetrominoType.I] = new[]
        {
            "....",
            "IIII",
            "....",
            "...."
        },
        [TetrominoType.O] = new[]
        {
            "....",
            ".OO.",
            ".OO.",
            "...."
        },
        [TetrominoType.T] = new[]
        {
            "....",
            ".T..",
            "TTT.",
            "...."
        },
        [TetrominoType.S] = new[]
        {
            "....",
            ".SS.",
            "SS..",
            "...."
        },
        [TetrominoType.Z] = new[]
        {
            "....",
            "ZZ..",
            ".ZZ.",
            "...."
        },
        [TetrominoType.J] = new[]
        {
            "....",
            "J...",
            "JJJ.",
            "...."
        },
        [TetrominoType.L] = new[]
        {
            "....",
            "..L.",
            "LLL.",
            "...."
        }
    };

    public static Piece Create(TetrominoType type, int x, int y)
    {
        string[] rows = Spawns[type];
        bool[,] cells = new bool[rows.Length, rows.Length];

        for (int row = 0; row < rows.Length; row++)
        {
            for (int col = 0; col < rows.Length; col++)
            {
                cells[row, col] = rows[row][col] != '.';
            }
        }

        return new Piece(type, cells, x, y);
    }

    public static IReadOnlyList<TetrominoType> All { get; } = new[]
    {
        TetrominoType.I,
        TetrominoType.O,
        TetrominoType.T,
        TetrominoType.S,
        TetrominoType.Z,
        TetrominoType.J,
        TetrominoType.L
    };
}
