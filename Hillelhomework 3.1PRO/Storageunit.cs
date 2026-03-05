using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceStation
{
    public class StorageUnit<T> where T : class, new()
    {
        private List<T> _items;
        private int _capacity;

        public string UnitName { get; private set; }
        public int Capacity => _capacity;
        public int Count => _items.Count;

        public StorageUnit(string unitName, int capacity)
        {
            UnitName = unitName;
            _capacity = capacity;
            _items = new List<T>();
        }

        public void AddItem(T item)
        {
            if (_items.Count >= _capacity)
            {
                Console.WriteLine($"[{UnitName}] Storage is full!");
                return;
            }
            _items.Add(item);
            Console.WriteLine($"[{UnitName}] Item added. ({_items.Count}/{_capacity})");
        }

        public T GetItem(int index)
        {
            if (index < 0 || index >= _items.Count)
                throw new IndexOutOfRangeException($"Index {index} out of range.");
            return _items[index];
        }

        public T CreateDefaultItem() => new T();
    }
}
