using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkProduction;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkProduction
{
    /// <summary>
    /// This handles the processing of the request for fetching a collection of MilkProduction record
    /// Injects the MilkProductions service for use, in  communicating with this service
    /// Implements the MediatR, IRequestHandler
    /// </summary>
    public class GetMilkProductionsQueryHandler : IRequestHandler<GetMilkProductionsQuery, ResponseDto>
    {
        //Injecting the IMilkProductionService dependency
        private readonly IMilkProductionService _milkProductionService;

        //Defining the constructor and passing in parameters to be invoked 
        public GetMilkProductionsQueryHandler(IMilkProductionService milkProductionService) 
        {
            // Assigning the injected service to a service field
            _milkProductionService = milkProductionService;
        }

        /// <summary>
        /// The method that hanldes the processing of getting a collection of Milk-Production Records
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(GetMilkProductionsQuery request, CancellationToken cancellationToken)
        {
            // Calling on the service for fetching the records from the service layer
            return await _milkProductionService.GetMilkProductionsAsync();
        }
    }
}
