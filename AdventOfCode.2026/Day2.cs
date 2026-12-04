namespace AdventOfCode._2026;

public class Day2 : IDay
{
    public void Part1(List<string> inputLines)
    {
        foreach (var inputLine in inputLines)
        {
            var program = inputLine;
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
    }

    public void Part2(List<string> inputLines)
    {
        foreach (var inputLine in inputLines)
        {
            var waypoints = inputLine.ToCharArray().GroupBy(x => x)
                .Select(x => new { Waypoint = x.Key, Count = x.Count() }).ToList();
            var count = "roygbv".Length;
            var lastUsedWaypoint = 'r';
            var distance = 0;
            do
            {
                var next = BigestWaypointDistance(lastUsedWaypoint,
                    waypoints.Where(x => x.Count > 0).Select(x => x.Waypoint).ToArray());
                var selectedWaypoint = waypoints.FirstOrDefault(w => w.Waypoint == next.Item2);
                if (selectedWaypoint != null)
                {
                    distance += next.Item1 + ((selectedWaypoint.Count - 1) * count);
                    lastUsedWaypoint = selectedWaypoint.Waypoint;
                    waypoints.Remove(selectedWaypoint);
                    Console.WriteLine(
                        $"Waypoint: {selectedWaypoint.Waypoint}, Distance: {next.Item1}, Count: {selectedWaypoint.Count}, TotalDistance = {distance}");
                }
            } while (waypoints.Any(w => w.Count > 0));
        }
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
            var distance = waypoints.Skip(currentIndex + 1).ToList().IndexOf(possibleWaypoint) + 1;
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