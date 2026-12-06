using Microsoft.Diagnostics.Tracing.Parsers.MicrosoftAntimalwareEngine;

namespace AdventOfCode._2026;

public class Day6 : IDay
{
    public void Part1(List<string> inputLines)
    {
        var connections = ParseConnections(inputLines);
        var size = Convert.ToInt32(Math.Sqrt(connections.Count));
        var grid = CalculateGrid(connections);
        Console.WriteLine(grid[size / 2, size / 2]);
    }

    public void Part2(List<string> inputLines)
    {
        var connections = ParseConnections(inputLines);
        var original = CalculateGrid(connections);
        var checkDigit = 2026;
        DoChecksWithFlips(original,checkDigit);

        var rotated = original.Rotate90();
        DoChecksWithFlips(rotated,checkDigit);
        
        rotated = rotated.Rotate90();
        DoChecksWithFlips(rotated,checkDigit);
        
        rotated = rotated.Rotate90();
        DoChecksWithFlips(rotated,checkDigit);
    }

    public bool DoChecksWithFlips(int[,] grid, int checkDigit)
    {
        if (Check(grid, out var coordinates, out var offset1, out var offset2))
        {
            Console.WriteLine($"{coordinates[checkDigit].Item1 + offset1} {coordinates[checkDigit].Item2 + offset2}");
            return true;
        }

        var flipedColumns = grid.FlipColumns();
        if (Check(flipedColumns, out coordinates, out offset1, out offset2))
        {
            Console.WriteLine($"{coordinates[checkDigit].Item1 + offset1} {coordinates[checkDigit].Item2 + offset2}");
            return true;
        }

        var flipedRows = grid.FlipRows();
        if (Check(flipedRows, out coordinates, out offset1, out offset2))
        {
            Console.WriteLine($"{coordinates[checkDigit].Item1 + offset1} {coordinates[checkDigit].Item2 + offset2}");
            return true;
        }

        return false;
    }


    private bool Check(int[,] grid, out Dictionary<int, (int, int)> coordinates, out int rowOffset, out int lightOffset)
    {
        rowOffset = 0;
        lightOffset = 0;

        // var expectedId1 = new { row = 11, column = 20 };
        // var expectedId2 = new { row = 10, column = 22 };
        // var expectedId3 = new { row = 12, column = 20 };

        var expectedId1 = new { row = 47, column = 30 };
        var expectedId2 = new { row = 29, column = 59 };
        var expectedId3 = new { row = 56, column = 35 };


        coordinates = grid.GetCoordinates();
        var id1 = new { row = coordinates[1].Item1, column = coordinates[1].Item2 };
        var id2 = new { row = coordinates[2].Item1, column = coordinates[2].Item2 };
        var id3 = new { row = coordinates[3].Item1, column = coordinates[3].Item2 };


        if ((expectedId2.row - expectedId1.row == id2.row - id1.row)
            && (expectedId1.row - expectedId3.row == id1.row - id3.row)
            && (expectedId2.row - expectedId3.row == id2.row - id3.row)
            && (expectedId1.column - expectedId2.column == id1.column - id2.column)
            && (expectedId1.column - expectedId3.column == id1.column - id3.column)
            && (expectedId2.column - expectedId3.column == id2.column - id3.column))
        {
            rowOffset = expectedId1.row - id1.row;
            lightOffset = expectedId1.column - id1.column;
            return true;
        }

        return false;
    }


    private int[,] CalculateGrid(Dictionary<int, List<int>> connections)
    {
        int size = Convert.ToInt32(Math.Sqrt(connections.Count));
        var grid = new int[size, size];
        grid[0, 0] = FindFirstCorner(connections);

        int lastKnownLight = grid[0, 0];

        //Fill top row
        for (int light = 1; light < size; light++)
        {
            int nextEdgePiece = FindNextEdgePiece(lastKnownLight, connections);
            grid[0, light] = nextEdgePiece;
            RemoveConnection(connections, lastKnownLight, nextEdgePiece);
            lastKnownLight = nextEdgePiece;
        }

        lastKnownLight = grid[0, 0];
        //Fill Left column
        for (int row = 1; row < size; row++)
        {
            int nextEdgePiece = FindNextEdgePiece(lastKnownLight, connections);
            grid[row, 0] = nextEdgePiece;
            RemoveConnection(connections, lastKnownLight, nextEdgePiece);
            lastKnownLight = nextEdgePiece;
        }

        //Fill rest
        for (int row = 1; row < size; row++)
        for (int light = 1; light < size; light++)
        {
            int above = grid[row - 1, light];
            int left = grid[row, light - 1];
            int found = FindPiecesConnectedTo2Diagonal(connections, above, left);
            grid[row, light] = found;
            RemoveConnection(connections, found, above);
            RemoveConnection(connections, found, left);
        }

        return grid;
    }

    private Dictionary<int, List<int>> ParseConnections(List<string> inputLines)
    {
        Dictionary<int, List<int>> connections = new Dictionary<int, List<int>>();
        inputLines.ForEach(line =>
        {
            var firstSplit = line.Split('-');
            var id = int.Parse(firstSplit[0]);
            var connectedLights = firstSplit[1].Split(',').Select(int.Parse).ToList();
            if (!connections.ContainsKey(id))
            {
                connections.Add(id, new List<int>());
            }

            connections[id].AddRange(connectedLights);

            foreach (var connectedLight in connectedLights)
            {
                if (!connections.ContainsKey(connectedLight))
                {
                    connections.Add(connectedLight, new List<int>());
                }

                connections[connectedLight].Add(id);
            }
        });
        return connections;
    }

    private void RemoveConnection(Dictionary<int, List<int>> connections, int id1, int id2)
    {
        connections[id1].Remove(id2);
        if (connections[id1].Count == 0)
        {
            connections.Remove(id1);
        }

        connections[id2].Remove(id1);
        if (connections[id2].Count == 0)
        {
            connections.Remove(id2);
        }
    }

    private int FindFirstCorner(Dictionary<int, List<int>> connections)
    {
        return connections.First(x => x.Value.Count == 2).Key;
    }

    private int FindNextEdgePiece(int startingFrom, Dictionary<int, List<int>> connections)
    {
        return connections[startingFrom]
            .First(connected => connected != startingFrom && connections[connected].Count < 4);
    }

    private int FindPiecesConnectedTo2Diagonal(Dictionary<int, List<int>> connections, int id1, int id2)
    {
        return connections[id1].Intersect(connections[id2]).First();
    }
}

file static class GridFunctions
{
    public static Dictionary<int, (int, int)> GetCoordinates(this int[,] input)
    {
        Dictionary<int, (int, int)> coordinates = new Dictionary<int, (int, int)>();
        for (int row = 0; row < input.GetLength(0); row++)
        for (int col = 0; col < input.GetLength(1); col++)
            coordinates.Add(input[row, col], (row, col));
        return coordinates;
    }

    public static int[,] FlipRows(this int[,] input)
    {
        int rows = input.GetLength(0);
        int cols = input.GetLength(1);

        int[,] flipped = new int[rows, cols];

        for (int row = 0; row < rows; row++)
        for (int col = 0; col < cols; col++)
            flipped[rows - 1 - row, col] = input[row, col];

        return flipped;
    }

    public static int[,] FlipColumns(this int[,] input)
    {
        int rows = input.GetLength(0);
        int cols = input.GetLength(1);

        int[,] flipped = new int[rows, cols];

        for (int row = 0; row < rows; row++)
        for (int col = 0; col < cols; col++)
            flipped[row, cols - 1 - col] = input[row, col];

        return flipped;
    }

    public static int[,] Rotate90(this int[,] input)
    {
        int rows = input.GetLength(0);
        int cols = input.GetLength(1);

        int[,] rotated = new int[cols, rows];

        for (int row = 0; row < rows; row++)
        for (int col = 0; col < cols; col++)
            rotated[col, rows - 1 - row] = input[row, col];

        return rotated;
    }

    public static void Print(this int[,] input)
    {
        int rows = input.GetLength(0);
        int cols = input.GetLength(1);
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                Console.Write(input[row, col] + " ");
            }

            Console.WriteLine();
        }
    }
}