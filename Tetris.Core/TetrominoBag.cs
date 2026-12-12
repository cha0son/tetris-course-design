namespace Tetris.Core;

public sealed class TetrominoBag
{
    private readonly Random random;
    private readonly Queue<TetrominoType> queue = new();

    public TetrominoBag(int seed)
    {
        random = new Random(seed);
    }

    public TetrominoType Next()
    {
        if (queue.Count == 0)
        {
            Refill();
        }

        return queue.Dequeue();
    }

    private void Refill()
    {
        List<TetrominoType> types = new(Tetromino.All);

        for (int i = types.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (types[i], types[j]) = (types[j], types[i]);
        }

        foreach (TetrominoType type in types)
        {
            queue.Enqueue(type);
        }
    }
}
