namespace AdventOfCode.Y2026.Day12;

using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Numerics;
using AngleSharp.Common;

[ProblemName("Unfathomable Workshop")]
class Solution : Solver {

    public object PartOne(string input) {
        var rooms = Parse(input);
        return Solve(rooms['T'], left, right, 9, rooms, new Cache());
    }

    enum Dir { Up, Down, Left, Right }
    const long inf = long.MaxValue;
    record Room(char name, Map template, Map maze);

    static Pos top = new Pos(Dir.Up, new Complex(9, 0));
    static Pos bottom = new Pos(Dir.Down, new Complex(9, 18));
    static Pos left = new Pos(Dir.Left, new Complex(0, 9));
    static Pos right = new Pos(Dir.Right, new Complex(18, 9));

    record Pos(Dir dir, Complex coord);

    class Rooms : Dictionary<char, Room>;
    class Cache : ConcurrentDictionary<(Room, Pos, Pos, int), long>;

    class Map : Dictionary<Complex, char>;

    long Solve(Room room, Pos from, Pos to, int level, Rooms rooms, Cache cache) {
        // moving is symmetric 'between' from and 'to', let's canonize the key
        if (from.dir > to.dir) {
            (from, to) = (to, from);
        }

        return cache.GetOrAdd((room, from, to, level), (_) => {
            HashSet<Pos> seen = new HashSet<Pos>();

            var q = new PriorityQueue<Pos, long>();
            q.Enqueue(from, 0);

            while (q.TryDequeue(out var pos, out var dist)) {
                if (seen.Contains(pos)) {
                    continue;
                }
                if (pos == to) {
                    return dist;
                }
                seen.Add(pos);

                foreach (var dir in new Dir[] { Dir.Up, Dir.Down, Dir.Left, Dir.Right }) {
                    Pos newPos;
                    if (pos.dir == dir) {
                        var newSide = InverseDir(dir);
                        var newCoord = pos.coord + DirToComplex(dir);
                        newPos = new Pos(newSide, newCoord);
                    } else {
                        newPos = new Pos(dir, pos.coord);
                    }

                    if (!room.template.ContainsKey(newPos.coord)) {
                        continue;
                    }

                    long cost;

                    if (level == 0) {
                        if (room.maze.GetOrDefault(newPos.coord, '#') == '#') {
                            cost = inf;
                        } else if (newPos.coord == pos.coord) {
                            // moving within room is free
                            cost = 0;
                        } else {
                            // move to a new coord
                            cost = 1;
                        }
                    } else {
                        if (newPos.coord == pos.coord) {
                            // moving within room is computed recursively:
                            var newRoom = rooms[room.template[newPos.coord]];
                            var newFrom = DirToSide(pos.dir);
                            var newTo = DirToSide(dir);
                            cost = Solve(newRoom, newFrom, newTo, level - 1, rooms, cache);
                        } else {
                            // move to a new coord
                            cost = 1;
                        }
                    }

                    if (cost != inf) {
                        q.Enqueue(newPos, dist + cost);
                    }
                }
            }
            return inf;
        });
    }

    Rooms Parse(string input) {
        var blocks = input.Split("\n\n\n").ToArray();
        var res = new Rooms();
        foreach (var block in blocks) {
            var part = block.Split("\n\n");
            var name = part[0].Split("\"")[1][0];
            var template = ParseMap(part[1].Split("\n"));
            var maze = ParseMap(part[2].Split("\n"));
            res.Add(name, new Room(name, template, maze));
        }
        return res;
    }

    Map ParseMap(string[] lines) {
        var res = new Map();
        for (var irow = 0; irow < lines.Length; irow++) {
            for (var icol = 0; icol < lines[0].Length; icol++) {
                res[irow * Complex.ImaginaryOne + icol] = lines[irow][icol];
            }
        }
        return res;
    }

    Dir InverseDir(Dir dir) {
        return dir switch {
            Dir.Up => Dir.Down,
            Dir.Down => Dir.Up,
            Dir.Left => Dir.Right,
            Dir.Right => Dir.Left,
            _ => throw new Exception()
        };
    }
    Pos DirToSide(Dir dir) {
        return dir switch {
            Dir.Up => top,
            Dir.Down => bottom,
            Dir.Left => left,
            Dir.Right => right,
            _ => throw new Exception()
        };
    }

    Complex DirToComplex(Dir dir) {
        return dir switch {
            Dir.Up => -Complex.ImaginaryOne,
            Dir.Down => Complex.ImaginaryOne,
            Dir.Left => -1,
            Dir.Right => 1,
            _ => throw new Exception(),
        };
    }

}

