using MediatR;
using PoultryFarmAPI.Application.Commands.Staff;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.User;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Staff
{
    // Command handler responsible for processing staff update requests
    // Implements MediatR IRequestHandler for UpdateStaffCommand
    public class UpdateStaffCommandHandler : IRequestHandler<UpdateStaffCommand, ResponseDto>
    {
        // Dependency for handling user-related operations 
        private readonly IUserService _userService;
        
        // Constructor used for dependency injection of IUserService
        // The service is assigned to the private field for use in this handler 
        public UpdateStaffCommandHandler(IUserService userService) 
        {
            //Injected service used to perform staff update operation
            _userService = userService;
        }

        //Handles the UpdateStaffCommand request
        //This method calls the UserService to update the staff record
        public async Task<ResponseDto> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
        {
            //Pass the staff Id and updated staff data to the service
            return await _userService.UpdateStaffRecordAsync(request.Id, request.Staff);
        }
    }
}
