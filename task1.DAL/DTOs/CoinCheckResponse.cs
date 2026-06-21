using System;
using System.Collections.Generic;
using System.Text;

namespace task1.DAL.DTOs
{
    public class CoinCheckResponse
    {
        public bool IsAccepted { get; set; }
        public string Message { get; set; } = string.Empty;
        public decimal CoinValue { get; set; }
    }
}