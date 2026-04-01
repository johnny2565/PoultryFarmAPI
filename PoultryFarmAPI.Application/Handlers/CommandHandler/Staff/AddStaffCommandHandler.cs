using MediatR;
using PoultryFarmAPI.Application.Commands.Staff;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.User;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Staff
{
    //Command handler used for processing add staff operations
    //Implements MediatR IRequesthandler for AddStaffCommand
    public class AddStaffCommandHandler : IRequestHandler<AddStaffCommand, ResponseDto>
    {
        //Dependency for handling user related operations
        private readonly IUserService _userService;

        //Constructor used for dependency inject of IUserService
        //The service is assigned to the private field for use in this handler
        public AddStaffCommandHandler(IUserService userService)
        {
            //Injected service used to perform add staff opertion
            _userService = userService;
        }

        //This handles the AddStaffCommand request
        //The method the RegisterNewStaffAsync method to create a new record
        public async Task<ResponseDto> Handle(AddStaffCommand request, CancellationToken cancellationToken)
        {
            //Pass the a new staff data to the service
            return await _userService.RegisterNewStaffAsync(request.Staff);
        }
    }
}
