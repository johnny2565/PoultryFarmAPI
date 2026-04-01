using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Staff
{
    /// <summary>
    /// Command needed for updating staff records 
    /// </summary>
    public class UpdateStaffCommand : IRequest<ResponseDto>
    {
        /// <summary>
        /// Identifier used for fetching record needed 
        /// New record to be updated
        /// </summary>
        public int Id { get; set; }
        public StaffDto Staff { get; set; }
    }
}
