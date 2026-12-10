using System.Security.AccessControl;
using AdventOfCode.Helpers.Grid;

namespace AdventOfCode._2026;

public class Day10 : IDay
{
    public void Part1(List<string> inputLines)
    {
        List<Grid<MazeTile>> mazes = new List<Grid<MazeTile>>();
        while (inputLines.Any(x => !string.IsNullOrEmpty(x)))
        {
            var mazeInput = inputLines.SkipWhile(string.IsNullOrWhiteSpace).TakeWhile(line => !string.IsNullOrWhiteSpace(line)).ToList();
            mazeInput.ForEach(x => inputLines.Remove(x));
            Grid<MazeTile> maze = mazeInput.CreateGridFromStringArray(x => new MazeTile(x));
            mazes.Add(maze);
        }

        int i = 0;
        mazes.ForEach(x =>
        {
            Console.WriteLine($"Maze {++i}");
            ExecuteForGrid(x);
        });
    }

    private void ExecuteForGrid(Grid<MazeTile> maze)
    {
        var robots = maze.CellsInInputOrder().Where(x => x.Value.Type == MazeTile.MazeTileType.Robots).ToList();
        var shelters = maze.CellsInInputOrder().Where(x => x.Value.Type == MazeTile.MazeTileType.Shelters).ToList();
        
        foreach (var robot in robots)
        {
            BreathOut(robot);
            // maze.Print(x => x.RobotDistances.TryGetValue(robot, out var distance) ? distance.ToString().PadLeft(3) : "  #");
            // Console.WriteLine();
        }

        foreach (var shelter in shelters)
        {
            Console.WriteLine($"Shelter: {shelter.Row}, {shelter.Column}");
            foreach (var valueRobotDistance in shelter.Value.RobotDistances)
            {
                Console.WriteLine($"\tRobot {valueRobotDistance.Key.Row}, {valueRobotDistance.Key.Column}: {valueRobotDistance.Value}");
            }
        }
    }

    private void BreathOut(GridCell<MazeTile> robot)
    {
        robot.Value.UpdatePath(robot, 0);
        Queue<GridCell<MazeTile>> cells = new Queue<GridCell<MazeTile>>();
        cells.Enqueue(robot);
        while (cells.TryDequeue(out var cell))
        {
            foreach (var neighbour in cell.GetAllNeighbours()
                         .Where(x => x.Value.Type != MazeTile.MazeTileType.Crystals && x.Value.RobotNotYetVisited(robot)))
            {
                neighbour.Value.UpdatePath(robot, cell.Value.RobotDistances[robot] + 1);
                cells.Enqueue(neighbour);
            }
        }
    }

    private class MazeTile
    {
        public MazeTileType Type { get; set; }
        public Dictionary<GridCell<MazeTile>, int> RobotDistances { get; set; } = new();

        public bool RobotNotYetVisited(GridCell<MazeTile> robot)
        {
            return !RobotDistances.ContainsKey(robot);
        }

        public void UpdatePath(
            GridCell<MazeTile> robot,
            int distance)
        {
            RobotDistances.Add(robot, distance);
        }

        public MazeTile(char input)
        {
            switch (input)
            {
                case '#':
                    Type = MazeTileType.Crystals;
                    break;
                case '@':
                    Type = MazeTileType.Robots;
                    break;
                case '.':
                    Type = MazeTileType.Path;
                    break;
                case 'S':
                    Type = MazeTileType.Shelters;
                    break;
            }
        }

        public enum MazeTileType
        {
            Path,
            Crystals,
            Robots,
            Shelters
        }
    }

    public void Part2(List<string> inputLines)
    {
        throw new NotImplementedException();
    }
}