using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkSales
{
    /// <summary>
    /// Query class that is responsible for the retrieval of a list of milksales
    /// </summary>
    public class GetMilkSalesQuery : IRequest<ResponseDto>
    {
    }
}
