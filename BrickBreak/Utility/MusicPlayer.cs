using Microsoft.Xna.Framework.Media;
using MonoGameLibrary;

namespace BrickBreak.Utility;

public static class MusicPlayer
{
    public static void Play(string assetName)
    {
        // Core.Content is shared across scenes, so this returns the same
        // cached Song instance every time and it isn't unloaded on scene change.
        Song song = Core.Content.Load<Song>(assetName);

        if (MediaPlayer.Queue.ActiveSong == song && MediaPlayer.State == MediaState.Playing)
        {
            return; // already playing, let it continue
        }

        Core.Audio.PlaySong(song);
    }
}
