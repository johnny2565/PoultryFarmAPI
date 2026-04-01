using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Services.User
{
    public interface IUserService
    {
        Task<ResponseDto> RegisterNewStaffAsync(StaffDto staff);
        Task<ResponseDto> GetAllStaffAsync();
        Task<ResponseDto> GetStaffByIdAsync(int staffId);
        Task<ResponseDto> UpdateStaffRecordAsync(int staffId,StaffDto staff);
        Task<ResponseDto> RemoveStaffAsync(int staffId);
    }
}
