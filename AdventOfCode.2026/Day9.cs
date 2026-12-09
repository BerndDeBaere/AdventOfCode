using AdventOfCode.Helpers.Grid;
using Gee.External.Capstone.PowerPc;

namespace AdventOfCode._2026;

public class Day9 : IDay
{
    public void Part1(List<string> inputLines)
    {
        var board = inputLines.CreateGridFromStringArray(x => new Tile(x));
        bool didUpdate;
        int iterations = 0;
        do
        {
            didUpdate = FillBoardWithKnownPieces(board);
            if(didUpdate)
                iterations++;
        } while (didUpdate);

        PrintGrid(board);
        Console.WriteLine(CalculateTime(board));
        Console.WriteLine(iterations);
        Console.WriteLine(OneBigLoop(board));
    }

    private bool OneBigLoop(Grid<Tile> board)
    {
        var firstCell = board.CellsInInputOrder().First(x => x.Value is { IsKnown: true, Input: not '#' });
        var totalCount = board.CellsInInputOrder().Count(x => x.Value is { Input: not '#' });
        var currentCount = 1;
        GridCell<Tile>? previousTile = null;
        var currentTile = board.GridCells[(firstCell.Row, firstCell.Column)];
        while (true)
        {
            var nextTile = NextTile(previousTile, currentTile);
            if (nextTile is null)
            {
                return false;
            }
            if (nextTile == firstCell)
            {
                return currentCount == totalCount;
            }

            currentCount++;
            previousTile = currentTile;
            currentTile = nextTile;
        }
    }

    private long CalculateTime(Grid<Tile> board)
    {
        long result = 0;
        foreach (var x in board.CellsInInputOrder())
        {
            result += (1 + x.Row + x.Column * 1000) * x.Value.TimeCost();
        }

        return result;
    }

    private void PrintGrid(Grid<Tile> board)
    {
        int row = 0;
        Console.WriteLine("----------------");
        foreach (var cell in board.CellsInInputOrder())
        {
            if (row != cell.Row)
            {
                Console.WriteLine();
                row = cell.Row;
            }

            Console.Write(cell.Value.Input);
        }

        Console.WriteLine();
    }

    private bool FillBoardWithKnownPieces(Grid<Tile> board)
    {
        bool didUpdate = false;
        foreach (var gridCell in board.CellsInInputOrder())
        {
            if (gridCell.Value.IsKnown)
            {
                continue;
            }

            didUpdate |= gridCell.Value.TryConnectTo(
                gridCell.Left?.Value,
                gridCell.Right?.Value,
                gridCell.Up?.Value,
                gridCell.Down?.Value
            );
        }

        return didUpdate;
    }

    public void Part2(List<string> inputLines)
    {
        throw new NotImplementedException();
    }

    public GridCell<Tile>? NextTile(
        GridCell<Tile>? previous,
        GridCell<Tile> current)
    {
        if (current.Value.ConnectedToRight && current.Right != previous)
        {
            return current.Right!;
        }

        if (current.Value.ConnectedToLeft && current.Left != previous)
        {
            return current.Left!;
        }

        if (current.Value.ConnectedToUpper && current.Up != previous)
        {
            return current.Up!;
        }

        if (current.Value.ConnectedToLower && current.Down != previous)
        {
            return current.Down!;
        }

        return null;
    }

    public class Tile
    {
        public char Input { get; private set; }

        public Tile(char input)
        {
            UpdateConnection(input);
        }

        public bool IsKnown
        {
            get => Input != '.';
        }

        public bool ConnectedToLeft { get; private set; }
        public bool ConnectedToRight { get; private set; }
        public bool ConnectedToUpper { get; private set; }
        public bool ConnectedToLower { get; private set; }

        private void UpdateConnection(char input)
        {
            Input = input;
            ConnectedToLeft = Input == 'J' || Input == '7' || Input == '-';
            ConnectedToRight = Input == 'L' || Input == 'F' || Input == '-';
            ConnectedToUpper = Input == 'J' || Input == 'L' || Input == '|';
            ConnectedToLower = Input == '7' || Input == 'F' || Input == '|';
        }

        public bool TryConnectTo(
            Tile? left,
            Tile? right,
            Tile? upper,
            Tile? lower)
        {
            if ((upper is null or { IsKnown: true, ConnectedToLower: false } &&
                 left is { IsKnown: false } or { IsKnown: true, ConnectedToRight: true } &&
                 right is null or { IsKnown: true, ConnectedToLeft: false } &&
                 lower is { IsKnown: false } or { IsKnown: true, ConnectedToUpper: true }) ||
                left is { IsKnown: true, ConnectedToRight: true } && lower is { IsKnown: true, ConnectedToUpper: true })
            {
                UpdateConnection('7');
                return true;
            }

            if ((upper is null or { IsKnown: true, ConnectedToLower: false } &&
                 left is null or { IsKnown: true, ConnectedToRight: false } &&
                 right is { IsKnown: false } or { IsKnown: true, ConnectedToLeft: true } &&
                 lower is { IsKnown: false } or { IsKnown: true, ConnectedToUpper: true }) ||
                right is { IsKnown: true, ConnectedToLeft: true } && lower is { IsKnown: true, ConnectedToUpper: true }
               )
            {
                UpdateConnection('F');
                return true;
            }

            if ((upper is { IsKnown: false } or { IsKnown: true, ConnectedToLower: true } &&
                 left is null or { IsKnown: true, ConnectedToRight: false } &&
                 right is { IsKnown: false } or { IsKnown: true, ConnectedToLeft: true } &&
                 lower is null or { IsKnown: true, ConnectedToUpper: false }) ||
                upper is { IsKnown: true, ConnectedToLower: true } && right is { IsKnown: true, ConnectedToLeft: true }
               )
            {
                UpdateConnection('L');
                return true;
            }

            if ((upper is { IsKnown: false } or { IsKnown: true, ConnectedToLower: true } &&
                 left is { IsKnown: false } or { IsKnown: true, ConnectedToRight: true } &&
                 right is null or { IsKnown: true, ConnectedToLeft: false } &&
                 lower is null or { IsKnown: true, ConnectedToUpper: false }) ||
                left is { IsKnown: true, ConnectedToRight: true } && upper is { IsKnown: true, ConnectedToLower: true }
               )
            {
                UpdateConnection('J');
                return true;
            }

            if ((upper is null or { IsKnown: true, ConnectedToLower: false } &&
                 left is { IsKnown: false } or { IsKnown: true, ConnectedToRight: true } &&
                 right is { IsKnown: false } or { IsKnown: true, ConnectedToLeft: true } &&
                 lower is null or { IsKnown: true, ConnectedToUpper: false }) ||
                right is { IsKnown: true, ConnectedToLeft: true } && left is { IsKnown: true, ConnectedToRight: true }
               )
            {
                UpdateConnection('-');
                return true;
            }

            if ((upper is { IsKnown: false } or { IsKnown: true, ConnectedToLower: true } &&
                 left is null or { IsKnown: true, ConnectedToRight: false } &&
                 right is null or { IsKnown: true, ConnectedToLeft: false } &&
                 lower is { IsKnown: false } or { IsKnown: true, ConnectedToUpper: true }) ||
                upper is { IsKnown: true, ConnectedToLower: true } && lower is { IsKnown: true, ConnectedToUpper: true }
               )
            {
                UpdateConnection('|');
                return true;
            }

            return false;
        }

        public int TimeCost()
        {
            switch (Input)
            {
                case '|':
                    return 2;
                case '-':
                    return 3;
                case 'F':
                    return 5;
                case '7':
                    return 7;
                case 'L':
                    return 11;
                case 'J':
                    return 13;
            }

            return 0;
        }
    }
}