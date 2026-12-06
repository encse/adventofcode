namespace AdventOfCode.Y2026.Day06;

using System.Collections.Generic;
using System.Linq;

using Graph = System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<int>>;

[ProblemName("Obscured Airfield")]
class Solution : Solver {

    public object PartOne(string input) {
        var g = Parse(input);

        // corners have 2 neighbours:
        var corners = g.Where(kvp => kvp.Value.Count == 2).Select(x => x.Key).ToArray();

        // 'center' is the node that is in equal distance from the 4 corners:
        var distances = corners.Select(n => Distances(g, n)).ToArray();
        return g.Keys.Single(n => 
            distances[0][n] == distances[1][n] && 
            distances[1][n] == distances[2][n] && 
            distances[2][n] == distances[3][n]
        );
    }

    public object PartTwo(string input) {
        var g = Parse(input);

        var map = new Dictionary<int, (int x, int y)> {
            { 1, (47, 30) },
            { 2, (29, 59) },
            { 3, (56, 35) }
        };

        // A simple heuristics that happens to work (for my input). We can 
        // localize the points in increasing order as follows.
        foreach (var i in g.Keys.OrderBy(x => x)) {
            // compute the distance of 'i' in the graph from the point with label '1'
            var d = Distances(g, 1)[i];

            // the coordinate candidates for 'i' at distance 'd' are spread in a 
            // diamond shape pattern centered around '1':
            var candidates = Diamond(map[1], d).ToHashSet();

            // compute this diamond around the already localized points.
            // if the intersection of these candidates results in a single 
            // position, that must be the position of i:
            foreach (var (label, coords) in map) {
                d = Distances(g, label)[i];
                candidates.IntersectWith(Diamond(coords, d));
                if (candidates.Count == 1) {
                     map[i] = candidates.Single();
                     break;
                }
            }
        }

        return map[2026].x + "," + map[2026].y;
    }


    // returns the coordinates of a diamond shape with 'radius' r around c.
    // eg. for r = 2 you get the points marked with '#':
    //             #
    //            # #
    //           # c #
    //            # #
    //             #
    List<(int, int)> Diamond((int x, int y) c, int r) {
        var res = new List<(int, int)>();
        if (r == 0) {
            res.Add(c);
        }
        for (var i = 0; i < r; i++) {
            res.Add((c.x + i, c.y - r + i));
            res.Add((c.x + r - i, c.y + i));
            res.Add((c.x - i, c.y + r - i));
            res.Add((c.x - r + i, c.y - i));
        }
        return res;
    }

    // return the distances from start to every node of g using
    // standard breadth first distance finder
    Dictionary<int, int> Distances(Graph g, int start) {
        var q = new Queue<(int n, int dist)>();
        q.Enqueue((start, 0));

        var res = new Dictionary<int, int>();
        while (q.Any()) {
            var (n, d) = q.Dequeue();
            if (!res.ContainsKey(n)) {
                res.Add(n, d);
                foreach (var nTo in g[n]) {
                    q.Enqueue((nTo, d + 1));
                }
            }
        }
        return res;
    }

    Graph Parse(string input) {
        var g = new Graph();
        void add(int a, int b) {
            if (!g.ContainsKey(a)) {
                g.Add(a, new List<int>());
            }
            g[a].Add(b);
        }
        foreach (var line in input.Split('\n')) {
            var parts = line.Split("-");
            var a = parts[0];
            var connTo = parts[1].Split(',');
            foreach (var b in connTo) {
                add(int.Parse(a), int.Parse(b));
                add(int.Parse(b), int.Parse(a));
            }
        }
        return g;
    }
}