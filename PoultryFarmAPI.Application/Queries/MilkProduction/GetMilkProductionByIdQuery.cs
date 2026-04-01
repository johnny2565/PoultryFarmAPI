using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkProduction
{
    /// <summary>
    /// Command need for the processing of retrieving milk operation by Id
    /// </summary>
    public class GetMilkProductionByIdQuery : IRequest<ResponseDto>
    {
        public int Id { get; set; }
    }
}
