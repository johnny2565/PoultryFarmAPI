using Microsoft.AspNetCore.Mvc;
using PoultryFarmAPI.Application.Commands.MilkSales;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkSales;

namespace PoultryFarmAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/milksales")]
    public class MilkSaleController : BaseController
    {
        [HttpPost]
        public async Task<ResponseDto> AddNewMilkSalesRecordAsync(AddMilkSalesCommand milkSales)
        {
            return await Mediator.Send(milkSales);
        }

        [HttpGet]
        public async Task<ResponseDto> GetAllMilkSalesAsync()
        {
            return await Mediator.Send(new GetMilkSalesQuery() { });
        }

        [HttpGet("{id}")]
        public async Task<ResponseDto> GetMilkSalesByIdAsync([FromRoute] int id)
        {
            return await Mediator.Send(new GetMilkSalesByIdQuery() { Id = id });
        }

        [HttpPut("{id}")]
        public async Task<ResponseDto> UpdateMilkSalesRecordAsync([FromRoute] int id, UpdateMilkSalesCommand updateMilkSales)
        {
            updateMilkSales.Id = id;
            return await Mediator.Send(updateMilkSales);
        }

        [HttpDelete("{id}")]
        public async Task<ResponseDto> DeleteMilkSalesRecordAsync([FromRoute] int id)
        {
            return await Mediator.Send(new DeleteMilkSalesCommand() { Id = id });
        }

        [HttpGet("daily-revenue")]
        public async Task<ResponseDto> GetDailyMilkSalesRevenue()
        {
            return await Mediator.Send(new GetDailySalesQuery() { });
        }

        [HttpGet("monthly-revenue")]
        public async Task<ResponseDto> GetMonthlyMilkSalesRevenue()
        {
            return await Mediator.Send(new GetMonthlySalesQuery() { });
        }
    }
}
