using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Content;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Scenes;
using System.Collections.Generic;
using BrickBreak.UI;
using MonoGameGum;
using BrickBreak.GameObjects;
using BrickBreak.Config;
using BrickBreak.Utility;
using BrickBreak.Backgrounds;

namespace BrickBreak.Scenes;

public class GameScene : Scene
{
    private enum GameState
    {
        Playing,
        Paused
    }

    private Paddle _paddle;

    private Rectangle _roomBounds;

    // The SpriteFont Description used to draw text.
    private SpriteFont _font;

    // Tracks the players score.
    private int _score;

    private GameSceneUI _ui;

    private GameState _state;

    // The color swap shader material.  
    private Material _colorSwapMaterial;

    // The amount of saturation to provide the grayscale shader effect.
    private float _saturation = 1.0f;

    // The speed of the fade to grayscale effect.
    private const float FADE_SPEED = 0.02f;

    private List<Background> _levelBackground;

    private Random _platformRand;

    private Vector2 lastGenPlatformCoord;

    private List<Brick> _bricks;

    private int _currentLevelIndex;

    private const int SCORE_LEVEL = 100;
    private const int LOST_BALL_SCORE = 20;

    private Texture2D _colorMap;

    private RedColorMap _bricksColorMap;

    private TimeSpan _lastBallPaddleCollTime;
    private double _blinkTimerPaddleMs = 0;

    private SpriteCamera3d _camera;

    // Defines the tilemap to draw.
    private Tilemap _tilemap;

    private TimeSpan _pausedTime;
    private TimeSpan _lastStartPause;

    private List<Smoke> _smokeAnimations;
    private List<CollisionString> _collStr;

    private float _shakeTimerMs = 0.0f;
    private const float SHAKE_TIME_MS = 100.0f;
    private const float SHAKE_RANGE_MAX = 20f;
    private const float SHAKE_RANGE_MIN = -20f;

    private Random _randomOffset;

    public GameScene(int startingLevel)
    {
        _currentLevelIndex = startingLevel;
    }

    public override void Initialize()
    {

        base.Initialize();

        // During the game scene, we want to disable exit on escape. Instead,
        // the escape key will be used to return back to the title screen
        Core.ExitOnEscape = false;

        // Rectangle screenBounds = Core.GraphicsDevice.PresentationParameters.Bounds;

        // // //_roomBounds = Core.GraphicsDevice.PresentationParameters.Bounds;
        // _roomBounds = new Rectangle(
        //     (int)_tilemap.TileWidth,
        //     (int)_tilemap.TileHeight,
        //     screenBounds.Width - (int)_tilemap.TileWidth * 2,
        //     screenBounds.Height - (int)_tilemap.TileHeight * 2
        // );

        // _roomBounds.Inflate(-_tilemap.TileWidth, -_tilemap.TileHeight);

        // Create any UI elements from the root element created in previous
        // scenes.
        GumService.Default.Root.Children.Clear();

        // Initialize the user interface for the game scene.
        InitializeUI();

        // Initialize a new game to be played.
        InitializeNewGame();

        //_pausedTime = TimeSpan.Zero;
        //_lastStartPause = TimeSpan.Zero;

    }

    private void InitializeUI()
    {
        // Clear out any previous UI element incase we came here
        // from a different scene.
        GumService.Default.Root.Children.Clear();

        // Create the game scene ui instance.
        _ui = new GameSceneUI();
        _ui.UpdateLivesText(Paddle.getLives());

        // Subscribe to the events from the game scene ui.
        _ui.ResumeButtonClick += OnResumeButtonClicked;
        _ui.QuitButtonClick += OnQuitButtonClicked;
    }

    // TODO complete implementation
    private void InitializeNewGame()
    {
        _state = GameState.Playing;
    }

    private void OnResumeButtonClicked(object sender, EventArgs args)
    {
        // Change the game state back to playing.
        //_state = GameState.Playing;
        TogglePause();
    }

    private void OnQuitButtonClicked(object sender, EventArgs args)
    {
        // Player has chosen to quit, so return back to the title scene.
        Core.ChangeScene(new TitleScene());
    }

    public override void LoadContent()
    {
        try
        {
            MusicPlayer.Play("audio/Music/GameMusic");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load theme music: {ex.Message}");
        }

        // Create the tilemap from the XML configuration file.
        _tilemap = Tilemap.FromFile(Content, "images/Tilemap/border_tilemap.xml");
        _tilemap.Scale = new Vector2(4.0f, 4.0f);

        Rectangle screenBounds = Core.GraphicsDevice.PresentationParameters.Bounds;

        _roomBounds = new Rectangle(
            (int)(_tilemap.TileWidth * 1f),
            (int)(_tilemap.TileHeight * 1f),
            screenBounds.Width - (int)(_tilemap.TileWidth * 2f),
            screenBounds.Height
        );

        Ball.setRoomBounds(_roomBounds);

        _paddle = new Paddle(_roomBounds);
        _paddle.LoadContent();

        Ball.LoadContent();
        Brick.LoadContent();
        CollectibleHandler.LoadContent();
        Smoke.LoadContent();
        CollisionString.LoadContent();

        _bricks = new List<Brick>();
        _smokeAnimations = new List<Smoke>();
        _collStr = new List<CollisionString>();
        _randomOffset = new Random();

        float initialPlatformPosY = Core.GraphicsDevice.PresentationParameters.BackBufferHeight * 0.5f;
        float initialPlatformPosX = Core.GraphicsDevice.PresentationParameters.BackBufferWidth * 0.1f;
        Vector2 initialPlatformPos = new Vector2(initialPlatformPosX, initialPlatformPosY);

        BallsHandler.LoadContent();

        _platformRand = new Random();

        lastGenPlatformCoord = initialPlatformPos + new Vector2(400.0f, -250.0f);

        LoadLevel(LevelRegistry.AllLevels[_currentLevelIndex]);

        // Load the font
        _font = Content.Load<SpriteFont>("fonts/mountain_and_nature/Mountain_and_Nature_small");

        // Load the colorSwap material
        _colorSwapMaterial = Content.WatchMaterial("effects/colorSwapEffect");
        _colorSwapMaterial.IsDebugVisible = false;

        _colorMap = Core.Content.Load<Texture2D>("images/effects/color-map-1");
        _bricksColorMap = new RedColorMap();

        _bricksColorMap.SetColorsByRedValue(new Dictionary<int, Color>
        {
            // main color
            [97] = Color.Blue,
            [64] = Color.DarkBlue
        }, false);

        _colorSwapMaterial.SetParameter("ColorMap", _bricksColorMap.ColorMap);
        _camera = new SpriteCamera3d();
        _colorSwapMaterial.SetParameter("MatrixTransform", _camera.CalculateMatrixTransform());
        _colorSwapMaterial.SetParameter("ScreenSize", new Vector2(Core.GraphicsDevice.Viewport.Width, Core.GraphicsDevice.Viewport.Height));
    }

    public override void Update(GameTime gameTime)
    {
        InputState.readInput();

        // Update the colorSwap material if it was changed
        _colorSwapMaterial.Update();

        // float paddlePosX = _paddle.getPosition().X;
        // if(paddlePosX > Core.GraphicsDevice.Viewport.Width * 0.75f)
        // {
        //     paddlePosX = Core.GraphicsDevice.Viewport.Width * 0.75f;
        // }
        // else if(paddlePosX < Core.GraphicsDevice.Viewport.Width * 0.25f)
        // {
        //     paddlePosX = Core.GraphicsDevice.Viewport.Width * 0.25f;
        // }

        // var spinAmount = paddlePosX / (float)Core.GraphicsDevice.Viewport.Width;
        // spinAmount = MathHelper.SmoothStep(-.1f, .1f, spinAmount);
        // _colorSwapMaterial.SetParameter("SpinAmount", spinAmount);

        // Ensure the UI is always updated.
        _ui.Update(gameTime);

        if (_state != GameState.Playing)
        {
            // The game is in either a paused or game over state, so
            // gradually decrease the saturation to create the fading grayscale.
            _saturation = Math.Max(0.0f, _saturation - FADE_SPEED);

        }
        else
        {
            _saturation = 1.0f;
        }

        // If the pause button is pressed, toggle the pause state. TODO implement GameController
        if(Core.Input.Keyboard.WasKeyJustPressed(Keys.Escape) || Core.Input.GamePads[(int)PlayerIndex.One].WasButtonJustPressed(Buttons.Start))
        {
            TogglePause();
        }

        // At this point, if the game is paused, just return back early.
        if (_state == GameState.Paused)
        {
            return;
        }

        Paddle.Update(gameTime);

        BallsHandler.Update(gameTime);

        CollectibleHandler.Update(gameTime);

        if(_shakeTimerMs > 0)
        {
            float deltaMs = gameTime.ElapsedGameTime.Microseconds;
            _shakeTimerMs -= deltaMs;
            if(_shakeTimerMs <= 0)
            {
                _shakeTimerMs = 0;
            }
        }

        CollisionChecks(gameTime);

        _bricks.RemoveAll(brick => brick.IsToRemove());
        BallsHandler.RemoveBalls();
        _ui.UpdateLivesText(Paddle.getLives());

        InputState.updatePrevInputState();

        if((BallsHandler.GetBallsCount() == 0) && (_paddle.isDead() == false))
        {
            BallsHandler.AddBall(new Ball(Paddle.getPosition(), Paddle.getBounds().Height, Paddle.getDirection(), AttachedStatus.ATTACHED));
        }

        checkChangeScene();

        foreach(Background bg in _levelBackground)
        {
            bg.Update(gameTime);
        }

        foreach(Smoke smoke in _smokeAnimations)
        {
            smoke.Update(gameTime);
        }

        _smokeAnimations.RemoveAll(smoke => smoke.isAnimationComplete());

        foreach(CollisionString str in _collStr)
        {
            str.Update(gameTime);
        }
        _collStr.RemoveAll(str => str.IsComplete());

    }

    private void TogglePause()
    {
        if (_state == GameState.Paused)
        {
            Core.Audio.ResumeAudio();

            // We're now unpausing the game, so hide the pause panel.
            _ui.HidePausePanel();

            // And set the state back to playing.
            _state = GameState.Playing;

            //_lastStartPause = gameTime.ElapsedGameTime;
        }
        else
        {
            Core.Audio.PauseAudio();

            // We're now pausing the game, so show the pause panel.
            _ui.ShowPausePanel();

            // And set the state to paused.
            _state = GameState.Paused;

            // Set the grayscale effect saturation to 1.0f
            _saturation = 1.0f;

            //_pausedTime += gameTime.ElapsedGameTime - _lastStartPause;
        }
    }

    private void CollisionChecks(GameTime gameTime)
    {
        Rectangle paddleBounds = Paddle.getBounds();

        List<Ball> balls = BallsHandler.GetBalls();

        foreach(Ball ball in balls)
        {
            bool paddleBallCollision = false;
            if(ball.getAttachedStatus() == AttachedStatus.FREE)
            {
                Circle ballBounds = ball.GetBounds();

                /*Balls - paddle collision*/
                bool collision = false;
                PartCollided sideColl = PartCollided.NONE;
                (collision, sideColl) = MathFunctions.AreIntersecting(ballBounds, paddleBounds);

                if(collision && (ball.getPosition().Y < paddleBounds.Y))
                {
                    paddleBallCollision = true;
                    Vector2 ballPosition = ball.getPosition();
                    if(Paddle.isSitcky())
                    {
                        ball.Attach();
                        bool posChanged = false;
                        if(ballBounds.Bottom > paddleBounds.Top)
                        {
                            ballPosition.Y -= ballBounds.Bottom - paddleBounds.Top;
                            posChanged = true;
                        }
                        if(ballBounds.Left < paddleBounds.Right && ballBounds.Right > paddleBounds.Right)
                        {
                            ballPosition.X += paddleBounds.Right - ballBounds.Left;
                            posChanged = true;
                        }
                        if(ballBounds.Right > paddleBounds.Left && ballBounds.Left < ballBounds.Left)
                        {
                            ballPosition.X -= ballBounds.Right - paddleBounds.Left;
                            posChanged = true;
                        }
                        if(posChanged == true)
                        {
                            float distanceX = Math.Abs(ballPosition.X - Paddle.getPosition().X);
                            float clampingXFactor = Paddle.getClampingXFactor();
                            if(distanceX > clampingXFactor)
                            {
                                if(ballPosition.X > Paddle.getPosition().X)
                                {
                                    ballPosition.X = Paddle.getPosition().X + clampingXFactor;
                                }
                                else
                                {
                                    ballPosition.X = Paddle.getPosition().X - clampingXFactor;
                                }
                            }
                            ball.setPosition(ballPosition);
                        }
                    }
                    else
                    {
                        ball.CalculateBallBounce(paddleBounds, true);
                        _lastBallPaddleCollTime = gameTime.TotalGameTime;
                        //_pausedTime = TimeSpan.Zero;
                        _smokeAnimations.Add(new Smoke(ballPosition));
                        _paddle.startTweenScale();
                        Vector2 collStrPos = new(ballPosition.X, ball.GetBounds().Top);
                        _collStr.Add(new CollisionString("Pow", collStrPos, Color.White, true));
                    }
                }

                /*Balls - Bricks collision*/
                foreach(Brick brick in _bricks)
                {
                    Rectangle brickBounds = brick.GetBounds();

                    if(!brick.IsToRemove())
                    {
                        collision = false;
                        sideColl = PartCollided.NONE;
                        (collision, sideColl) = MathFunctions.AreIntersecting(ballBounds, brickBounds);

                        if (collision)
                        {
                            int ScoreToAdd = 0;
                            if(ball.IsFire())
                            {
                                ScoreToAdd += brick.RemoveBrick();
                            }
                            else
                            {
                                ball.CalculateBallBounce(brickBounds);
                                ScoreToAdd += brick.IsHit();
                                _smokeAnimations.Add(new Smoke(ball.getPosition()));
                                _shakeTimerMs = SHAKE_TIME_MS;
                            }

                            _score += ScoreToAdd;
                            Vector2 scoreStrPos = new(ball.getPosition().X, ball.GetBounds().Top);
                            Color colorStrScore = Color.Green;
                            switch(ScoreToAdd)
                            {
                                case 10:
                                colorStrScore = Color.Yellow;
                                break;
                                case 20:
                                colorStrScore = Color.Red;
                                break;
                            }
                            _collStr.Add(new CollisionString(ScoreToAdd.ToString(), scoreStrPos, colorStrScore, false));
                            _ui.UpdateScoreText(_score);
                            if(brick.IsToRemove())
                            {
                                Vector2 position = brick.GetPosition();
                                Vector2 genPosition = new(position.X, position.Y + brickBounds.Height);
                                CollectibleHandler.GenerateCollectible(genPosition);
                            }

                            if(ball.IsFire() == false)
                            {
                                break;
                            }

                        }
                    }
                }
            //}
        //}

        /*Balls - walls collision*/
        //foreach(Ball ball in _balls)
        //{ /*Balls - walls collision*/
            // if(ball.getAttachedStatus() == AttachedStatus.FREE)
            // {
                //Circle ballBounds = ball.GetBounds();

                if (ballBounds.Top < _roomBounds.Top)
                {
                    ball.Bounce(Vector2.UnitY);
                    _smokeAnimations.Add(new Smoke(ball.getPosition()));
                }
                else if (ballBounds.Bottom > _roomBounds.Bottom)
                {
                    ball.toRemove = true;
                    // if(BallsHandler.GetBallsCount() == 0)
                    // {
                    //     int paddleLives = _paddle.getLives();
                    //     paddleLives--;
                    //     _paddle.setLives(paddleLives);
                    //     _ui.UpdateLivesText(paddleLives);
                    // }
                    _score -= LOST_BALL_SCORE;
                    if(_score < 0)
                        _score = 0;
                    _ui.UpdateScoreText(_score);
                }

                if (ballBounds.Left < _roomBounds.Left)
                {
                    ball.Bounce(Vector2.UnitX);
                    _smokeAnimations.Add(new Smoke(ball.getPosition()));
                }
                else if (ballBounds.Right > _roomBounds.Right)
                {
                    ball.Bounce(-Vector2.UnitX);
                    _smokeAnimations.Add(new Smoke(ball.getPosition()));
                }

                /* Avoid ball entering in tilemap */
                if(paddleBallCollision)
                {
                    Vector2 ballPos = ball.getPosition();
                    bool posChanged = false;
                    // Check if ball is inside tilemap
                    if(ballBounds.Right < _roomBounds.Left)
                    {
                        ballPos.X = _roomBounds.Left + ballBounds.Radius;
                        posChanged = true;
                    }
                    else if(ballBounds.Left> _roomBounds.Right)
                    {
                        ballPos.X = _roomBounds.Right - ballBounds.Radius;
                        posChanged = true;
                    }
                    if(posChanged)
                    {
                        ballPos.Y -= ballBounds.Radius * 2;
                    }
                    ball.setPosition(ballPos);
                }
            }
            
        }

        /* Paddle - Collectible collision */
        collectibleType collectibleCollided = CollectibleHandler.CheckPaddleCollision(paddleBounds);

        if(collectibleCollided != collectibleType.NONE)
        {
            _paddle.hitPowerUp(collectibleCollided);
        }

    }

    public override void Draw(GameTime gameTime)
    {
        float offSetX = 0.0f;
        float offSetY = 0.0f;
        if(_shakeTimerMs > 0)
        {
            offSetX = (float)_randomOffset.NextDouble() * (SHAKE_RANGE_MAX - SHAKE_RANGE_MIN) + SHAKE_RANGE_MIN;
            offSetY = (float)_randomOffset.NextDouble() * (SHAKE_RANGE_MAX - SHAKE_RANGE_MIN) + SHAKE_RANGE_MIN;
        }

        Core.GraphicsDevice.Clear(new Color(57, 120, 168));

        _colorSwapMaterial.SetParameter("Saturation", _saturation);

        SpriteSortMode spriteSortMode = SpriteSortMode.Immediate;

        if (_state != GameState.Playing)
        {
            spriteSortMode = SpriteSortMode.Deferred;
            offSetX = 0.0f;
            offSetY = 0.0f;
        }

        // Draw the background and tilemap
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateTranslation(offSetX, offSetY, 0.0f));

        foreach (var layer in _levelBackground)
        {
            // Far layers first, near layers last
            layer.Draw(Color.White * 0.5f);
        }
        _tilemap.DrawBorder(Core.SpriteBatch);

        Core.SpriteBatch.End();

        Core.SpriteBatch.Begin( samplerState: SamplerState.PointClamp,
                                sortMode: spriteSortMode);

        BallsHandler.Draw();

        foreach(CollisionString str in _collStr)
        {
            str.Draw();
        }

        Core.SpriteBatch.End();

        // Begin the sprite batch to prepare for rendering.
        Core.SpriteBatch.Begin( samplerState: SamplerState.PointClamp,
                                sortMode: spriteSortMode,
                                effect: _colorSwapMaterial.Effect, transformMatrix: Matrix.CreateTranslation(offSetX, offSetY, 0.0f));

        // Update the colorMap
        _colorSwapMaterial.SetParameter("ColorMap", _colorMap);

        foreach(Brick brick in _bricks)
        {
            brick.Draw();
        }

        foreach(Smoke smoke in _smokeAnimations)
        {
            smoke.Draw();
        }

        // Draw lives sprite
        int roomWidth = Core.GraphicsDevice.PresentationParameters.BackBufferWidth;
        float distanceFromTopWall = 13.0f;
        float xOffset = 60.0f;
        Vector2 livesSpritePosition = new Vector2(roomWidth * 0.5f - xOffset, distanceFromTopWall);

        Texture2D livesSprite = CollectibleHandler._livesSprite;
        Core.SpriteBatch.Draw(livesSprite, livesSpritePosition, livesSprite.Bounds, Color.White, 0.0f, Vector2.Zero, new Vector2(1.5f, 1.5f), SpriteEffects.None, 0.0f);

        _paddle.Draw
        (
            () =>
            {

                if (_state != GameState.Paused)
                {

                    // const int flashTimeMs = 1000;
                    // const int blinkIntervalMs = 100;
                    // double delta = gameTime.ElapsedGameTime.TotalMilliseconds;
                    // Texture2D map = _colorMap;
                    // var elapsedMs = gameTime.TotalGameTime.TotalMilliseconds - _pausedTime.TotalMilliseconds - _lastBallPaddleCollTime.TotalMilliseconds;
                    // var intervalsAgo = (int)(elapsedMs / flashTimeMs);

                    // if(elapsedMs < flashTimeMs)
                    // {
                    //     _blinkTimerPaddleMs += delta;

                    //     if(_blinkTimerPaddleMs >= blinkIntervalMs)
                    //     {
                    //         map = _bricksColorMap.ColorMap;
                    //         _blinkTimerPaddleMs = 0;
                    //     }
                    // }

                    // _colorSwapMaterial.SetParameter("ColorMap", map);
                }
            }
        );

        CollectibleHandler.Draw();

        // Always end the sprite batch when finished.
        Core.SpriteBatch.End();

        // Draw the UI.
        _ui.Draw();

        base.Draw(gameTime);
    }

    private void LoadLevel(LevelConfig config)
    {
//        _balls.Clear();
        _bricks.Clear();
        CollectibleHandler.ResetMarbleBag();

        foreach(var row in config.Bricks)
        {
            foreach(var brickSpawn in row)
            {
                _bricks.Add(new Brick(brickSpawn.Color, brickSpawn.Type, NumCollisions.THREE, brickSpawn.Position));
            }
        }

        List<Texture2D> texturesBG = new List<Texture2D>();

        _levelBackground = [];

        foreach(var bgStrSpeed in config.bgDict)
        {
            _levelBackground.Add(new(Content.Load<Texture2D>(bgStrSpeed.Key), bgStrSpeed.Value));
        }

    }

    private void checkChangeScene()
    {
        if(_bricks.Count == 0)
        {
            _score -= _ui.getTimer();
            if(_score < 0)
                _score = 0;
            _score += SCORE_LEVEL;
            _ui.UpdateScoreText(_score);
            _currentLevelIndex++;
            if(_currentLevelIndex >= LevelRegistry.AllLevels.Count)
            {
                Core.ChangeScene(new GameOver(_score));
            }
            else
            {
                _ui.resetTimer();
                LoadLevel(LevelRegistry.AllLevels[_currentLevelIndex]);
            }
        }

        if(_paddle.isDead())
        {
            Paddle.ResetPowerUpTimers();
            BallsHandler.ResetPowerUpTimers();
            Core.ChangeScene(new GameOver(_score));
        }
    }

    // private Vector2 getShakeOffset(GameTime gameTime)
    // {
    //     Vector2 offset = new Vector2(0,0);
    //     if (_shakeViewport)
    //     {
    //         offset = new Vector2((float)(Math.Sin(shakeStartAngle) * shakeRadius), (float)(Math.Cos(shakeStartAngle) * shakeRadius));
    //         float shakeRadius -= 0.25f;
    //         shakeStartAngle += (150 + rand.Next(60));
    //         if (gameTime.TotalGameTime.TotalSeconds - shakeStart.TotalSeconds > 2 || shakeRadius <= 0)
    //         {
    //             _shakeViewport = false;
    //         }
    //     }
    //     return offset;
    // }

}
