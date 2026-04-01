using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.MilkProduction
{
    /// <summary>
    /// Command used by the handler to process the AddMilkProducction Operation
    /// </summary>
    public class AddMilkProductionCommand : IRequest<ResponseDto>
    {
        public MilkProductionDto MilkProduction { get; set; }
    }
}
