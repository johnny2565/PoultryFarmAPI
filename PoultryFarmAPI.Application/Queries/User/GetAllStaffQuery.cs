using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.User
{
    /// <summary>
    /// The query responsible for the retrieval of all the staff record in database
    /// </summary>
    public class GetAllStaffQuery : IRequest<ResponseDto>
    {
    }
}
