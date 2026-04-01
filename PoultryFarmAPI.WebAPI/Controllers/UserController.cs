using Microsoft.AspNetCore.Mvc;
using PoultryFarmAPI.Application.Commands.Staff;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.User;


namespace PoultryFarmAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : BaseController
    {

        [HttpGet] //This is the HTTP-Verb, which tell the kind of action the method below performs.
        public async Task<ResponseDto> GetAllUserAsync() // This is the method that handles the request of fetching all the records
        {
            //The line of code below calls the Query, which is responsible for returning all the records, using the CQRS pattern, with MediatR.
            return await Mediator.Send(new GetAllStaffQuery() { });
        }

        [HttpGet("{id}")] //This is the HTTP-Verb, which tell the kind of action the method below performs
        //The Id, is a URL attribute that will be passed to the method responsible for communicating to the database, so it fetches the right record.
        public async Task<ResponseDto> GetUserByIdAsync([FromRoute] int id) //The method that handles the request of fetching recording, matching the passed ID
        {
            //The line of code below calls the Query using the CQRS pattern, with MediatR, which is responsible for returning record matching the ID
            return await Mediator.Send(new GetStaffByIdQuery() { Id = id });
        }

        [HttpPost] //This is the HTTP-Verb, which tell the kind of action the method below performs.
        public async Task<ResponseDto> RegisterNewUserAsync(AddStaffCommand staff) //This is the controller method which is responsible for handling the Add New Staff request. 
        {
            //The line of code below calls the Command, which is responsible for creating a new record, using the CQRS pattern, with MediatR.
            return await Mediator.Send(staff);
        }

        [HttpDelete("{id}")]
        public async Task<ResponseDto> RemoveUserAsync([FromRoute] int id)
        {
            return await Mediator.Send(new DeleteStaffCommand() { Id = id });
        }

        [HttpPut("{id}")]
        public async Task<ResponseDto> UpdateUserAsync([FromRoute] int id, [FromBody] StaffDto staff)
        {
            return await Mediator.Send( new UpdateStaffCommand() { Id = id, Staff = staff });
        }



    }
}
