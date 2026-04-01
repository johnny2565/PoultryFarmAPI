using Microsoft.AspNetCore.Mvc;
using PoultryFarmAPI.Application.Commands.MilkProduction;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkProduction;



namespace PoultryFarmAPI.WebAPI.Controllers
{
    [Route("api/milkProductions")]
    [ApiController]
    public class MilkProductionController : BaseController
    {
        // GET: api/<MilkProductionController>
        [HttpGet]
        public Task<ResponseDto> GetAllMilkProductionsAsync()
        {
            return Mediator.Send(new GetMilkProductionsQuery() { });
        }

        // GET api/<MilkProductionController>/5
        [HttpGet("{id}")]
        public async Task<ResponseDto> GetMilkProductionByIdAsync([FromRoute] int id)
        {
            return await Mediator.Send(new GetMilkProductionByIdQuery() { Id = id});
        }

        // POST api/<MilkProductionController>
        [HttpPost]
        public async Task<ResponseDto> AddMilkProductionAsync(AddMilkProductionCommand milkProductionDto)
        {
            return await Mediator.Send(milkProductionDto);
        }

        // PUT api/<MilkProductionController>/5
        [HttpPut("{id}")]
        public async Task<ResponseDto> UpdateMilkProductionAsync([FromRoute] int id, UpdateMilkProductionCommand milkProductionDto)
        {
            milkProductionDto.Id = id;
            return await Mediator.Send(milkProductionDto);
        }

        // DELETE api/<MilkProductionController>/5
        [HttpDelete("{id}")]
        public async Task<ResponseDto> DeleteMilkProductionAsync([FromRoute] int id)
        {
            return await Mediator.Send(new  DeleteMilkProductionCommand() { Id = id });
        }

        // GET api/<MilkProductionController>/by-date?date=2026-03-24
        [HttpGet("by-date")]
        public async Task<ResponseDto> GetMilkProductionRecordsAsync([FromQuery] DateOnly date)
        {
            return await Mediator.Send(new GetMilkProductsByDateQuery() { Date = date});
        }

        // GET api/<MilkProducionController>/2
        [HttpGet("by-cow/{cowId}")]
        public async Task<ResponseDto> GetMilkProductionRecordByAsync([FromRoute] int cowId)
        {
            return await Mediator.Send(new GetMilkProductionByCowId() { CowId = cowId });
        }

        // GET api/<MilkProductionController>/daily-summary
        [HttpGet("daily-summary")]
        public async Task<ResponseDto> GetMilkProductionDailySummaryAsync()
        {
            return await Mediator.Send(new GetMilkProductionDailySummaryQuery() { });
        }

        [HttpGet("monthly-summary")]
        public async Task<ResponseDto> GetMilkProductionMonthlySummaryAsync()
        {
            return await Mediator.Send(new GetMilkProductionMonthlySummaryQuery() { });
        }
    }
}
