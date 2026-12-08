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

    public static Texture2D whiteTexture;

    public static Animation _fireAnimation;

    private Vector2 SCALE = new Vector2(0.03f, 0.03f);
    private Vector2 FIRE_SCALE = new Vector2(1.5f, 1.5f);

    public bool toRemove {get; set;}

    private AttachedStatus _attachStatus;

    private static bool _detach = false;
    
    private static Rectangle _roomBounds;

    private static bool _isFire;

    private static SoundEffect _bounceSound;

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

    public void Bounce(Vector2 normal, bool fromPaddle = false, float angle = 45)
    {
        Core.Audio.PlaySoundEffect(_bounceSound, 0.8f, (float)MathFunctions.NextDouble(-1.0f, 1.0f));

        if(fromPaddle && angle !=45)
        {
            angle -= (float)MathFunctions.AngleBetweenVectors(Vector2.UnitX, _velocity);
            _velocity.Rotate((float)((Math.PI * angle)/180));
        }

        // Normalize before reflecting
        normal.Normalize();

        // Apply reflection based on the normal.
        _velocity = Vector2.Reflect(_velocity, normal);

        calculateNewPosition();

        SetFireAnimationRotation();

    }

    private void calculateNewPosition(float moveFactor = 1.0f)
    {
        Vector2 newPosition = _position;

        //Adjust the position based on the normal to prevent sticking to walls.
        if(_velocity.Y != 0)
        {
            newPosition.Y += _velocity.Y /Math.Abs(_velocity.Y) * moveFactor * (_ballSprite.Height * 0.5f);
        }

        if(_velocity.X != 0)
        {
            newPosition.X += _velocity.X /Math.Abs(_velocity.X)  * moveFactor * (_ballSprite.Height * 0.5f);
        }

        // Apply the new position
        _position = Vector2.Lerp(_position, newPosition, 0.5f);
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

                _velocity = new Vector2(directionX, -1) * _movementSpeed;

                _attachStatus = AttachedStatus.FREE;
                SetFireAnimationRotation();
            }

            if(_detach)
            {
                _attachStatus = AttachedStatus.FREE;
                CalculateBallBounce(Paddle.getBounds(), true);
            }
        }

        if(_attachStatus == AttachedStatus.FREE)
        {
            if(Paddle.isMagnetic() && _velocity.Y > 0f)
            {
                Vector2 PaddlePos = Paddle.getPosition();

                Vector2 direction = PaddlePos - _position;
                float distance = direction.Length();
                direction.Normalize();
                _position += direction * _movementSpeed;

            }
            else
            {
                _position += _velocity;
            }
        }

        if(_isFire)
        {
            _fireAnimatedSprite.Update(gameTime);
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

    public Rectangle GetRectangleBounds()
    {
        Rectangle bounds = new Rectangle(
            (int)(_position.X - _ballSprite.Width*0.5f),
            (int)(_position.Y - _ballSprite.Height*0.5f),
            (int)_ballSprite.Width,
            (int)_ballSprite.Height
        );

        return bounds;
    }

    public void CalculateBallBounce(Rectangle paddleBounds, bool isPaddle = false)
    {
        float normalX = 0f;
        float normalY = 0f;
        bool insidePaddle = false;

        while(normalX ==0 && normalY==0)
        {
            float ballCenterX = _position.X;
            float ballCenterY = _position.Y;

            if (ballCenterY < paddleBounds.Top)
            {
                normalY = -1f;
            }
            else if (ballCenterY > paddleBounds.Bottom)
            {
                normalY = 1f;
            }

            if (ballCenterX > paddleBounds.Right)
            {
                normalX = 1f;
            }
            else if (ballCenterX < paddleBounds.Left)
            {
                normalX = -1f;
            }

            if(normalX != 0 || normalY != 0)
            {
                break;
            }

            if(isPaddle)
            {
                _position.Y = paddleBounds.Top - _ballSprite.Height * 0.5f;
                if(_position.X > paddleBounds.Center.X)
                {
                    _position.X = paddleBounds.Right + _ballSprite.Width * 0.5f;
                }
                else
                {
                    _position.X = paddleBounds.Left - _ballSprite.Width * 0.5f;
                }

                normalY = -1;
                insidePaddle = true;
            }
            else
            {
                while (isBallInside(paddleBounds, _position))
                {

                    if (_velocity.X != 0)
                    {
                        _position.X += -(_velocity.X / Math.Abs(_velocity.X)) * _ballSprite.Width /** 0.5f*/;
                    }

                    if (_velocity.Y != 0)
                    {
                        _position.Y += -(_velocity.Y / Math.Abs(_velocity.Y)) * _ballSprite.Height /** 0.5f*/;
                    }

                }
            }

        }

        Vector2 normal = new Vector2(normalX, normalY);

        if(normalX != 0 && normalY != 0 && isPaddle == false)
        {
            _velocity.X = Math.Abs(_velocity.X) * normal.X / Math.Abs(normal.X);
            _velocity.Y = Math.Abs(_velocity.Y) * normal.Y / Math.Abs(normal.Y);
            calculateNewPosition();
        }
        else if (isPaddle == true && insidePaddle == false)
        {
            float paddleSize = paddleBounds.Width; //204 when normal
            float paddleX = paddleBounds.X + paddleBounds.Width * 0.5f;
            float xDist = Math.Abs(_position.X - paddleX);
            float minThresh = (paddleSize * 10) / 100;
            float stdAngle = 45.0f;
            float minAngle = 30.0f;
            float halfPad = paddleSize * 0.5f;
            float maxAngle = 80.0f;
            float retAngle = stdAngle;

            // 30 + (30 * ((sogliaMinima-xDist))/(soglia - halfPad) <-- formula
            if(xDist >= minThresh)
            {
                float numAngle = (maxAngle - minAngle) * (minThresh - xDist);
                float denAngle = (minThresh - halfPad);
                retAngle = minAngle + numAngle / denAngle;
            }

            if (minThresh < paddleX - _position.X && retAngle != 45)
            {
                retAngle += 90;
            }

            Bounce(normal, true, retAngle);

        }
        else if (insidePaddle)
        {
            if(_position.X > paddleBounds.X)
            {
                _velocity = new Vector2(_movementSpeed, -_movementSpeed);
            }
            else
            {
                _velocity = new Vector2(-_movementSpeed, -_movementSpeed);
            }

        }
        else
        {
            Bounce(normal);
        }
    }

    private bool isBallInside(Rectangle paddleBounds, Vector2 position)
    {
        float ballX = position.X;
        float ballY = position.Y;
        if(ballX < paddleBounds.Right && ballX > paddleBounds.Left && ballY > paddleBounds.Top && ballY < paddleBounds.Bottom)
        {
            return true;
        }
        return false;
    }

    public AttachedStatus getAttachedStatus()
    {
        return _attachStatus;
    }

    public Vector2 getPosition()
    {
        return _position;
    }

    public void setPosition(Vector2 position)
    {
        _position = position;
    }

    public void Attach()
    {
        _attachStatus = AttachedStatus.ATTACHED;
        SetFireAnimationRotation();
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

    public Vector2 getDirection()
    {
        return new Vector2(_velocity.X / Math.Abs(_velocity.X), _velocity.Y / Math.Abs(_velocity.Y));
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
        if(_isFire == true)
        {
            if(_attachStatus == AttachedStatus.FREE)
            {
                float fireSpriteAngle = (float)MathFunctions.AngleBetweenVectors(Vector2.UnitX, _velocity);
                fireSpriteAngle -= 90.0f;
                fireSpriteAngle = (float)((Math.PI * fireSpriteAngle)/180);

                _fireAnimatedSprite.Rotation = fireSpriteAngle;
            }
            else
            {
                _fireAnimatedSprite.Rotation = 0.0f;
            }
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
        newBall.SetFireAnimationRotation();
        return newBall;
    }

    private bool HeadsIntoWall(Vector2 velocity)
    {
        float margin = _ballSprite.Width * 3;

        return (velocity.X < 0 && _position.X - _roomBounds.Left < margin)
            || (velocity.X > 0 && _roomBounds.Right - _position.X < margin)
            || (velocity.Y < 0 && _position.Y - _roomBounds.Top < margin);
    }

}