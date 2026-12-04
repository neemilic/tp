using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5_tp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //proxy
            SpecFile file = new SpecFile();

            IFile proxy = new FileProxy(file);

            Console.WriteLine(proxy.Read("file1"));
            Console.WriteLine(proxy.Read("file1"));
            Console.WriteLine(proxy.Read("file2"));
            Console.WriteLine(proxy.Read("file2"));

            Console.WriteLine($"real reads: {file.Reads}");
            Console.WriteLine();
            //adapter
            ExternalPlayer player = new ExternalPlayer();
            IPlayer adapter = new PlayerAdapter(player);
            adapter.Play("MySong");
            Console.WriteLine();
            //bridge
            MusicPlayer player1 = new NormalPlayer(new Headphones());

            MusicPlayer player2 = new RepeatPlayer(new Speakers());

            player1.Play("MySong");
            player2.Play("MySong");
        }
    }
}
