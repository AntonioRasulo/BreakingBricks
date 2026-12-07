using Microsoft.Xna.Framework;
using MonoGameLibrary;
using System;

namespace BrickBreak.Utility;

public enum PartCollided
{
    NONE,
    SIDEX,
    SIDEY,
    ANGLE
}

public class MathFunctions
{
    private static Random _randGen = new(); 
    public static (bool, PartCollided) AreIntersecting(Circle circle, Rectangle rectangle)
    {
        int distanceX = Math.Abs(circle.X - rectangle.Center.X);
        int distanceY = Math.Abs(circle.Y - rectangle.Center.Y);

        float halfRectWidth = rectangle.Width * 0.5f;
        float halfRectHeight = rectangle.Height * 0.5f;

        if((distanceX > (halfRectWidth + circle.Radius)) ||
            (distanceY > (halfRectHeight + circle.Radius)))
        {
            return (false, PartCollided.NONE);
        }

        if(distanceX <= halfRectWidth) return  (true, PartCollided.SIDEX);

        if(distanceY <= halfRectHeight) return (true, PartCollided.SIDEY);

        double cornerDistanceSquare = Math.Pow(distanceX-halfRectWidth, 2) + Math.Pow(distanceY-halfRectHeight, 2);

        return (cornerDistanceSquare <= Math.Pow(circle.Radius, 2), PartCollided.ANGLE);
    }

    public static double AngleBetweenVectors(Vector2 vector1, Vector2 vector2)
    {
        double sin = vector1.X * vector2.Y - vector2.X * vector1.Y;
        double cos = vector1.X * vector2.X + vector1.Y * vector2.Y;

        return Math.Atan2(sin, cos) * (180 / Math.PI);
    }

    public static double NextDouble(double min, double max)
    {
        return min + _randGen.NextDouble() *(max-min);
    }

}