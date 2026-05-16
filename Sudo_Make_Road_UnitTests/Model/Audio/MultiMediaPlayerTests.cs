using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Media;
using Xunit;
using Sudo_Make_Road.Model.Audio;

namespace Sudo_Make_Road_UnitTests.Model.Audio
{
    public class MultiMediaPlayerTests
    {
        private readonly Uri _dummyUri = new Uri("pack://application:,,,/dummy.mp3");

        [Fact]
        public void Constructor_InitializesPlayers()
        {
            var player = new MultiMediaPlayer(_dummyUri, 3);
            var playersList = GetPlayersList(player);

            Assert.Equal(3, playersList.Count);
        }

        [Fact]
        public void VolumeProperty_SetsVolumeForAllPlayers()
        {
            var player = new MultiMediaPlayer(_dummyUri, 2);

            player.Volume = 0.75;

            var playersList = GetPlayersList(player);
            Assert.Equal(0.75, player.Volume);
            Assert.Equal(0.75, playersList[0].Volume);
            Assert.Equal(0.75, playersList[1].Volume);
        }

        [Fact]
        public void Play_IncrementsPlayerIndex()
        {
            var player = new MultiMediaPlayer(_dummyUri, 2);

            player.Play();
            var index1 = GetPlayerIndex(player);

            player.Play();
            var index2 = GetPlayerIndex(player);

            player.Play();
            var index3 = GetPlayerIndex(player);

            Assert.Equal(1, index1);
            Assert.Equal(0, index2);
            Assert.Equal(1, index3);
        }

        [Fact]
        public void StopAll_ExecutesWithoutException()
        {
            var player = new MultiMediaPlayer(_dummyUri, 2);
            var exception = Record.Exception(() => player.StopAll());
            Assert.Null(exception);
        }

        [Fact]
        public void Close_ExecutesWithoutException()
        {
            var player = new MultiMediaPlayer(_dummyUri, 2);
            var exception = Record.Exception(() => player.Close());
            Assert.Null(exception);
        }

        [Fact]
        public void OnPlaybackEnded_LoopTrue_ReplaysMedia()
        {
            var player = new MultiMediaPlayer(_dummyUri, 1, true);
            var internalPlayers = GetPlayersList(player);
            var singlePlayer = internalPlayers[0];

            singlePlayer.Position = TimeSpan.FromSeconds(10);

            var method = typeof(MultiMediaPlayer).GetMethod("OnPlaybackEnded", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(method);

            method.Invoke(player, new object[] { singlePlayer, EventArgs.Empty });

            Assert.Equal(TimeSpan.Zero, singlePlayer.Position);
        }

        private List<MediaPlayer> GetPlayersList(MultiMediaPlayer multiMediaPlayer)
        {
            var field = typeof(MultiMediaPlayer).GetField("_players", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);

            var list = field.GetValue(multiMediaPlayer) as List<MediaPlayer>;
            Assert.NotNull(list);

            return list;
        }

        private int GetPlayerIndex(MultiMediaPlayer multiMediaPlayer)
        {
            var field = typeof(MultiMediaPlayer).GetField("_playerIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);

            var value = field.GetValue(multiMediaPlayer);
            Assert.NotNull(value);

            return (int)value;
        }
    }
}