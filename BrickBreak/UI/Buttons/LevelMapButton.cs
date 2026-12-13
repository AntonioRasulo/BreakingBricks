using BrickBreak.Utility;
using BrickBreak.Scenes;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Forms.DefaultVisuals.V3;
using Gum.Managers;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using MonoGameGum.GueDeriving;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace BrickBreak.UI;

public class LevelMapButton: Button
{
    private static double _lastSoundTime = -1;

    private static Texture2D _circleDisabled;
    private static Texture2D _circleNoStars;
    private static Texture2D _circleBronze;
    private static Texture2D _circleSilver;
    private static Texture2D _circleGold;
    private static Texture2D _starEmpty;
    private static Texture2D _starFull;
    private static Texture2D _zeroStarFull;
    private static Texture2D _oneStarFull;
    private static Texture2D _twoStarFull;
    private static Texture2D _threeStarFull;

    private int _level;

    private readonly static float SIZE = 16f;
    private const float ICON_NORMAL = 100f;
    private const float ICON_FOCUS = 110f;

    private List<LevelMapDotPath> _dotPaths;

    private readonly static Color ACTIVE_COLOR = Color.White;
    private readonly static Color INACTIVE_COLOR = Color.LightGray;

    public LevelMapButton(Vector2 position, List<Vector2> positionDotsMap, int level)
    {
        _level = level;

        ButtonVisual buttonVisual = (ButtonVisual)Visual;
        // Width is relative to children with extra padding, height is fixed
        buttonVisual.Height = SIZE;
        buttonVisual.HeightUnits = DimensionUnitType.Absolute;
        buttonVisual.Width = SIZE;
        buttonVisual.WidthUnits = DimensionUnitType.Absolute;
        buttonVisual.Background.Visible = false;

        SpriteRuntime icon = new SpriteRuntime();
        icon.Texture = _circleDisabled;
        icon.TextureAddress = TextureAddress.EntireTexture;
        icon.Width = ICON_NORMAL;
        icon.WidthUnits = DimensionUnitType.PercentageOfParent;
        icon.Height = ICON_NORMAL;
        icon.HeightUnits = DimensionUnitType.PercentageOfParent;
        // Keep the icon centred so it grows evenly
        icon.XUnits = Gum.Converters.GeneralUnitType.PixelsFromMiddle;
        icon.YUnits = Gum.Converters.GeneralUnitType.PixelsFromMiddle;
        icon.XOrigin = RenderingLibrary.Graphics.HorizontalAlignment.Center;
        icon.YOrigin = RenderingLibrary.Graphics.VerticalAlignment.Center;
        buttonVisual.AddChild(icon);

        _dotPaths = [];

        foreach(Vector2 dotPosition in positionDotsMap)
        {
            _dotPaths.Add(new LevelMapDotPath(dotPosition.X, dotPosition.Y));
        }

        var states = buttonVisual.States;
        states.Enabled.Apply = () => SetLook(ICON_NORMAL, INACTIVE_COLOR, icon);
        states.Highlighted.Apply = () => SetLook(ICON_FOCUS, ACTIVE_COLOR, icon);        // mouse hover
        states.Focused.Apply = () => SetLook(ICON_FOCUS, ACTIVE_COLOR, icon);            // keyboard/gamepad
        states.HighlightedFocused.Apply = () => SetLook(ICON_FOCUS, ACTIVE_COLOR, icon);
        states.Pushed.Apply = () => SetLook(ICON_NORMAL, ACTIVE_COLOR, icon);
        states.Disabled.Apply = () => SetLook(ICON_NORMAL, INACTIVE_COLOR, icon);
        states.DisabledFocused.Apply = () => SetLook(ICON_NORMAL, INACTIVE_COLOR, icon);

        SetLook(ICON_NORMAL, INACTIVE_COLOR, icon);


        Text = "";
        X = position.X;
        Y = position.Y;

        Click += GoToLevel;

        // GotFocus += FocusButton;
        // LostFocus += UnfocusButton;
    }

    public static void LoadContent()
    {
        _circleDisabled = Core.Content.Load<Texture2D>("images/LevelMaps/UI/circleDisabled");
        _circleNoStars = Core.Content.Load<Texture2D>("images/LevelMaps/UI/circleNoStars");
        _circleBronze = Core.Content.Load<Texture2D>("images/LevelMaps/UI/circleBronze");
        _circleSilver = Core.Content.Load<Texture2D>("images/LevelMaps/UI/circleSilver");
        _circleGold = Core.Content.Load<Texture2D>("images/LevelMaps/UI/circleGold");
        _starEmpty = Core.Content.Load<Texture2D>("images/LevelMaps/UI/StarEmpty");
        _starFull = Core.Content.Load<Texture2D>("images/LevelMaps/UI/StarFull");
        _zeroStarFull = Core.Content.Load<Texture2D>("images/LevelMaps/UI/ZeroStarsFull");
        _oneStarFull = Core.Content.Load<Texture2D>("images/LevelMaps/UI/OneStarsFull");
        _twoStarFull = Core.Content.Load<Texture2D>("images/LevelMaps/UI/TwoStarsFull");
        _threeStarFull = Core.Content.Load<Texture2D>("images/LevelMaps/UI/ThreeStarsFull");
    }

    private void GoToLevel(object sender, EventArgs e)
    {
        Core.ChangeScene(new GameScene(_level));
        FocusButton();
    }

    private void FocusButton()
    {
        double now = Environment.TickCount64 / 1000.0;

        // Ignore duplicate triggers within 50ms (same frame / same interaction)
        if (now - _lastSoundTime < 0.05)
            return;

        _lastSoundTime = now;

        foreach(LevelMapDotPath mapDot in _dotPaths)
        {
            mapDot.ChangeStatus(DotPathStatus.ENABLED);
        }

        Core.Audio.PlaySoundEffect(TitlePanelManager.uiSoundEffect, (float)MathFunctions.NextDouble(-1.0f, 1.0f));
    }

    private void UnfocusButton()
    {
        foreach(LevelMapDotPath mapDot in _dotPaths)
        {
            mapDot.ChangeStatus(DotPathStatus.DISABLED);
        }
    }

    private void SetLook(float size, Color color, SpriteRuntime icon)
    {
        icon.Width = size;     // percent of the button
        icon.Height = size;
        icon.Color = color;
        if(color == ACTIVE_COLOR)
        {
            FocusButton();
        }
        else if (color == INACTIVE_COLOR)
        {
            UnfocusButton();
        }
    }

    public void Draw()
    {
        foreach(LevelMapDotPath dot in _dotPaths)
        {
            dot.Draw();
        }
    }

}