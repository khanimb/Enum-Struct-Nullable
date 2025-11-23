using System;

namespace Enum_Struct_Nullable
{
    public class Hotel
    {
        private Room[] _rooms = Array.Empty<Room>();
        public string Name { get; }

        public Hotel(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Hotel name is required.", nameof(name));
            Name = name;
        }

        public void AddRoom(Room room)
        {
            if (room is null) throw new ArgumentNullException(nameof(room));
            Array.Resize(ref _rooms, _rooms.Length + 1);
            _rooms[_rooms.Length - 1] = room;
        }

        public Room this[int index]
        {
            get
            {
                if (index < 0 || index >= _rooms.Length) throw new IndexOutOfRangeException();
                return _rooms[index];
            }
            set
            {
                if (index < 0) throw new IndexOutOfRangeException();
                if (value is null) throw new ArgumentNullException(nameof(value));
                if (index >= _rooms.Length)
                {
                    Array.Resize(ref _rooms, index + 1);
                }
                _rooms[index] = value;
            }
        }

        public void Reserve(int? roomId)
        {
            if (roomId is null) throw new NotFoundException("Room id is null.");
            var room = Array.Find(_rooms, r => r?.Id == roomId.Value);
            if (room is null) throw new NotFoundException($"Room with id {roomId.Value} not found.");
            if (!room.IsAvailable) throw new NotAvailableException($"Room with id {roomId.Value} is not available.");
            room.IsAvailable = false;
        }
    }
}