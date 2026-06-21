using System;
using System.Collections.Generic;
using System.Text;

namespace task1.DAL.DTOs
{
    public class CoinCheckRequest
    {
        public decimal Value { get; set; }
        public string Currency { get; set; } = string.Empty;
        public double Weight { get; set; }
        public double Diameter { get; set; }
    }
}