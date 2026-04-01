using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Cattle
{
    /// <summary>
    /// The class that defines the payloads need for the UpdateCommand operation
    /// </summary>
    public class UpdateCattleCommand : IRequest<ResponseDto>
    {
        public int CattleId { get; set; }
        public CattleDto Cattle {  get; set; } 
    }
}
