using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Services.MilkSales
{
    public interface IMilkSales
    {
        Task<ResponseDto> AddNewMilkSalesRecordAsync(MilkSaleDto record);
        Task<ResponseDto> GetAllMilkSalesAsync();
        Task<ResponseDto> GetMilkSalesByIdAsync(int id);
        Task<ResponseDto> UpdateMilkSalesRecordAsync(int id, MilkSaleDto sale);
        Task<ResponseDto> DeleteMilkSalesRecordAsync(int id);
        Task<ResponseDto> GetMilkSalesDailyRevenueRecordsAsync();
        Task<ResponseDto> GetMilkSalesMonthlyRevenueRecordsAsync();
    }
}
