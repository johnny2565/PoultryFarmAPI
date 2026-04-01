using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkSales
{
    /// <summary>
    /// Query respobsle for retrieving monthly milksales records
    /// </summary>
    public class GetMonthlySalesQuery : IRequest<ResponseDto>
    {
    }
}
