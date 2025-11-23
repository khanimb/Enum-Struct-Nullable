using System;

namespace Enum_Struct_Nullable
{
    public class NotFoundException : Exception
    {
        public NotFoundException() : base("Requested item not found.") { }
        public NotFoundException(string message) : base(message) { }
        public NotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
}