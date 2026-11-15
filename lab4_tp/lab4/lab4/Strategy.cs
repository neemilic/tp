using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public interface IShippingStrategy
    {
        double Calculate(double weight);
    }

    public class PostShipping : IShippingStrategy
    {
        public double Calculate(double weight) { return weight * 110; }
    }
    public class SdekShipping : IShippingStrategy
    {
        public double Calculate(double weight) { return weight * 80 + 300; } 
    }

    public class DeliverShipping : IShippingStrategy
    {
        public double Calculate(double weight) { return weight * 150 + 200; }
    }

    public class PvzShipping : IShippingStrategy
    {
        public double Calculate(double weight) { return 0; }
    }

    public class Ships
    {
        private IShippingStrategy _strategy;
        private double _weight;
        public Ships (IShippingStrategy strategy, double weight)
        {
            _strategy = strategy;
            _weight = weight;
        }
        public void SetShippingStrategy(IShippingStrategy newStrategy)
        {
            _strategy = newStrategy;
        }
        public double GetCost()
        {
            return _strategy.Calculate(_weight);
        }
    }


}
