using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.Expenses
{
    /// <summary>
    /// 
    /// </summary>
    public class GetAllExpensesQuery : IRequest<ResponseDto>
    {
    }
}
