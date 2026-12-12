namespace AdventOfCode.Y2026.Day12;

using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Numerics;

[ProblemName("Unfathomable Workshop")]
class Solution : Solver {

    public object PartOne(string input) {
        var rooms = Parse(input);
        return Solve(rooms['T'], left, right, 9, rooms, new Cache());
    }

    enum Dir { Up, Down, Left, Right }
    Complex DirToComplex(Dir dir) {
        return dir switch {
            Dir.Up => -Complex.ImaginaryOne,
            Dir.Down => Complex.ImaginaryOne,
            Dir.Left => -1,
            Dir.Right => 1,
            _ => throw new Exception(),
        };
    }
    static Pos top = new Pos(Dir.Up, new Complex(9, 0));
    static Pos bottom = new Pos(Dir.Down, new Complex(9, 18));
    static Pos left = new Pos(Dir.Left, new Complex(0, 9));
    static Pos right = new Pos(Dir.Right, new Complex(18, 9));

    record Pos(Dir side, Complex coord);

    class Rooms : Dictionary<char, Room>;
    class Cache : ConcurrentDictionary<(Room, Pos, Pos, int), long>;

    long Solve(Room room, Pos from, Pos to, int level, Rooms rooms, Cache cache) {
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
                    if (pos.side == dir) {
                        var newSide = dir switch {
                            Dir.Up => Dir.Down,
                            Dir.Down => Dir.Up,
                            Dir.Left => Dir.Right,
                            Dir.Right => Dir.Left,
                            _ => throw new Exception()
                        };

                        var newCoord = pos.coord + DirToComplex(dir);
                        newPos = new Pos(newSide, newCoord);
                    } else {
                        newPos = new Pos(dir, pos.coord);
                    }

                    var irow = (int)newPos.coord.Imaginary;
                    var icol = (int)newPos.coord.Real;

                    if (
                        irow < 0 ||
                        irow >= room.template[0].Length ||
                        icol < 0 ||
                        icol >= room.template.Length
                    ) {
                        continue;
                    }

                    long cost;

                    if (level == 0) {
                        if (room.maze[irow][icol] == '#') {
                            cost = inf;
                        } else if (newPos.coord != pos.coord) {
                            cost = 1;
                        } else {
                            cost = 0;
                        }
                    } else {
                        if (newPos.coord == pos.coord) {
                            var newRoom = rooms[room.template[irow][icol]];
                            var newFrom = pos.side switch {
                                Dir.Up => top,
                                Dir.Down => bottom,
                                Dir.Left => left,
                                Dir.Right => right,
                                _ => throw new Exception()
                            };

                            var newTo = dir switch {
                                Dir.Up => top,
                                Dir.Down => bottom,
                                Dir.Left => left,
                                Dir.Right => right,
                                _ => throw new Exception()
                            };

                            cost = Solve(newRoom, newFrom, newTo, level - 1, rooms, cache);
                        } else {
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

    const long inf = long.MaxValue;
    record Room(char name, string[] template, string[] maze);

    Rooms Parse(string input) {
        var blocks = input.Split("\n\n\n").ToArray();
        var res = new Rooms();
        foreach (var block in blocks) {
            var part = block.Split("\n\n");
            var name = part[0].Split("\"")[1][0];
            var template = part[1].Split("\n");
            var maze = part[2].Split("\n");
            res.Add(name, new Room(name, template, maze));
        }
        return res;
    }
}

