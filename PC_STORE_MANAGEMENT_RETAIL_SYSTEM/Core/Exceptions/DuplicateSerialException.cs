using System;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions
{
    public class DuplicateSerialException : Exception
    {
        public DuplicateSerialException(string message) : base(message) { }
    }
}
