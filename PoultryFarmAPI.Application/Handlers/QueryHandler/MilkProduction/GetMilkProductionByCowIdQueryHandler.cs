using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkProduction;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkProduction
{
    /// <summary>
    /// The handler class, responsible for processing the GetMilkProductionByCowId
    /// </summary>
    public class GetMilkProductionByCowIdQueryHandler : IRequestHandler<GetMilkProductionByCowId, ResponseDto>
    {
        // Sevice dependency required for accessing the service layer
        private IMilkProductionService _milkProductionService;
        public GetMilkProductionByCowIdQueryHandler(IMilkProductionService milkProductionService)
        {
            // The sevice is assigned to the private field
            _milkProductionService = milkProductionService;
        }

        /// <summary>
        ///  Handle method, is the method implemented as a result of signing the contract of IRequestHandler
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(GetMilkProductionByCowId request, CancellationToken cancellationToken)
        {
            // Passing the payload to service method
            return await _milkProductionService.GetMilkProductionByCowIdAsync(request.CowId);
        }
    }
}
