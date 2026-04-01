using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkProduction
{
    public class GetMilkProductionByCowId : IRequest<ResponseDto>
    {
        public int CowId { get; set; }
    }
}
