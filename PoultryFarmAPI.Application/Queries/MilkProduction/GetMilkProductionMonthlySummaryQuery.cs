using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkProduction
{
    /// <summary>
    /// Query used to retrieve milk production records.
    /// Queries represent read-only operations and do not modify data.
    /// </summary>
    public class GetMilkProductionMonthlySummaryQuery : IRequest<ResponseDto>
    {
    }
}
