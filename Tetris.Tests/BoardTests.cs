using Tetris.Core;
using Xunit;

namespace Tetris.Tests;

public class BoardTests
{
    [Fact]
    public void CanPlace_ReturnsFalse_WhenCellsAreOccupied()
    {
        Board board = new();
        Piece piece = Tetromino.Create(TetrominoType.O, 0, 13);
        board.Lock(piece);

        Assert.False(board.CanPlace(Tetromino.Create(TetrominoType.O, 0, 13)));
    }

    [Fact]
    public void CanPlace_ReturnsFalse_WhenPieceCrossesLeftWall()
    {
        Board board = new();

        Assert.False(board.CanPlace(Tetromino.Create(TetrominoType.I, -2, 0)));
    }

    [Fact]
    public void CanPlace_ReturnsFalse_WhenPieceCrossesFloor()
    {
        Board board = new();

        Assert.False(board.CanPlace(Tetromino.Create(TetrominoType.I, 0, 15)));
    }

    [Fact]
    public void ClearFullLines_RemovesCompletedRow()
    {
        Board board = new();

        for (int x = 0; x < Board.Width; x += 4)
        {
            board.Lock(Tetromino.Create(TetrominoType.I, x, 14));
        }

        Assert.True(board.IsRowFull(15));
        Assert.Equal(1, board.ClearFullLines());
        Assert.False(board.IsRowFull(15));
        Assert.Null(board[15, 0]);
    }

    [Fact]
    public void ClearFullLines_ShiftsRowsDown()
    {
        Board board = new();

        for (int x = 0; x < Board.Width; x += 4)
        {
            board.Lock(Tetromino.Create(TetrominoType.I, x, 14));
        }

        board.Set(14, 0, TetrominoType.T);

        board.ClearFullLines();

        Assert.Equal(TetrominoType.T, board[15, 0]);
    }

    [Fact]
    public void Clone_IsIndependentFromOriginal()
    {
        Board board = new();
        board.Set(5, 5, TetrominoType.J);

        Board clone = board.Clone();
        clone.Set(0, 0, TetrominoType.Z);

        Assert.Null(board[0, 0]);
        Assert.Equal(TetrominoType.J, clone[5, 5]);
    }

    [Fact]
    public void ColumnHeight_And_Holes_AreCountedCorrectly()
    {
        Board board = new();
        board.Set(14, 0, TetrominoType.I);
        board.Set(15, 0, TetrominoType.I);
        board.Set(14, 1, TetrominoType.I);

        Assert.Equal(2, board.ColumnHeight(0));
        Assert.Equal(2, board.ColumnHeight(1));
        Assert.Equal(1, board.Holes());
    }
}
