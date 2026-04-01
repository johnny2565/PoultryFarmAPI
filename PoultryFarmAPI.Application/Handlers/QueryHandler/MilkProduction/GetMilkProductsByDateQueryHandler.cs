using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkProduction;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkProduction
{
    public class GetMilkProductsByDateQueryHandler : IRequestHandler<GetMilkProductsByDateQuery, ResponseDto>
    {
        private readonly IMilkProductionService _milkProductionService;
        public GetMilkProductsByDateQueryHandler(IMilkProductionService milkProductionService) 
        {
            _milkProductionService = milkProductionService;
        }
        public async Task<ResponseDto> Handle(GetMilkProductsByDateQuery request, CancellationToken cancellationToken)
        {
            return await _milkProductionService.GetMilkProductionByDateAsync(request.Date);
        }
    }
}
