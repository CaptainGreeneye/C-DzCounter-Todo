using System;

namespace CounterDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Counter c = new Counter(8); //Початкове значення
            Console.WriteLine($"Стартове значення: {c.Value}");
            c.Increment();
            Console.WriteLine($"Після Increment: {c.Value}");
            c.Decrement();
            Console.WriteLine($"Після Decrement: {c.Value}");
            bool success = c.TryDecrement();
            Console.WriteLine($"TryDecrement успішний? {success}, Value = {c.Value}");
            try
            {
                c.Decrement();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Отримано виняток: " + ex.Message);
            }
            c.Reset();
            Console.WriteLine($"Після Reset: {c.Value}");
        }
    }
    public class Counter
    {
        private int _value;
        public int Value => _value;

        public Counter() : this(0) { }
        public Counter(int start)
        {
            if (start < 0) throw new ArgumentException("Counter cannot start negative", nameof(start));
            this._value = start;
        }
        public void Increment() => _value++;
        public void Decrement()
        {
            if (_value == 0) throw new InvalidOperationException("Cannot decrement below zero");
            _value--;
        }
        public bool TryDecrement()
        {
            if (_value == 0) return false;
            _value--;
            return true;
        }
        public void Reset() => _value = 0;
    }
}
