using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5_tp
{
    public interface IPlayer
    {
        void Play(string name);
    }

    public class ExternalPlayer
    {
        public void PlayMusic(string name, string format)
        {
            Console.WriteLine($"Playing {name}.{format}");
        }
    }

    public class PlayerAdapter : IPlayer
    {
        private ExternalPlayer _player;
        public PlayerAdapter(ExternalPlayer player)
        {
            _player = player;
        }

        public void Play(string name)
        {
            _player.PlayMusic(name, "mp3");
        }
    }
}
