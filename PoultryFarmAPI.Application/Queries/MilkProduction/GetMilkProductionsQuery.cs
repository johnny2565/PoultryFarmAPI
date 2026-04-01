using MediatR;
using PoultryFarmAPI.Application.Dtos;


namespace PoultryFarmAPI.Application.Queries.MilkProduction
{
    /// <summary>
    /// Command required for fetching collection of records
    /// </summary>
    public class GetMilkProductionsQuery : IRequest<ResponseDto>
    {

    }
}
