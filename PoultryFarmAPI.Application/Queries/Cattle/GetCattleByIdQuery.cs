using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.Cattle
{
    /// <summary>
    /// Command that provided the payload for processing the get cattle  operation
    /// </summary>
    public class GetCattleByIdQuery : IRequest<ResponseDto>
    {
        public int CattleId { get; set; }
    }
}
