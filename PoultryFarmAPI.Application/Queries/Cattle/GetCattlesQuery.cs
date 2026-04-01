using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.Cattle
{
    /// <summary>
    /// Command for that aid for handling Collective fecth query
    /// </summary>
    public class GetCattlesQuery : IRequest<ResponseDto>
    {

    }
}
