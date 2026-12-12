using Tetris.Core;
using Xunit;

namespace Tetris.Tests;

public class GameEngineTests
{
    [Fact]
    public void MoveLeft_StopsAtLeftWall()
    {
        GameEngine engine = new(1);

        for (int i = 0; i < 20; i++)
        {
            engine.MoveLeft();
        }

        Assert.All(engine.State.Current.OccupiedCells(), cell => Assert.True(cell.Col >= 0));
        Assert.False(engine.MoveLeft());
    }

    [Fact]
    public void MoveRight_StopsAtRightWall()
    {
        GameEngine engine = new(1);

        for (int i = 0; i < 20; i++)
        {
            engine.MoveRight();
        }

        Assert.All(engine.State.Current.OccupiedCells(), cell => Assert.True(cell.Col < Board.Width));
    }

    [Fact]
    public void Rotate_KeepsPieceInsideBoard()
    {
        GameEngine engine = new(2);

        for (int i = 0; i < 10; i++)
        {
            engine.MoveLeft();
        }

        for (int i = 0; i < 4; i++)
        {
            engine.Rotate();

            Assert.All(engine.State.Current.OccupiedCells(), cell =>
            {
                Assert.InRange(cell.Col, 0, Board.Width - 1);
                Assert.InRange(cell.Row, 0, Board.Height - 1);
            });
        }
    }

    [Fact]
    public void Rotate_ChangesShapeOfTPiece()
    {
        Piece piece = Tetromino.Create(TetrominoType.T, 0, 0);
        Piece rotated = piece.Rotated();

        List<(int, int)> before = piece.OccupiedCells().OrderBy(c => c.Row).ThenBy(c => c.Col).ToList();
        List<(int, int)> after = rotated.OccupiedCells().OrderBy(c => c.Row).ThenBy(c => c.Col).ToList();

        Assert.NotEqual(before, after);
    }

    [Fact]
    public void Rotate_KeepsShapeOfOPiece()
    {
        Piece piece = Tetromino.Create(TetrominoType.O, 0, 0);
        Piece rotated = piece.Rotated();

        List<(int, int)> before = piece.OccupiedCells().OrderBy(c => c.Row).ThenBy(c => c.Col).ToList();
        List<(int, int)> after = rotated.OccupiedCells().OrderBy(c => c.Row).ThenBy(c => c.Col).ToList();

        Assert.Equal(before, after);
    }

    [Fact]
    public void HardDrop_FillsOneRow_AndAddsHundredPoints()
    {
        GameEngine engine = new(7);
        GameState state = engine.State;

        for (int col = 0; col < Board.Width; col++)
        {
            if (col < 4 || col > 7)
            {
                state.Board.Set(15, col, TetrominoType.J);
            }
        }

        state.Current = Tetromino.Create(TetrominoType.I, 4, 0);
        engine.HardDrop();

        Assert.Equal(100, state.Score);
        Assert.Equal(1, state.Lines);
    }

    [Fact]
    public void HardDrop_FillsTwoRows_AndAddsTwoHundredPoints()
    {
        GameEngine engine = new(7);
        GameState state = engine.State;

        for (int col = 0; col < Board.Width; col++)
        {
            if (col == 5)
            {
                continue;
            }

            state.Board.Set(14, col, TetrominoType.J);
            state.Board.Set(15, col, TetrominoType.J);
        }

        state.Current = Tetromino.Create(TetrominoType.I, 3, 0).Rotated();
        engine.HardDrop();

        Assert.Equal(200, state.Score);
        Assert.Equal(2, state.Lines);
    }

    [Fact]
    public void Level_GrowsEveryTenLines()
    {
        GameEngine engine = new(9);
        engine.State.Lines = 10;

        Assert.Equal(2, engine.State.Level);

        engine.State.Lines = 25;

        Assert.Equal(3, engine.State.Level);
    }

    [Fact]
    public void Gravity_IntervalDecreasesWithLevel()
    {
        GameEngine engine = new(9);
        int levelOne = engine.GravityIntervalMs;

        engine.State.Lines = 30;

        Assert.True(engine.GravityIntervalMs < levelOne);
        Assert.True(engine.GravityIntervalMs >= 80);
    }

    [Fact]
    public void GameOver_WhenSpawnAreaIsBlocked()
    {
        GameEngine engine = new(5);
        GameState state = engine.State;

        for (int row = 0; row < 4; row++)
        {
            for (int col = 1; col < Board.Width; col++)
            {
                state.Board.Set(row, col, TetrominoType.S);
            }
        }

        state.Current = Tetromino.Create(TetrominoType.O, 0, 13);
        engine.HardDrop();

        Assert.True(state.IsGameOver);
    }

    [Fact]
    public void Clone_KeepsScoreAndBoardIndependent()
    {
        GameEngine engine = new(3);
        engine.State.Score = 500;

        GameState clone = engine.State.Clone();
        clone.Score = 900;
        clone.Board.Set(0, 0, TetrominoType.Z);

        Assert.Equal(500, engine.State.Score);
        Assert.Null(engine.State.Board[0, 0]);
    }

    [Fact]
    public void Pause_StopsGravity()
    {
        GameEngine engine = new(4);
        int row = engine.State.Current.Y;

        engine.TogglePause();
        engine.Tick();

        Assert.Equal(row, engine.State.Current.Y);
    }
}
