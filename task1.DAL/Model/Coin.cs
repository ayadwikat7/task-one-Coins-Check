namespace task1.DAL.Model
{
    public class Coin
    {
        public decimal Value { get; set; }
        public string Currency { get; set; } = string.Empty;
        public double Weight { get; set; }
        public double Diameter { get; set; }
    }
}