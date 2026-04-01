using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Domain.Entities;

namespace PoultryFarmAPI.Application.Services.Cattle
{
    public interface ICattleService
    {
        Task<ResponseDto> AddNewCattleAsync(CattleDto cattle);
        Task<ResponseDto> GetCattlesAsync();
        Task<ResponseDto> GetCattleByIdAsync(int cattleId);
        Task<ResponseDto> UpdateCattleAsync(int cattleId, CattleDto cattle);
        Task<ResponseDto> DeleteCattleAsync(int cattleId);
    }
}
