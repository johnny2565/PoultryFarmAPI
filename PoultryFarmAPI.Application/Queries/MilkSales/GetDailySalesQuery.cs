
using MediatR;
using PoultryFarmAPI.Application.Dtos;


namespace PoultryFarmAPI.Application.Queries.MilkSales
{
    /// <summary>
    /// Query responsible for retrieving dialy sales records
    /// </summary>
    public class GetDailySalesQuery : IRequest<ResponseDto>
    {
    }
}
