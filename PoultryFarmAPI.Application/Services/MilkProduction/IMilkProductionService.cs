using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Services.MilkProduction
{
    public interface IMilkProductionService
    {
        Task<ResponseDto> AddNewMilkProductAsync(MilkProductionDto milkProduction);
        Task<ResponseDto> GetMilkProductionsAsync();
        Task<ResponseDto> GetMilkProductionByIdAsync(int id);
        Task<ResponseDto> GetMilkProductionByCowIdAsync(int cowId);
        Task<ResponseDto> GetMilkProductionByDateAsync(DateOnly date);
        Task<ResponseDto> GetMilkProductionDailySummaryAsync();
        Task<ResponseDto> GetMilkProdutionMonthlySummaryAsync();
        Task<ResponseDto> UpdateMilkProductionAsync(int id, MilkProductionDto milkProduction);
        Task<ResponseDto> DeleteMilkProductionAsync(int id);
    }
}
