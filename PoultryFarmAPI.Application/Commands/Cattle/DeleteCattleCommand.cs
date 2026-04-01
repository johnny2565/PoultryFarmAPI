using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Cattle
{
    /// <summary>
    /// Command used for Deleting operation
    /// The required payload are defined
    /// </summary>
    public class DeleteCattleCommand : IRequest<ResponseDto>
    {
        public int CattleId { get; set; }
    }
}
