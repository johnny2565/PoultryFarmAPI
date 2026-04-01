using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Staff
{
    /// <summary>
    /// Command used for adding new staff record
    /// </summary>
    public class AddStaffCommand : IRequest<ResponseDto>
    {
        /// <summary>
        /// Record to be inserted into this database
        /// </summary>
        public StaffDto Staff { get; set; }
    }
}
