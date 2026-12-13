using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace BrickBreak.UI;

class LevelMapDotsHandler
{
    private static List<LevelMapDotPath> _dotPaths;

    public static void LoadContent()
    {
        _dotPaths = [];
    }

    public static void addDotPath(Vector2 position, int level)
    {
        _dotPaths.Add(new LevelMapDotPath(position.X, position.Y, level));
    }

    public static void FocusDots(int level)
    {
        SetStatus(level, DotPathStatus.ENABLED);
    }

    public static void UnfocusDots(int level)
    {
        SetStatus(level, DotPathStatus.DISABLED);
    }

    private static void SetStatus(int level, DotPathStatus status)
    {
        foreach(LevelMapDotPath dot in _dotPaths)
        {
            if(dot.getLevel() <= level)
            {
                dot.ChangeStatus(status);
            }
        }
    }

    public static void Draw()
    {
        foreach(LevelMapDotPath dot in _dotPaths)
        {
            dot.Draw();
        }
    }
}