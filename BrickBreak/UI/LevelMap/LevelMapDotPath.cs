using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;

namespace BrickBreak.UI;

public enum DotPathStatus
{
    DISABLED,
    ENABLED
}

public class LevelMapDotPath
{
    private static Texture2D _pathDisabled;
    private static Texture2D _pathEnabled;

    private Sprite _dotSprite;

    private DotPathStatus _status;

    private Vector2 _position;

    private readonly static float SCALE = 2.0f;

    private int _level;

    public LevelMapDotPath(float X, float Y, int level)
    {
        _status = DotPathStatus.DISABLED;
        ChangeSprite();
        _position = new Vector2(X, Y);
        _level = level;
    }

    public static void LoadContent()
    {
        _pathDisabled = Core.Content.Load<Texture2D>("images/LevelMaps/UI/Dot");
        _pathEnabled = Core.Content.Load<Texture2D>("images/LevelMaps/UI/DotPath");
    }

    public void ChangeStatus(DotPathStatus status)
    {
        _status = status;
        ChangeSprite();
    }

    private void ChangeSprite()
    {
        _dotSprite = _status switch
        {
            DotPathStatus.DISABLED => new Sprite(_pathDisabled),
            DotPathStatus.ENABLED => new Sprite(_pathEnabled),
            _ => new Sprite(_pathDisabled)
        };
        _dotSprite.Scale = new Vector2(SCALE);
    }

    public void Draw()
    {
        _dotSprite.Draw(Core.SpriteBatch, _position);
    }

    public int getLevel()
    {
        return _level;
    }
}