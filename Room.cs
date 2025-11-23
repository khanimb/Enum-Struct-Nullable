using System;

namespace Enum_Struct_Nullable
{
    public class Room
    {
        private static int _lastId;

        public int Id { get; }
        public string Name { get; }
        public decimal Price { get; }
        public int PersonCapacity { get; }
        public bool IsAvailable { get; set; } = true;

        public Room(string name, decimal price, int personCapacity)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
            if (price < 0m) throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
            if (personCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(personCapacity), "Person capacity must be greater than zero.");

            Id = ++_lastId;
            Name = name;
            Price = price;
            PersonCapacity = personCapacity;
            IsAvailable = true;
        }

        public string ShowInfo()
        {
            return $"Id: {Id}, Name: {Name}, Price: {Price:C}, Capacity: {PersonCapacity}, IsAvailable: {IsAvailable}";
        }

        public override string ToString() => ShowInfo();
    }
}