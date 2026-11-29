using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace BrickBreak.GameObjects;

public class BallsHandler
{
    private static List<Ball> _balls;

    private static float _ballsFireTimer = 0f;
    private static readonly float BALLS_FIRE_TIME_DURATION = 10.0f;

    public static void LoadContent()
    {
        _balls = new List<Ball>();
        _balls.Add(new Ball(Paddle.getPosition(), Paddle.getPaddleHeight(), Paddle.getDirection(), AttachedStatus.ATTACHED));
    }

    public static void Update(GameTime gameTime)
    {
        bool areAllBallsFree = true;
        foreach(Ball ball in _balls)
        {
            ball.Update(gameTime, Paddle.getVelocity());
            if(ball.getAttachedStatus() == AttachedStatus.ATTACHED)
            {
                areAllBallsFree = false;
            }
        }
        if(areAllBallsFree)
        {
            Ball.ResetDetach();
        }

        float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if(_ballsFireTimer > 0)
        {
            _ballsFireTimer -= delta;
            if(_ballsFireTimer <= 0)
            {
                _ballsFireTimer = 0;
                foreach(Ball ball in _balls)
                {
                    ball.SetIsFire(false);
                }
            }
        }

    }

    public static void RemoveBalls()
    {
        _balls.RemoveAll(ball => ball.toRemove);
        if (_balls.Count == 0)
        {
            int paddleLives = Paddle.getLives();
            paddleLives--;
            Paddle.setLives(paddleLives);
        }
    }

    public static int GetBallsCount()
    {
        return _balls.Count;
    }

    public static void AddBall(Ball ball)
    {
        _balls.Add(ball);
    }

    public static void Draw()
    {
        foreach(Ball ball in _balls)
        {
            ball.Draw();
        }
    }

    public static List<Ball> GetBalls()
    {
        return _balls;
    }

    public static void SplitBalls()
    {
        List<Ball> newBalls = [];
        
        foreach(Ball ball in _balls)
        {
            if(ball.getAttachedStatus() == AttachedStatus.FREE)
            {
                Vector2 ballDirection = ball.getDirection();
                Ball newBall = new Ball(ball.getPosition(), -ballDirection.X, ballDirection.Y);
                newBalls.Add(newBall);
            }
        }

        _balls.AddRange(newBalls);

    }

    public static void SetBallsFire(bool isFire)
    {
        foreach(Ball ball in _balls)
        {
            ball.SetIsFire(isFire);
        }
        if(isFire)
        {
            _ballsFireTimer = BALLS_FIRE_TIME_DURATION;
        }
    }

}