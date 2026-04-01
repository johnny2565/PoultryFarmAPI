using AutoMapper;
using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.User;
using PoultryFarmAPI.Application.Services.User;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Staff
{
    public class GetStaffByIdQueryHandler : IRequestHandler<GetStaffByIdQuery, ResponseDto>
    {
        //Declaring dependences that will be passed into the parameter
        private readonly IUserService _userService;

        //Injecting the UserService into the constructor
        public GetStaffByIdQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        //Implementing the Handle method from IRequestHandler Interface
        public async Task<ResponseDto> Handle(GetStaffByIdQuery request, CancellationToken cancellationToken)
        {
            //Calling on GetStaffByIdAsync method to process the request and return result
            return await _userService.GetStaffByIdAsync(request.Id);
        }
    }

}
