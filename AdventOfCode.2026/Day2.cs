namespace AdventOfCode._2026;

public class Day2 : IDay
{
    public void Part1()
    {
        var program = Console.ReadLine() ?? "";
        var waypoints = Waypoints("roygbv");
        waypoints.MoveNext();
        var distance = 0;
        foreach (var nextWaypoint in program)
        {
            do
            {
                waypoints.MoveNext();
                distance += 1;
            } while (waypoints.Current != nextWaypoint);
        }

        Console.WriteLine(distance);
    }

    public void Part2()
    {
        var waypoints = (Console.ReadLine() ?? "").ToCharArray().GroupBy(x => x).Select(x => new { Waypoint = x.Key, Count = x.Count() }).ToList();
        var count = "roygbv".Length;
        var distance = 0;
        do
        {
            var next = BigestWaypointDistance('r', waypoints.Where(x => x.Count > 0).Select(x => x.Waypoint).ToArray());
            distance += next.Item1 + ((waypoints[next.Item2].Count - 1) * count);
            waypoints[next.Item2] = waypoints[next.Item2] with{Count = 0};
            
        } while (waypoints.Any(w => w.Count > 0));
        
        Console.WriteLine(distance);
    }

    private (int, char) BigestWaypointDistance(
        char startingWaypoint,
        char[] possibleWaypoints)
    {
        var waypoints = "roygbvroygbv".ToCharArray();
        var currentIndex = waypoints.IndexOf(startingWaypoint.ToString());
        var max = new Tuple<int, char>(0, ' ');
        foreach (var possibleWaypoint in possibleWaypoints)
        {
            var distance = waypoints.Skip(currentIndex+1).ToList().IndexOf(possibleWaypoint)+1;
            if (distance > max.Item1)
            {
                max = new Tuple<int, char>(distance, possibleWaypoint);
            }
        }

        return (max.Item1, max.Item2);
    }

    private IEnumerator<char> Waypoints(string input)
    {
        while (true)
        {
            foreach (var character in input)
            {
                yield return character;
            }
        }
    }
}