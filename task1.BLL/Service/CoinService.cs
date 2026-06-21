using System;
using System.Collections.Generic;
using System.Text;

using task1.DAL.DTOs;
using task1.DAL.Repository;

namespace task1.BLL.Service
{
    public class CoinService : ICoinService
    {
        private readonly ICoinRepository _coinRepository;

        public CoinService(ICoinRepository coinRepository)
        {
            _coinRepository = coinRepository;
        }

        public CoinCheckResponse CheckCoin(CoinCheckRequest request)
        {
            var acceptedCoins = _coinRepository.GetAcceptedCoins();

            var coin = acceptedCoins.FirstOrDefault(c =>
                c.Value == request.Value &&
                c.Currency.ToLower() == request.Currency.ToLower() &&
                Math.Abs(c.Weight - request.Weight) <= 0.3 &&
                Math.Abs(c.Diameter - request.Diameter) <= 0.5
            );

            if (coin == null)
            {
                return new CoinCheckResponse
                {
                    IsAccepted = false,
                    Message = "Coin is rejected. Invalid value, weight, diameter, or currency.",
                    CoinValue = request.Value
                };
            }

            return new CoinCheckResponse
            {
                IsAccepted = true,
                Message = "Coin is accepted successfully.",
                CoinValue = coin.Value
            };
        }
    }
}