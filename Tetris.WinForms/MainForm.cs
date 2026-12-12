using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Tetris.Core;

namespace Tetris.WinForms;

public sealed class MainForm : Form
{
    private const int Cell = 32;
    private const int TitleHeight = 38;
    private const int BoardX = 32;
    private const int BoardY = 112;
    private const int PanelX = 444;
    private const int PanelWidth = 196;
    private const int TileSize = 64;

    private static readonly Color Background = ColorTranslator.FromHtml("#0d1117");
    private static readonly Color BoardBackground = ColorTranslator.FromHtml("#0b0f14");
    private static readonly Color GridColor = ColorTranslator.FromHtml("#151c25");
    private static readonly Color BorderColor = ColorTranslator.FromHtml("#2b3644");
    private static readonly Color CardBackground = ColorTranslator.FromHtml("#161d26");
    private static readonly Color TextPrimary = ColorTranslator.FromHtml("#e6edf3");
    private static readonly Color TextMuted = ColorTranslator.FromHtml("#7d8590");
    private static readonly Color Accent = ColorTranslator.FromHtml("#58a6ff");

    private static readonly Color[] FallbackColors =
    {
        ColorTranslator.FromHtml("#22d3ee"),
        ColorTranslator.FromHtml("#facc15"),
        ColorTranslator.FromHtml("#c084fc"),
        ColorTranslator.FromHtml("#4ade80"),
        ColorTranslator.FromHtml("#f87171"),
        ColorTranslator.FromHtml("#60a5fa"),
        ColorTranslator.FromHtml("#fb923c")
    };

    private readonly GameEngine engine = new();
    private readonly XmlHighScoreRepository repository;
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private readonly System.Windows.Forms.Timer timer = new();
    private readonly Bitmap tiles;
    private readonly Dictionary<int, ImageAttributes> alphaCache = new();

    private Rectangle closeRect;
    private bool closeHovered;
    private HighScore record;
    private double gravityAccumulator;
    private bool recordSaved;

    public MainForm()
    {

        repository = new XmlHighScoreRepository(Path.Combine(AppContext.BaseDirectory, "highscore.xml"));
        record = repository.Load();
        tiles = LoadTexture("blocks.png");

        Text = "俄罗斯方块 Tetris";
        ClientSize = new Size(672, 690);
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Background;
        DoubleBuffered = true;
        KeyPreview = true;

        Icon icon = LoadIcon();
        if (icon is not null)
        {
            Icon = icon;
        }

        SetStyle(
            ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint,
            true);

        timer.Interval = 16;
        timer.Tick += OnTick;
        timer.Start();
    }

    private static Bitmap LoadTexture(string name)
    {
        try
        {
            Assembly assembly = typeof(MainForm).Assembly;

            using Stream stream = Array.Find(
                assembly.GetManifestResourceNames(),
                resource => resource.EndsWith(name, StringComparison.OrdinalIgnoreCase)) is string resource
                ? assembly.GetManifestResourceStream(resource)
                : null;

            if (stream is null)
            {
                return null;
            }

            using Bitmap bitmap = new(stream);
            return new Bitmap(bitmap);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException)
        {
            return null;
        }
    }

    private static Icon LoadIcon()
    {
        try
        {
            Assembly assembly = typeof(MainForm).Assembly;

            using Stream stream = Array.Find(
                assembly.GetManifestResourceNames(),
                resource => resource.EndsWith("icon.ico", StringComparison.OrdinalIgnoreCase)) is string resource
                ? assembly.GetManifestResourceStream(resource)
                : null;

            return stream is null ? null : new Icon(stream);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException)
        {
            return null;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        DrawBackground(g);
        DrawTitleBar(g);
        DrawHeader(g);
        DrawBoard(g);
        DrawSidePanel(g);
        DrawFooter(g);
        DrawOverlay(g);
    }

    private void DrawBackground(Graphics g)
    {
        using LinearGradientBrush brush = new(
            new Rectangle(0, 0, ClientSize.Width, ClientSize.Height),
            ColorTranslator.FromHtml("#131a24"),
            ColorTranslator.FromHtml("#080b10"),
            LinearGradientMode.Vertical);

        g.FillRectangle(brush, ClientRectangle);
    }

    private void DrawTitleBar(Graphics g)
    {
        using (SolidBrush bar = new(ColorTranslator.FromHtml("#161d26")))
        {
            g.FillRectangle(bar, 0, 0, ClientSize.Width, TitleHeight);
        }

        using (Pen line = new(ColorTranslator.FromHtml("#222c38")))
        {
            g.DrawLine(line, 0, TitleHeight - 1, ClientSize.Width, TitleHeight - 1);
        }

        using Font font = new("Segoe UI", 9);
        using SolidBrush text = new(TextMuted);
        g.DrawString("俄罗斯方块 Tetris", font, text, 14, 11);

        closeRect = new Rectangle(ClientSize.Width - 44, 0, 44, TitleHeight);

        using Font closeFont = new("Segoe UI", 11);
        using SolidBrush closeBrush = new(closeHovered ? ColorTranslator.FromHtml("#f85149") : TextMuted);

        if (closeHovered)
        {
            using SolidBrush hover = new(ColorTranslator.FromHtml("#2a1a1c"));
            g.FillRectangle(hover, closeRect);
        }

        SizeF size = g.MeasureString("✕", closeFont);
        g.DrawString("✕", closeFont, closeBrush,
            closeRect.X + (closeRect.Width - size.Width) / 2,
            closeRect.Y + (closeRect.Height - size.Height) / 2);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        if (e.Button != MouseButtons.Left)
        {
            return;
        }



        if (closeRect.Contains(e.Location))
        {
            Close();
            return;
        }

        if (e.Y < TitleHeight)
        {
            ReleaseCapture();
            SendMessage(Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);



        bool hovered = closeRect.Contains(e.Location);

        if (hovered != closeHovered)
        {
            closeHovered = hovered;
            Invalidate(new Rectangle(closeRect.X, 0, closeRect.Width, TitleHeight));
        }
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);
    private void DrawHeader(Graphics g)
    {
        using Font titleFont = new("Segoe UI", 24, FontStyle.Bold);
        using SolidBrush brush = new(TextPrimary);

        g.DrawString("TETRIS", titleFont, brush, BoardX - 2, 46);

        float width = g.MeasureString("TETRIS", titleFont).Width;

        using Font subFont = new("Segoe UI", 9);
        using SolidBrush muted = new(TextMuted);
        g.DrawString("俄罗斯方块", subFont, muted, BoardX + width + 12, 68);
    }

    private void DrawBoard(Graphics g)
    {
        Rectangle board = new(BoardX, BoardY, Board.Width * Cell, Board.Height * Cell);

        using (GraphicsPath path = RoundRect(board, 12))
        using (SolidBrush brush = new(BoardBackground))
        {
            g.FillPath(brush, path);
        }

        using (Pen grid = new(GridColor))
        {
            for (int row = 1; row < Board.Height; row++)
            {
                g.DrawLine(grid, BoardX, BoardY + row * Cell, BoardX + Board.Width * Cell, BoardY + row * Cell);
            }

            for (int col = 1; col < Board.Width; col++)
            {
                g.DrawLine(grid, BoardX + col * Cell, BoardY, BoardX + col * Cell, BoardY + Board.Height * Cell);
            }
        }

        DrawGhost(g);

        for (int row = 0; row < Board.Height; row++)
        {
            for (int col = 0; col < Board.Width; col++)
            {
                TetrominoType? type = engine.State.Board[row, col];

                if (type is not null)
                {
                    DrawBlock(g, BoardX + col * Cell, BoardY + row * Cell, Cell, type.Value, 1f);
                }
            }
        }

        foreach ((int row, int col) in engine.State.Current.OccupiedCells())
        {
            if (row >= 0 && row < Board.Height && col >= 0 && col < Board.Width)
            {
                DrawBlock(g, BoardX + col * Cell, BoardY + row * Cell, Cell, engine.State.Current.Type, 1f);
            }
        }

        using GraphicsPath border = RoundRect(board, 12);
        using Pen pen = new(BorderColor, 2f);
        g.DrawPath(pen, border);
    }

    private void DrawGhost(Graphics g)
    {
        Piece ghost = engine.State.Current;

        while (engine.State.Board.CanPlace(ghost.Moved(0, 1)))
        {
            ghost = ghost.Moved(0, 1);
        }

        foreach ((int row, int col) in ghost.OccupiedCells())
        {
            if (row < 0 || row >= Board.Height || col < 0 || col >= Board.Width)
            {
                continue;
            }

            if (engine.State.Board[row, col] is not null)
            {
                continue;
            }

            DrawBlock(g, BoardX + col * Cell, BoardY + row * Cell, Cell, engine.State.Current.Type, 0.26f);
        }
    }

    private void DrawSidePanel(Graphics g)
    {
        Rectangle nextCard = new(PanelX, BoardY, PanelWidth, 132);
        DrawCard(g, nextCard, "NEXT", null, TextPrimary);
        DrawNextPiece(g, nextCard);

        DrawCard(g, new Rectangle(PanelX, BoardY + 148, PanelWidth, 64), "SCORE", engine.State.Score.ToString(), Accent, "0x" + engine.State.ScoreInHex);
        DrawCard(g, new Rectangle(PanelX, BoardY + 224, PanelWidth, 64), "LEVEL", engine.State.Level.ToString(), TextPrimary);
        DrawCard(g, new Rectangle(PanelX, BoardY + 300, PanelWidth, 64), "LINES", engine.State.Lines.ToString(), TextPrimary);

        bool beaten = engine.State.Score > record.Score;
        string best = Math.Max(record.Score, engine.State.Score).ToString();
        DrawCard(g, new Rectangle(PanelX, BoardY + 376, PanelWidth, 64), "BEST", best, beaten ? Accent : TextMuted,
            "0x" + Math.Max(record.Score, engine.State.Score).ToString("X4"));
    }

    private void DrawNextPiece(Graphics g, Rectangle card)
    {
        const int preview = 24;
        int size = engine.State.Next.Size;
        int originX = card.X + (card.Width - size * preview) / 2;
        int originY = card.Y + 36;

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                if (engine.State.Next.IsFilled(row, col))
                {
                    DrawBlock(g, originX + col * preview, originY + row * preview, preview,
                        engine.State.Next.Type, 1f);
                }
            }
        }
    }

    private void DrawCard(Graphics g, Rectangle rect, string label, string value, Color valueColor, string hint = null)
    {
        using (GraphicsPath path = RoundRect(rect, 10))
        using (SolidBrush brush = new(CardBackground))
        {
            g.FillPath(brush, path);
        }

        using Font labelFont = new("Segoe UI", 8, FontStyle.Bold);
        using SolidBrush labelBrush = new(TextMuted);
        g.DrawString(label, labelFont, labelBrush, rect.X + 14, rect.Y + 10);

        if (value is null)
        {
            return;
        }

        using Font valueFont = new("Consolas", 19, FontStyle.Bold);
        using SolidBrush valueBrush = new(valueColor);
        g.DrawString(value, valueFont, valueBrush, rect.X + 12, rect.Y + 26);

        if (hint is null)
        {
            return;
        }

        using Font hintFont = new("Segoe UI", 8);
        using SolidBrush hintBrush = new(TextMuted);
        SizeF hintSize = g.MeasureString(hint, hintFont);
        g.DrawString(hint, hintFont, hintBrush, rect.Right - hintSize.Width - 14, rect.Y + 11);
    }

    private void DrawFooter(Graphics g)
    {
        using Font font = new("Segoe UI", 9);
        using SolidBrush brush = new(TextMuted);

        g.DrawString("← → 移动      ↑ 旋转      ↓ 软降      空格 落底", font, brush, BoardX, 642);
        g.DrawString("P 暂停    R 重开    Esc 退出", font, brush, BoardX, 664);

    }

    private void DrawOverlay(Graphics g)
    {
        if (!engine.State.IsGameOver && !engine.State.IsPaused)
        {
            return;
        }

        Rectangle board = new(BoardX, BoardY, Board.Width * Cell, Board.Height * Cell);

        using (GraphicsPath path = RoundRect(board, 12))
        using (SolidBrush shade = new(Color.FromArgb(200, 6, 9, 13)))
        {
            g.FillPath(shade, path);
        }

        string title = engine.State.IsGameOver ? "GAME OVER" : "PAUSED";
        string hint = engine.State.IsGameOver ? "按 R 重新开始" : "按 P 继续";

        using Font titleFont = new("Segoe UI", 20, FontStyle.Bold);
        using Font hintFont = new("Segoe UI", 11);
        using SolidBrush titleBrush = new(engine.State.IsGameOver ? ColorTranslator.FromHtml("#f85149") : Accent);
        using SolidBrush hintBrush = new(TextPrimary);

        SizeF titleSize = g.MeasureString(title, titleFont);
        SizeF hintSize = g.MeasureString(hint, hintFont);

        g.DrawString(title, titleFont, titleBrush,
            BoardX + (board.Width - titleSize.Width) / 2, BoardY + board.Height / 2 - 44);
        g.DrawString(hint, hintFont, hintBrush,
            BoardX + (board.Width - hintSize.Width) / 2, BoardY + board.Height / 2 + 6);

        if (engine.State.IsGameOver)
        {
            using Font scoreFont = new("Consolas", 12, FontStyle.Bold);
            using SolidBrush scoreBrush = new(TextMuted);
            string score = "SCORE " + engine.State.Score;
            SizeF scoreSize = g.MeasureString(score, scoreFont);

            g.DrawString(score, scoreFont, scoreBrush,
                BoardX + (board.Width - scoreSize.Width) / 2, BoardY + board.Height / 2 + 44);
        }
    }

    private void DrawBlock(Graphics g, int x, int y, int size, TetrominoType type, float alpha)
    {
        Rectangle destination = new(x, y, size, size);

        if (tiles is not null)
        {
            int index = (int)type;
            g.DrawImage(
                tiles,
                destination,
                index * TileSize,
                0,
                TileSize,
                TileSize,
                GraphicsUnit.Pixel,
                AlphaFor(alpha));

            return;
        }

        using SolidBrush brush = new(Color.FromArgb((int)(alpha * 255), FallbackColors[(int)type]));
        g.FillRectangle(brush, destination);
    }

    private ImageAttributes AlphaFor(float alpha)
    {
        int key = (int)(alpha * 100);

        if (alphaCache.TryGetValue(key, out ImageAttributes cached))
        {
            return cached;
        }

        ImageAttributes attributes = new();
        ColorMatrix matrix = new() { Matrix33 = alpha };
        attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
        alphaCache[key] = attributes;

        return attributes;
    }

    private void OnTick(object sender, EventArgs e)
    {
        double elapsed = clock.Elapsed.TotalMilliseconds;
        clock.Restart();

        if (!engine.State.IsGameOver && !engine.State.IsPaused)
        {
            gravityAccumulator += elapsed;

            while (gravityAccumulator >= engine.GravityIntervalMs)
            {
                gravityAccumulator -= engine.GravityIntervalMs;
                engine.Tick();
            }
        }

        if (engine.State.IsGameOver && !recordSaved)
        {
            recordSaved = true;
            SaveRecord();
        }

        Invalidate();
    }



    private void SaveRecord()
    {
        if (engine.State.Score <= record.Score)
        {
            return;
        }

        HighScore updated = new()
        {
            Score = engine.State.Score,
            Player = "Player",
            AchievedAt = DateTime.Now
        };

        if (repository.TrySave(updated, out _))
        {
            record = updated;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {


        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        if (engine.State.IsGameOver)
        {
            if (keyData == Keys.R)
            {
                Restart();
            }

            return true;
        }

        switch (keyData)
        {
            case Keys.Left:
                engine.MoveLeft();
                break;
            case Keys.Right:
                engine.MoveRight();
                break;
            case Keys.Up:
                engine.Rotate();
                break;
            case Keys.Down:
                engine.SoftDrop();
                break;
            case Keys.Space:
                engine.HardDrop();
                break;
            case Keys.P:
                engine.TogglePause();
                break;
            case Keys.R:
                Restart();
                break;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }

        Invalidate();
        return true;
    }

    private void Restart()
    {
        engine.Reset();
        recordSaved = false;
        gravityAccumulator = 0;
        clock.Restart();
    }

    private static GraphicsPath RoundRect(Rectangle rect, int radius)
    {
        GraphicsPath path = new();
        int diameter = radius * 2;

        if (diameter <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }
}
