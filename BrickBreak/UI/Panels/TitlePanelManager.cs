using Microsoft.Xna.Framework.Audio;
using MonoGameLibrary;
using BrickBreak.Scenes;
using System;
using BrickBreak.Config;
using BrickBreak.Utility;

namespace BrickBreak.UI;

public class TitlePanelManager
{
    private static TitleScreenButtonsPanel _titleScreenButtonsPanel;
    private static StartButtonsPanel _startButtonsPanel;

    private static OptionsPanel _optionsPanel;
    private static CreditsPanel _creditsPanel;
    private static ControlPanel _controlPanel;

    public static SoundEffect uiSoundEffect = Core.Content.Load<SoundEffect>("audio/Sound effects/Confirm 1");

    public static void LoadContent()
    {
        BasePanel.LoadContent();
        VolumeButton.LoadContent();
        _titleScreenButtonsPanel = new TitleScreenButtonsPanel();
        _startButtonsPanel = new StartButtonsPanel();
        _optionsPanel = new OptionsPanel();
        _creditsPanel = new CreditsPanel();
        _controlPanel = new ControlPanel();
        //_titleScreenButtonsPanel.SetStartButtonFocus(true);
    }

    public static void HandleStartClicked(object sender, EventArgs e)
    {
        Core.ChangeScene(new GameScene(LevelConfig.STARTING_LEVEL));
    }

    public static void HandleOptionsClicked(object sender, EventArgs e)
    {
        // A UI interaction occurred, play the sound effect
        //Goat.playGoatSoundEffect();

        // Set the title panel to be invisible.
        _startButtonsPanel.SetIsVisible(false);

        _controlPanel.SetIsVisible(false);

        // Set the options panel to be visible.
        _optionsPanel.SetIsVisible(true);

    }

    public static void HandleQuitButtonClicked(object sender, EventArgs e)
    {
        Game1.exitGame = true;
    }

    public static void HandleBackButton(object sender, EventArgs e)
    {
        _optionsPanel.SetIsVisible(false);

        _creditsPanel.SetIsVisible(false);

        _startButtonsPanel.SetIsVisible(true);
    }

    public static bool IsTitlePanelVisible()
    {
        return _titleScreenButtonsPanel.IsVisible();
    }

    public static void HandleCreditsClicked(object sender, EventArgs e)
    {
        _startButtonsPanel.SetIsVisible(false);
        _creditsPanel.SetIsVisible(true);
    }

    public static void HandleControl(object sender, EventArgs e)
    {
        _optionsPanel.SetIsVisible(false);
        _controlPanel.SetIsVisible(true);
    }

    public static void DrawTitle()
    {
        _titleScreenButtonsPanel.DrawTitle();
    }

    public static void DrawPressText()
    {
        _titleScreenButtonsPanel.DrawPressText();
    }

    public static void Update()
    {
        if(_titleScreenButtonsPanel.IsVisible() && InputState.IsShootingPressed())
        {
            _titleScreenButtonsPanel.SetIsVisible(false);
            _startButtonsPanel.SetIsVisible(true);
        }
    }

}