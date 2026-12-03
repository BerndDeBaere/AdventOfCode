using System.Data;

namespace AdventOfCode._2026;

public class Day3 : IDay
{
    public void Part1()
    {
        var forest = GetForest("Input/Day3_1.txt");
        int totalCount = 0;
        for (var row = 0; row < forest.GetLength(0); row++)
        {
            for (var tree = 0; tree < forest.GetLength(1); tree++)
            {
                var squaresFound = CountSquaresForTree(
                    row,
                    tree,
                    forest
                );
                totalCount += squaresFound;
                Console.WriteLine($"Found {squaresFound} square(s) at {row}, {tree}");
            }
        }

        Console.WriteLine($"Total squares found: {totalCount}");
    }

    public void Part2()
    {
        var forest = GetForest("Input/Day3_2.txt");
        var totalCount = 0;
        for (var row = 0; row < forest.GetLength(0)-1; row++)
        {
            for (var tree = 0; tree < forest.GetLength(1)-1; tree++)
            {
                if (forest[row, tree])
                {
                    var squaresFound = CountSquaresForTreeIncludingRotated(
                        row,
                        tree,
                        forest
                    );
                    totalCount += squaresFound;
                    Console.WriteLine($"Found {squaresFound} square(s) (include rotation) at {row}, {tree}");
                }
            }
        }

        Console.WriteLine($"Total squares found (include rotation): {totalCount}");
    }

    private int CountSquaresForTreeIncludingRotated(
        int row,
        int tree,
        bool[,] forest)
    {
        var count = 0;
        for (int searchRow = row+1; searchRow < forest.GetLength(0); searchRow++)
        {
            for (int searchTree = 0; searchTree <= tree; searchTree++)
            {
                if (CheckIfRotatedTree(
                        row,
                        tree,
                        searchRow,
                        searchTree,
                        forest
                    ))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private bool CheckIfRotatedTree(
        int row,
        int tree,
        int searchRow,
        int searchTree,
        bool[,] forest)
    {
        
        if(row == 1 && tree == 0 && searchRow == 2 && searchTree == 0)
        {
            Console.WriteLine($"Debug!: [{row},{tree}] [{searchRow},{searchTree}]");
        }

        if(row == searchRow && tree == searchTree)
        {
            return false;
        }
        
        if(!forest[searchRow, searchTree])
        {
            return false;
        }

        var offset1 = Math.Abs(searchRow - row);
        var offset2 = Math.Abs(searchTree - tree);
        
        var point3Row = searchRow + offset2;
        var point3Tree = searchTree + offset1;

        var point4Row = point3Row - offset1;
        var point4Tree = point3Tree + offset2;

        if (point3Row < 0 || point3Tree < 0 || point4Row < 0 || point4Tree < 0 ||
            point3Row >= forest.GetLength(0) || point3Tree >= forest.GetLength(1) || point4Row >= forest.GetLength(0) ||
            point4Tree >= forest.GetLength(1))
        {
            return false;
        }

        if (forest[row, tree] && forest[searchRow, searchTree] && forest[point3Row, point3Tree] && forest[point4Row, point4Tree])
        {
            Console.WriteLine($"\tFound square: [{row},{tree}] [{searchRow},{searchTree}] [{point3Row},{point3Tree}] [{point4Row},{point4Tree}] ");
            return true;
        }

        return false;
    }


    private int CountSquaresForTree(
        int row,
        int tree,
        bool[,] forest)
    {
        int count = 0;
        for (int side = 1;
             row + side < forest.GetLength(0) && tree + side < forest.GetLength(1);
             side++)
        {
            if (IsSquare(
                    row,
                    tree,
                    side,
                    forest
                ))
            {
                count++;
            }
        }

        return count;
    }

    private bool IsSquare(
        int row,
        int tree,
        int side,
        bool[,] forest)
    {
        return forest[row, tree]
               && forest[row + side, tree]
               && forest[row, tree + side]
               && forest[row + side, tree + side];
    }

    private bool[,] GetForest(string file)
    {
        var rows = File.ReadAllLines(file);
        bool[,] forest = new bool[rows.Length, rows[0].Length];
        foreach (var row in rows.Index())
        {
            foreach (var tree in row.Item.Index())
            {
                forest[row.Index, tree.Index] = tree.Item == '#';
            }
        }

        return forest;
    }
}