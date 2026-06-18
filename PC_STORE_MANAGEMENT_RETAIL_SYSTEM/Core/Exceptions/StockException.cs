using System;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions
{
    public class StockException : Exception
    {
        public StockException(string message) : base(message) { }
    }
}
