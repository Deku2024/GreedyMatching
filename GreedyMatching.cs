using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[][][] references =
{
    Bitmap("0001", "0011", "0101", "0001", "0001"),
    Bitmap("0111", "1001", "0010", "0100", "1111"),
    Bitmap("1110", "0001", "1111", "0001", "1110")
};

int[][][] tests =
{
    Bitmap("0000", "0011", "0111", "0001", "0001"),
    Bitmap("1111", "0001", "1111", "0011", "1111"),
    Bitmap("1111", "0001", "0010", "1100", "1111")
};

var distances = new (string Name, Func<Point, Point, double> Function)[]
{
    ("Manhattan", Manhattan),
    ("Chebyshev", Chebyshev),
    ("Euclidean", Euclidean)
};

Console.WriteLine("########## SANITY CHECK (worked example from the lab, Manhattan) ##########");
Console.WriteLine("Expected: -16, -8, -3\n");
PrintScores("Test 2 vs references", tests[1], references, Manhattan);

Console.WriteLine("########## REPORT 1: test 1 vs all references ##########\n");
foreach (var distance in distances)
    PrintScores(distance.Name, tests[0], references, distance.Function);

Console.WriteLine("########## REPORT 2: test 1 shifted one position left (Euclidean) ##########\n");
int[][] shifted = ShiftLeft(tests[0]);
Console.WriteLine("Bitmap after the shift:");
PrintBitmap(shifted);
PrintScores("Euclidean", shifted, references, Euclidean);

Console.WriteLine("########## REPORT 3: tests 2 and 3 (Euclidean) ##########\n");
PrintScores("Test 2", tests[1], references, Euclidean);
PrintScores("Test 3", tests[2], references, Euclidean);

static int[][] Bitmap(params string[] rows) =>
    rows.Select(row => row.Select(c => c - '0').ToArray()).ToArray();

static List<Point> BlackPoints(int[][] bitmap)
{
    var points = new List<Point>();
    for (int y = 0; y < bitmap.Length; y++)
        for (int x = 0; x < bitmap[y].Length; x++)
            if (bitmap[y][x] == 1)
                points.Add(new Point(y, x));
    return points;
}

static double Manhattan(Point a, Point b) => Math.Abs(a.Y - b.Y) + Math.Abs(a.X - b.X);

static double Chebyshev(Point a, Point b) => Math.Max(Math.Abs(a.Y - b.Y), Math.Abs(a.X - b.X));

static double Euclidean(Point a, Point b)
{
    double dy = a.Y - b.Y;
    double dx = a.X - b.X;
    return Math.Sqrt(dy * dy + dx * dx);
}

static double Dissimilarity(int[][] bitmapA, int[][] bitmapB, Func<Point, Point, double> distance)
{
    var pointsB = BlackPoints(bitmapB);
    double score = 0;

    foreach (var pointA in BlackPoints(bitmapA))
    {
        double minDistance = double.PositiveInfinity;
        foreach (var pointB in pointsB)
            minDistance = Math.Min(minDistance, distance(pointA, pointB));
        score += minDistance;
    }
    return score;
}

static double Similarity(int[][] bitmapA, int[][] bitmapB, Func<Point, Point, double> distance) =>
    -(Dissimilarity(bitmapA, bitmapB, distance) + Dissimilarity(bitmapB, bitmapA, distance));

static int[][] ShiftLeft(int[][] bitmap) =>
    bitmap.Select(row => row.Skip(1).Append(0).ToArray()).ToArray();

static void PrintBitmap(int[][] bitmap)
{
    foreach (var row in bitmap)
        Console.WriteLine("  " + string.Join(" ", row));
    Console.WriteLine();
}

static void PrintScores(string title, int[][] test, int[][][] references, Func<Point, Point, double> distance)
{
    Console.WriteLine(title);
    double[] scores = references.Select(r => Similarity(test, r, distance)).ToArray();

    for (int i = 0; i < scores.Length; i++)
        Console.WriteLine($"  reference {i + 1}: similarity = {scores[i]:F4}");

    int best = Enumerable.Range(0, scores.Length).MaxBy(i => scores[i]);
    Console.WriteLine($"  most similar reference: {best + 1}\n");
}

readonly record struct Point(int Y, int X);