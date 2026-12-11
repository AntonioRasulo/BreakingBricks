using BrickBreak.Backgrounds;
using BrickBreak.Config;
using BrickBreak.UI;
using BrickBreak.Utility;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameGum;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;
using System;

namespace BrickBreak.Scenes;

public class LevelMapScene : Scene
{
    private Background _map;

    private Panel panel;

    private LevelMapButton level1;

    public override void LoadContent()
    {
        GumService.Default.Root.Children.Clear();

        try
        {
            MusicPlayer.Play("audio/Music/GameMusic");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load theme music: {ex.Message}");
        }

        Texture2D levelMapTexture = Content.Load<Texture2D>("images/LevelMaps/UrbanCityMap");
        _map = new Background(levelMapTexture, 0.0f);
        LevelMapButton.LoadContent();

        panel = new ();
        panel.Dock(Gum.Wireframe.Dock.Fill);
        panel.AddToRoot();

        level1 = new LevelMapButton(30.0f, 30.0f, LevelConfig.STARTING_LEVEL);
        panel.AddChild(level1);
    }

    public override void Update(GameTime gameTime)
    {
        GumService.Default.Update(gameTime);
        InputState.readInput();

        // if(InputState.IsShootingPressed())
        // {
        //     Core.ChangeScene(new GameScene(LevelConfig.STARTING_LEVEL));
        // }

        InputState.updatePrevInputState();
    }

    public override void Draw(GameTime gameTime)
    {
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _map.Draw(Color.White);
        Core.SpriteBatch.End();

        GumService.Default.Draw();
    }

}