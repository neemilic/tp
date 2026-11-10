using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Mist
    {
        public string Material {  get; set; }
        public string Color { get; set; }
        public string Fragrance { get; set; }
        public int AverageCost { get; set; }
        public bool IsStrong { get; set; }  

        public void Show()
        {
            Console.WriteLine($"Флакон: {Material}");
            Console.WriteLine($"Цвет флакона: {Color}");
            Console.WriteLine($"Средняя цена: {AverageCost}");
            Console.WriteLine($"Аромат: {Fragrance}");
            Console.WriteLine($"Стойкость: {IsStrong}");

        }

    }
    public interface IMistBuilder
    {
        void BuildMaterial();
        void BuildColor();
        void BuildFragrance();
        void BuildAverageCost();

        void BuildIsStrong();

        Mist BuildMist();
    }

    public class SummerMistBuilder : IMistBuilder
    {
        private Mist mist = new Mist();
        public void BuildAverageCost()
        {
            mist.AverageCost = 2500;
        }

        public void BuildMaterial()
        {
            mist.Material = "plastic";
        }

        public void BuildColor()
        {
            mist.Color = "pink";
        }

        public void BuildFragrance()
        {
            mist.Fragrance = "peach";
        }

        public void BuildIsStrong()
        {
            mist.IsStrong = false;
        }

        public Mist BuildMist()
        {
            return mist;
        }
    }

    public class WinterMistBuilder : IMistBuilder
    {
        private Mist mist = new Mist();
        public void BuildAverageCost()
        {
            mist.AverageCost = 3500;
        }

        public void BuildMaterial()
        {
            mist.Material = "glass";
        }

        public void BuildColor()
        {
            mist.Color = "blue";
        }

        public void BuildFragrance()
        {
            mist.Fragrance = "vanila";
        }

        public void BuildIsStrong()
        {
            mist.IsStrong = true;
        }

        public Mist BuildMist()
        {
            return mist;
        }
    }

    public class MistDirector
    {

        public void ConstructMist(IMistBuilder builder)
        {
            builder.BuildMaterial();
            builder.BuildColor();
            builder.BuildAverageCost();
            builder.BuildFragrance();
            builder.BuildIsStrong();
        }
    }
}
