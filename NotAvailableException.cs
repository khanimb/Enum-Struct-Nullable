using System;

namespace Enum_Struct_Nullable
{
    public class NotAvailableException : Exception
    {
        public NotAvailableException() : base("Room is not available.") { }
        public NotAvailableException(string message) : base(message) { }
        public NotAvailableException(string message, Exception innerException) : base(message, innerException) { }
    }
}