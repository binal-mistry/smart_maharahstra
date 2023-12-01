using System;

namespace SmartMaharashtra.Database.Domain.Common
{
    public class Result<T>
    {
        public T Data { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; } = false;
        public int ResponseCode { get; set; }
        public Exception Exception { get; set; }

        public int RowCount { get; set; }
    }
}