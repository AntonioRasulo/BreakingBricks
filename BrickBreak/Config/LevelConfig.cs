using Microsoft.Xna.Framework;
using System.Collections.Generic;
using BrickBreak.GameObjects;

namespace BrickBreak.Config;

public class LevelConfig
{
    public List<List<BrickConfig>> Bricks{get; set;}

    public Dictionary<string, float> bgDict;

    public Vector2 positionOnLevelMap;

    public List<Vector2> positionDotsMap;

    public int level;

    public static readonly int STARTING_LEVEL = 0;

}

public class BrickConfig
{
    public Vector2 Position {get; set;}

    public BrickType Type {get; set;}

    public BrickColor Color{get; set;}
}
