using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.MilkProduction
{
    /// <summary>
    /// Command required for handling and effectively processing an Update requrest
    /// </summary>
    public class UpdateMilkProductionCommand : IRequest<ResponseDto>
    {
        public int Id { get; set; }
        public MilkProductionDto MilkProduction { get; set; }
    }
}
