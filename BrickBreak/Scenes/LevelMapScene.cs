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
using System.Collections.Generic;

namespace BrickBreak.Scenes;

public class LevelMapScene : Scene
{
    private Background _map;

    private Panel panel;

    private List<LevelMapButton> _levels;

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
        LevelMapDotPath.LoadContent();
        LevelMapButton.LoadContent();
        LevelMapDotsHandler.LoadContent();

        panel = new ();
        panel.Dock(Gum.Wireframe.Dock.Fill);
        panel.AddToRoot();

        _levels = new List<LevelMapButton>();

        foreach(LevelConfig levelConfig in LevelRegistry.AllLevels)
        {
            _levels.Add(new LevelMapButton(levelConfig.positionOnLevelMap, levelConfig.positionDotsMap, levelConfig.level));

            foreach(Vector2 positionDotsMap in levelConfig.positionDotsMap)
            {
                LevelMapDotsHandler.addDotPath(positionDotsMap, levelConfig.level);
            }
        }

        foreach(LevelMapButton mapButton in _levels)
        {
            panel.AddChild(mapButton);
        }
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

        LevelMapDotsHandler.Draw();

        Core.SpriteBatch.End();

        GumService.Default.Draw();
    }

}