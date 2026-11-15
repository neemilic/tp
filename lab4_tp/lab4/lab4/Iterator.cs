using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
    }
    public class ArrayIterator<T> : IIterator<T>
    {
        private int _position;
        private T[] _items;

        public ArrayIterator(T[] items)
        {
            _items = items ?? null;
            _position = 0;
        }
        public bool HasNext()
        {
            return _position < _items.Length;
        }

        public T Next()
        {
            if (HasNext()) return _items[_position++];
            throw new IndexOutOfRangeException();
        }
    }
}
