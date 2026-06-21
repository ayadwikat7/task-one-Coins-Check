
using task1.DAL.DTOs;

namespace task1.BLL.Service
{
    public interface ICoinService
    {
        CoinCheckResponse CheckCoin(CoinCheckRequest request);
    }
}