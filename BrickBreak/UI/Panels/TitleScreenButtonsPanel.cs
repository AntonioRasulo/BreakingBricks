using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameGum;
using MonoGameLibrary;

namespace BrickBreak.UI;

public class TitleScreenButtonsPanel : BasePanel
{

    private const string TITLE_TEXT = "Brick\nBreak";

    private const string PRESS_TEXT = "Press x or space to continue";

    // The position to draw the monogame text at.
    private Vector2 _titleTextPos;

    // The origin to set for the monogame text.
    private Vector2 _titleTextOrigin;

    private Vector2 _pressTextPos;
    private Vector2 _pressTextOrigin;

    // The font used to render the title text.
    private SpriteFont _font5x;
    private SpriteFont _fontCracked;

    public TitleScreenButtonsPanel()
    {
        // Create a container to hold all of our buttons
        _panel.Dock(Gum.Wireframe.Dock.Fill);
        _panel.AddToRoot();

        _volumeButton.Anchor(Gum.Wireframe.Anchor.TopRight);
        _panel.AddChild(_volumeButton);

        // Load the font for the title text.
        _font5x = Core.Content.Load<SpriteFont>("fonts/bricksFonts/bricks");
        _fontCracked = Core.Content.Load<SpriteFont>("fonts/CrackedBold/CrackedBold");

        // Set the position and origin for the Title text.
        Vector2 size = _font5x.MeasureString(TITLE_TEXT);
        _titleTextPos = new Vector2(670, 300);
        _titleTextOrigin = size * 0.5f;

        Vector2 sizePressText = _fontCracked.MeasureString(PRESS_TEXT);
        _pressTextPos = new Vector2(620, 580);
        _pressTextOrigin = sizePressText * 0.5f;
    }

    public void DrawTitle()
    {
        if(_panel.IsVisible)
        {
            // The color to use for the drop shadow text.
            Color dropShadowColor = Color.Black * 0.5f;

            // Draw the TITLE_TEXT text slightly offset from it is original position and
            // with a transparent color to give it a drop shadow.
            Core.SpriteBatch.DrawString(_font5x, TITLE_TEXT, _titleTextPos + new Vector2(10, 10), dropShadowColor, 0.0f, _titleTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

            // Draw the TITLE_TEXT text on top of that at its original position.
            Core.SpriteBatch.DrawString(_font5x, TITLE_TEXT, _titleTextPos, Color.White, 0.0f, _titleTextOrigin, 1.0f, SpriteEffects.None, 1.0f);
        }
    }

    public void DrawPressText()
    {
        if(_panel.IsVisible)
        {
            // The color to use for the drop shadow text.
            Color dropShadowColor = Color.Black * 0.5f;

            Core.SpriteBatch.DrawString(_fontCracked, PRESS_TEXT, _pressTextPos + new Vector2(10, 10), dropShadowColor, 0.0f, _pressTextOrigin, 1.0f, SpriteEffects.None, 1.0f);
            Core.SpriteBatch.DrawString(_fontCracked, PRESS_TEXT, _pressTextPos, Color.LightSteelBlue, 0.0f, _pressTextOrigin, 1.0f, SpriteEffects.None, 1.0f);
        }
    }

}