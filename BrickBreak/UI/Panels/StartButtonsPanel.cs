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

        _creditsButton = new AnimatedButton(_GUIatlas);
        _creditsButton.Anchor(Gum.Wireframe.Anchor.BottomLeft);
        _creditsButton.Width = 50;
        _creditsButton.Text = "Credits";
        _creditsButton.Y = -18;
        _creditsButton.Click += TitlePanelManager.HandleCreditsClicked;
        _panel.AddChild(_creditsButton);

        _startButton = new AnimatedButton(_GUIatlas);
        _startButton.Anchor(Gum.Wireframe.Anchor.Bottom);
        _startButton.Y = -18;
        _startButton.Width = 50;
        _startButton.Text = "Start";
        _startButton.Click += TitlePanelManager.HandleStartClicked;
        _panel.AddChild(_startButton);

        _optionsButton = new AnimatedButton(_GUIatlas);
        _optionsButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        _optionsButton.Y = -18;
        _optionsButton.Width = 50;
        _optionsButton.Text = "Options";
        _optionsButton.Click += TitlePanelManager.HandleOptionsClicked;
        _panel.AddChild(_optionsButton);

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