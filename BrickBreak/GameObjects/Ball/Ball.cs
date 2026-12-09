using BrickBreak.Utility;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using System;

namespace BrickBreak.GameObjects;

public enum AttachedStatus
{
    ATTACHED,
    FREE
}

public class Ball
{
    private Vector2 _position;

    private Vector2 _velocity;

    private Sprite _ballSprite;
    private AnimatedSprite _fireAnimatedSprite;

    private float _movementSpeed = 6.0f;

    private static Texture2D whiteTexture;

    public static Animation _fireAnimation;

    private Vector2 SCALE = new Vector2(0.03f, 0.03f);
    private Vector2 FIRE_SCALE = new Vector2(1.5f, 1.5f);

    public bool toRemove {get; set;}

    private AttachedStatus _attachStatus;

    private static bool _detach = false;
    
    private static Rectangle _roomBounds;

    private static bool _isFire;

    private static SoundEffect _bounceSound;

    // The ball can never travel flatter than this (|vy| / speed), otherwise it
    // could bounce horizontally between the walls for ages.
    private const float MIN_VERTICAL_RATIO = 0.25f;

    // Bounce angle (measured from the vertical) when hitting the very edge of the paddle.
    // 0 degrees = straight up when hitting the centre.  Tweak to taste.
    private const float MAX_PADDLE_ANGLE_DEG = 60.0f;

    // Constant speed of the ball ((±6, -6) diagonal: 6 * sqrt(2)).
    private float Speed => _movementSpeed * 1.41421356f;

    public Ball(Vector2 paddlePosition, float paddleHeight, float dirX, AttachedStatus attachStatus)
    {
        InitializeBallSprites();

        float yPositionOffset = paddleHeight * 0.5f + _ballSprite.Height * 0.5f;

        _position = paddlePosition - new Vector2(0.0f, yPositionOffset);

        if(dirX == 0)
        {
            dirX = 1;
        }

        Vector2 direction = new(dirX, -1);

        _velocity = direction * _movementSpeed;

        toRemove = false;

        _attachStatus = attachStatus;
    }

    public Ball(Vector2 ballPos, float dirX, float dirY)
    {
        InitializeBallSprites();

        _position = ballPos;

        Vector2 direction = new(dirX, dirY);
        _velocity = direction * _movementSpeed;

        toRemove = false;

        _attachStatus = AttachedStatus.FREE;
    }

    private void InitializeBallSprites()
    {
        _ballSprite = new Sprite(whiteTexture)
        {
            Scale = SCALE
        };
        _ballSprite.CenterOrigin();

        _fireAnimatedSprite = new AnimatedSprite(_fireAnimation)
        {
            Scale = FIRE_SCALE
        };
        _fireAnimatedSprite.CenterOrigin();
        Vector2 fireAnimatedSpriteOrigin = _fireAnimatedSprite.Origin;
        float fireAnimatedSpriteheight = _fireAnimatedSprite.Height;
        fireAnimatedSpriteOrigin.Y += fireAnimatedSpriteheight*0.25f;
        _fireAnimatedSprite.Origin = fireAnimatedSpriteOrigin;
    }

    public static void LoadContent()
    {
        whiteTexture = Core.Content.Load<Texture2D>("images/Ball/ball_white_shaded_outline");

        TextureAtlas fireAtlas = TextureAtlas.FromFile(Core.Content, "images/Ball/FireEffect/FireEffect_atlas.xml");

        _fireAnimation = fireAtlas.GetAnimation("fire_powerup_animation");

        _bounceSound = Core.Content.Load<SoundEffect>("audio/Sound effects/BallBounce");
    }

    public void Update(GameTime gameTime, float paddleVelocity)
    {
        if(_attachStatus == AttachedStatus.ATTACHED)
        {
            _position += new Vector2(paddleVelocity, 0f);

            if(InputState.IsShootingPressed())
            {
                float directionX = 0.0f;
                float paddleX = Paddle.getPosition().X;

                if(paddleX > _position.X)
                {
                    directionX = -1.0f;
                }
                else if(paddleX < _position.X)
                {
                    directionX = 1.0f;
                }
                else
                {
                    directionX = (float)InputState.lastMovingDir;
                    if(directionX == 0.0f || directionX == 1.0f)
                    {
                        directionX = 1.0f;
                    }
                    else
                    {
                        directionX = -1.0f;
                    }
                }

                SetVelocity(new Vector2(directionX, -1));

                _attachStatus = AttachedStatus.FREE;
            }

            if(_detach)
            {
                _attachStatus = AttachedStatus.FREE;
                BounceOnPaddleTop(Paddle.getBounds());
            }
        }

        if(_attachStatus == AttachedStatus.FREE)
        {
            if(Paddle.isMagnetic() && _velocity.Y > 0f)
            {
                Vector2 PaddlePos = Paddle.getPosition();
                Vector2 direction = PaddlePos - _position;

                // Avoid NaN when the ball is (almost) exactly on the paddle centre.
                if(direction.LengthSquared() > 1f)
                {
                    direction.Normalize();
                    _velocity = direction * Speed;
                }

            }
            _position += _velocity;
        }

        if(_isFire)
        {
            _fireAnimatedSprite.Update(gameTime);
            SetFireAnimationRotation();
        }

    }

    public void Draw()
    {
        // Draw shadow
        _ballSprite.Draw(Core.SpriteBatch, _position + new Vector2(3, 3), Color.Black * 0.5f);

        // Draw Sprite
        _ballSprite.Draw(Core.SpriteBatch, _position);

        // Draw Fire Animation
        if(_isFire)
        {
            _fireAnimatedSprite.Draw(Core.SpriteBatch, _position, Color.White * 0.5f);
        }
    }

    public Circle GetBounds()
    {
        int radius = (int)(_ballSprite.Width * 0.5f);

        return new Circle((int)_position.X, (int)_position.Y, radius);
    }

    public AttachedStatus getAttachedStatus()
    {
        return _attachStatus;
    }

    public Vector2 getPosition()
    {
        return _position;
    }

    public static void Detach()
    {
        _detach = true;
    }

    public static void ResetDetach()
    {
        _detach = false;
    }

    public static void setRoomBounds(Rectangle bounds)
    {
        _roomBounds = bounds;
    }

    public bool IsFire()
    {
        return _isFire;
    }

    public static void SetIsFire(bool isFire)
    {
        _isFire = isFire;
    }

    public void SetFireAnimationRotation()
    {
        if (_attachStatus == AttachedStatus.FREE)
        {
            float fireSpriteAngle = (float)MathFunctions.AngleBetweenVectors(Vector2.UnitX, _velocity);
            fireSpriteAngle -= 90.0f;
            fireSpriteAngle = (float)((Math.PI * fireSpriteAngle) / 180);

            _fireAnimatedSprite.Rotation = fireSpriteAngle;
        }
        else
        {
            _fireAnimatedSprite.Rotation = 0.0f;
        }
    }

    public Ball CreateSplitBall()
    {
        Vector2 flipX = new(-_velocity.X, _velocity.Y);
        Vector2 flipY = new(_velocity.X, -_velocity.Y);

        Vector2 first = _velocity.Y > 0 ? flipY : flipX;
        Vector2 second = _velocity.Y > 0 ? flipX : flipY;

        Vector2 newVelocity;
        if (!HeadsIntoWall(first))
            newVelocity = first;
        else if (!HeadsIntoWall(second))
            newVelocity = second;
        else // corner: just open a small angle
            newVelocity = Vector2.Transform(_velocity, Matrix.CreateRotationZ(MathHelper.ToRadians(20)));

        Ball newBall = new Ball(_position, 0, 0);
        newBall._velocity = newVelocity;
        return newBall;
    }

    private bool HeadsIntoWall(Vector2 velocity)
    {
        float margin = _ballSprite.Width * 3;

        return (velocity.X < 0 && _position.X - _roomBounds.Left < margin)
            || (velocity.X > 0 && _roomBounds.Right - _position.X < margin)
            || (velocity.Y < 0 && _position.Y - _roomBounds.Top < margin);
    }

    public void RestoreVelocity()
    {
        Vector2 direction = new()
        {
            X = _velocity.X / Math.Abs(_velocity.X),
            Y = _velocity.Y / Math.Abs(_velocity.Y)
        };
        _velocity = direction * _movementSpeed;
    }

    /// <summary>
    /// Circle vs rectangle response. The normal is the direction from the closest point of
    /// the rectangle to the ball centre:
    ///  - hitting a face gives an axis-aligned normal (classic bounce),
    ///  - hitting a corner gives a diagonal normal, so the ball really bounces off the corner
    ///    instead of going back the way it came.
    /// The ball is also pushed out of the rectangle so it can never stay stuck inside.
    /// </summary>
    public bool CollideWithRectangle(Rectangle rect)
    {
        float r = GetBounds().Radius;
        float closestX = MathHelper.Clamp(_position.X, rect.Left, rect.Right);
        float closestY = MathHelper.Clamp(_position.Y, rect.Top, rect.Bottom);

        Vector2 diff = _position - new Vector2(closestX, closestY);
        float distSq = diff.LengthSquared();

        if(distSq >= r * r)
        {
            return false;
        }

        Vector2 normal;

        if(distSq > 1e-6f)
        {
            float dist = MathF.Sqrt(distSq);
            normal = diff / dist;
            _position += normal * (r - dist);
        }
        else
        {
            // Centre is inside the rectangle: leave through the nearest face.
            float toLeft = _position.X - rect.Left;
            float toRight = rect.Right - _position.X;
            float toTop = _position.Y - rect.Top;
            float toBottom = rect.Bottom - _position.Y;
            float min = MathF.Min(MathF.Min(toLeft, toRight), MathF.Min(toTop, toBottom));

            if(min == toTop)
            {
                normal = -Vector2.UnitY;
                _position.Y = rect.Top - r;
            }
            else if(min == toBottom)
            {
                normal = Vector2.UnitY;
                _position.Y = rect.Bottom + r;
            }
            else if(min == toLeft)
            {
                normal = -Vector2.UnitX;
                _position.X = rect.Left - r;
            }
            else
            {
                normal = Vector2.UnitX;
                _position.X = rect.Right + r;
            }
        }

        Reflect(normal);
        return true;
    }

    /// <summary>
    /// Reflects the velocity on the given (unit) normal, but only if the ball is
    /// actually moving against it. This prevents the "double bounce" that sends the
    /// ball back into the thing it just left.
    /// </summary>
    private bool Reflect(Vector2 normal)
    {
        if (Vector2.Dot(_velocity, normal) >= 0f)
        {
            return false;
        }

        SetVelocity(Vector2.Reflect(_velocity, normal));
        PlayBounceSound();
        return true;
    }

    /// <summary>
    /// Sets the velocity from a direction: always constant speed, never too flat,
    /// never a zero vector.
    /// </summary>
    private void SetVelocity(Vector2 direction)
    {
        if(direction.LengthSquared() < 1e-6f)
        {
            direction = new Vector2(1, -1);
        }

        direction.Normalize();

        if(Math.Abs(direction.Y) < MIN_VERTICAL_RATIO)
        {
            float signY = direction.Y < 0 ? -1f : 1f;
            float signX = direction.X < 0 ? -1f : 1f;
            direction.Y = signY * MIN_VERTICAL_RATIO;
            direction.X = signX * MathF.Sqrt(1f - MIN_VERTICAL_RATIO * MIN_VERTICAL_RATIO);
        }

        _velocity = direction * Speed;
    }

    private void PlayBounceSound()
    {
        Core.Audio.PlaySoundEffect(_bounceSound, 0.8f, (float)MathFunctions.NextDouble(-1.0f, 1.0f));
    }

    /// <summary>
    /// Walls and ceiling bounce (position is clamped so the ball can't stay inside them).
    /// Falling below the room marks the ball as toRemove.
    /// </summary>
    public void CollideWithWalls()
    {
        float r = GetBounds().Radius;

        if(_position.X - r < _roomBounds.Left)
        {
            _position.X = _roomBounds.Left + r;
            Reflect(Vector2.UnitX);
        }
        else if(_position.X + r > _roomBounds.Right)
        {
            _position.X = _roomBounds.Right - r;
            Reflect(-Vector2.UnitX);
        }

        if(_position.Y - r < _roomBounds.Top)
        {
            _position.Y = _roomBounds.Top + r;
            Reflect(Vector2.UnitY);
        }
        else if(_position.Y + r > _roomBounds.Bottom)
        {
            toRemove = true;
        }
    }

    /// <summary>
    /// Bounce on the top of the paddle. The outgoing angle depends only on where the ball
    /// is relative to the paddle centre: centre = straight up, edges = MAX_PADDLE_ANGLE_DEG
    /// from the vertical (towards the side that was hit).
    /// </summary>
    public void BounceOnPaddleTop(Rectangle paddleBounds)
    {
        float half = paddleBounds.Width * 0.5f;
        float relative = MathHelper.Clamp((_position.X - paddleBounds.Center.X) / half, -1f, 1f);
        float angle = MathHelper.ToRadians(relative * MAX_PADDLE_ANGLE_DEG);

        _position.Y = paddleBounds.Top - GetBounds().Radius;
        SetVelocity(new Vector2(MathF.Sin(angle), -MathF.Cos(angle)));
        PlayBounceSound();
    }

    /// <summary>Squared distance between the ball centre and the closest point of the rectangle (0 if the centre is inside).</summary>
    public float DistanceSquaredTo(Rectangle rect)
    {
        float closestX = MathHelper.Clamp(_position.X, rect.Left, rect.Right);
        float closestY = MathHelper.Clamp(_position.Y, rect.Top, rect.Bottom);
        return Vector2.DistanceSquared(_position, new Vector2(closestX, closestY));
    }

    public bool Intersects(Rectangle rect)
    {
        float r = GetBounds().Radius;
        return DistanceSquaredTo(rect) < r * r;
    }

    /// <summary>Sticky paddle: put the ball on top of the paddle and attach it.</summary>
    public void AttachToPaddle(Rectangle paddleBounds, float maxOffsetX)
    {
        _position.Y = paddleBounds.Top - GetBounds().Radius;

        float centerX = paddleBounds.Center.X;
        _position.X = MathHelper.Clamp(_position.X, centerX - maxOffsetX, centerX + maxOffsetX);

        _attachStatus = AttachedStatus.ATTACHED;
    }

}