using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Cattle
{
    public class AddCattleCommand : IRequest<ResponseDto>
    {
        public CattleDto Cattle { get; set; }
    }
}
