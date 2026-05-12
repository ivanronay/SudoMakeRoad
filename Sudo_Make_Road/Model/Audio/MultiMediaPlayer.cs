using System.Windows.Media;

namespace Sudo_Make_Road.Model.Audio
{
    public class MultiMediaPlayer
    {
        private List<MediaPlayer> _players = new List<MediaPlayer>();
        private int _playerIndex = 0;
        private bool _loop;

        public double Volume
        {
            get => _players.Count > 0 ? _players[0].Volume : 0;
            set { foreach (var p in _players) p.Volume = value; }
        }

        public MultiMediaPlayer(Uri uri, int poolSize, bool loop = false)
        {
            _loop = loop;
            for (int i = 0; i < poolSize; i++)
            {
                var player = new MediaPlayer();
                player.MediaFailed += (s, e) => Console.WriteLine($"Audio Error: {e.ErrorException}");
                player.Open(uri);
                player.MediaEnded += OnPlaybackEnded;
                _players.Add(player);
            }
        }

        public void Play()
        {
            var player = _players[_playerIndex];
            player.Position = TimeSpan.Zero;
            player.Play();
            _playerIndex = (_playerIndex + 1) % _players.Count;
        }

        public void StopAll()
        {
            foreach (var p in _players) p.Stop();
        }

        public void Close()
        {
            foreach (var p in _players) p.Close();
        }

        private void OnPlaybackEnded(object? sender, EventArgs e)
        {
            if (_loop)
            {
                var player = sender as MediaPlayer;
                if (player != null)
                {
                    player.Position = TimeSpan.Zero;
                    player.Play();
                }
            }
        }
    }
}