using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkProduction
{
    /// <summary>
    /// Query used to retrieve milkproduction record for dailysummary.
    /// Queries represent read-only operations and do not modify data.
    /// </summary>
    public class GetMilkProductionDailySummaryQuery : IRequest<ResponseDto>
    {
    }
}
