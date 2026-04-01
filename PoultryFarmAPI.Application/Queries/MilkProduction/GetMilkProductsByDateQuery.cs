using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkProduction
{
    public class GetMilkProductsByDateQuery : IRequest<ResponseDto>
    {
        public DateOnly Date { get; set; }
    }
}
