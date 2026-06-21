using System;
using System.Collections.Generic;
using System.Text;

using task1.DAL.Model;

namespace task1.DAL.Repository
{
    public class CoinRepository : ICoinRepository
    {
        public List<Coin> GetAcceptedCoins()
        {
            return new List<Coin>
            {
                new Coin { Value = 0.5m, Currency = "ILS", Weight = 6.5, Diameter = 26.0 },
                new Coin { Value = 1m, Currency = "ILS", Weight = 4.0, Diameter = 18.0 },
                new Coin { Value = 2m, Currency = "ILS", Weight = 5.7, Diameter = 21.6 },
                new Coin { Value = 5m, Currency = "ILS", Weight = 8.2, Diameter = 24.0 },
                new Coin { Value = 10m, Currency = "ILS", Weight = 7.0, Diameter = 23.0 }
            };
        }
    }
}