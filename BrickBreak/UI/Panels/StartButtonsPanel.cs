using Microsoft.Xna.Framework;
using MonoGameGum;

namespace BrickBreak.UI;

public class StartButtonsPanel: BasePanel
{
    private AnimatedButton _optionsButton;
    private AnimatedButton _startButton;
    private AnimatedButton _creditsButton;

    private AnimatedButton _backButton;

    public StartButtonsPanel()
    {
        // Create a container to hold all of our buttons
        _panel.Dock(Gum.Wireframe.Dock.Fill);
        _panel.IsVisible = false;
        _panel.AddToRoot();

        _volumeButton.Anchor(Gum.Wireframe.Anchor.TopRight);
        _panel.AddChild(_volumeButton);

        _startButton = new AnimatedButton(_GUIatlas);
        _startButton.Anchor(Gum.Wireframe.Anchor.TopLeft);
        _startButton.X = 10;
        _startButton.Y = 20;
        _startButton.Width = 80;
        _startButton.MaxWidth = 80;
        _startButton.Text = "Start";
        _startButton.Click += TitlePanelManager.HandleStartClicked;
        _panel.AddChild(_startButton);

        _optionsButton = new AnimatedButton(_GUIatlas);
        _optionsButton.Anchor(Gum.Wireframe.Anchor.TopLeft);
        _optionsButton.X = 10;
        _optionsButton.Y = 50;
        _optionsButton.MaxWidth = 80;
        _optionsButton.Width = 80;
        _optionsButton.Text = "Options";
        _optionsButton.Click += TitlePanelManager.HandleOptionsClicked;
        _panel.AddChild(_optionsButton);

        _creditsButton = new AnimatedButton(_GUIatlas);
        _creditsButton.Anchor(Gum.Wireframe.Anchor.TopLeft);
        _creditsButton.MaxWidth = 80;
        _creditsButton.Width = 80;
        _creditsButton.Text = "Credits";
        _creditsButton.X = 10;
        _creditsButton.Y = 80;
        _creditsButton.Click += TitlePanelManager.HandleCreditsClicked;
        _panel.AddChild(_creditsButton);

        _backButton = new AnimatedButton(_GUIatlas);
        _backButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        _backButton.Y = -3;
        _backButton.X = -22;
        _backButton.Width = 25;
        _backButton.Text = "Quit";
        _backButton.ChangeTextColor(Color.Red);
        _backButton.Click += TitlePanelManager.HandleQuitButtonClicked;
        _panel.AddChild(_backButton);
    }

    public void SetStartButtonFocus(bool IsFocused)
    {
        _startButton.IsFocused = IsFocused;
    }

    public new void SetIsVisible(bool isVisible)
    {
        base.SetIsVisible(isVisible);

        _creditsButton.IsFocused = !isVisible;
        _optionsButton.IsFocused = !isVisible;
        _startButton.IsFocused = isVisible;
    }

    // public void Draw()
    // {
    //     if(_panel.IsVisible)
    //     {
            

    //     }

    // }

}