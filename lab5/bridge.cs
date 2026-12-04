using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5_tp
{
    public interface IAudioDevice
    {
        void Sound(string name);
    }

    public class Headphones : IAudioDevice
    {
        public void Sound(string name)
        {
            Console.WriteLine($"Headphones: {name}");
        }
    }

    public class Speakers : IAudioDevice
    {
        public void Sound(string name)
        {
            Console.WriteLine($"Speakers: {name}");
        }
    }

    public abstract class MusicPlayer
    {
        protected IAudioDevice _device;

        public MusicPlayer(IAudioDevice device)
        {
            _device = device;
        }

        public abstract void Play(string name);
    }

    public class NormalPlayer : MusicPlayer
    {
        public NormalPlayer(IAudioDevice device): base(device) { }

        public override void Play(string name)
        {
            _device.Sound(name);
        }
    }

    public class RepeatPlayer : MusicPlayer
    {

        public RepeatPlayer(IAudioDevice device): base(device) { }

        public override void Play(string name)
        {
            _device.Sound(name);
            _device.Sound(name);
        }
    }
}
