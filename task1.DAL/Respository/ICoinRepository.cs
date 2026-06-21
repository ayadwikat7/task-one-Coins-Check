using System;
using System.Collections.Generic;
using System.Text;

using task1.DAL.Model;

namespace task1.DAL.Repository
{
    public interface ICoinRepository
    {
        List<Coin> GetAcceptedCoins();
    }
}