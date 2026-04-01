using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoultryFarmAPI.Application.Commands.Cattle;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Cattle;

namespace PoultryFarmAPI.WebAPI.Controllers
{
    /// <summary>
    /// The controller with endpoints, that allowed for clients to communicate with the server
    /// </summary>
    
    [ApiController] // This signify the class as a controllerbase
    [Route("api/cattles")] // The base URL for cattle end-points
    public class CattleController : BaseController
    {
        /// <summary>
        /// Action method for Getting all cattle records
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ResponseDto> GetCattlesAsync()
        {
            return await Mediator.Send(new GetCattlesQuery() { });
        }
        
        /// <summary>
        /// Action method for retrieving a single record of a cattle
        /// </summary>
        /// <param name="cattleId"></param>
        /// <returns></returns>

        [HttpGet("{cattleId}")]
        public async Task<ResponseDto> GetCattleByidAsync(int cattleId)
        {
            return await Mediator.Send(new GetCattleByIdQuery() { CattleId = cattleId });
        }

        /// <summary>
        /// Action method for adding a new record or records
        /// </summary>
        /// <param name="cattle"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost]
        public async Task<ResponseDto> AddNewCattleRecordAsync(AddCattleCommand cattle)
        {
            return await Mediator.Send(cattle);
        }

        /// <summary>
        /// Action method for updating cattle record/records
        /// </summary>
        /// <param name="cattleId"></param>
        /// <param name="cattle"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPut("{cattleId}")]
        public async Task<ResponseDto> UpdateCattleRecordAsync(int cattleId,  UpdateCattleCommand cattle)
        {
            cattle.CattleId = cattleId;
            return await Mediator.Send(cattle);
        }

        /// <summary>
        /// Action method for Delete cattle record/records
        /// </summary>
        /// <param name="cattleId"></param>
        /// <returns></returns>
        [Authorize]
        [HttpDelete("{cattleId}")]
        public async Task<ResponseDto> DeleteCattleRecordAsync(int cattleId)
        {
            return await Mediator.Send(new DeleteCattleCommand() { CattleId = cattleId });
        }

        
    }
}
