using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.MilkProduction
{
    /// <summary>
    /// Command used for executing a delete operation
    /// </summary>
    public class DeleteMilkProductionCommand : IRequest<ResponseDto>
    {
        public int Id { get; set; }
    }
}
