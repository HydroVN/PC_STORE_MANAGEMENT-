using System;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
