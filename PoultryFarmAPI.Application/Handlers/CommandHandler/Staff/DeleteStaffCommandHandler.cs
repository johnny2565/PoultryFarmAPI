using MediatR;
using PoultryFarmAPI.Application.Commands.Staff;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.User;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Staff
{
    //Command handler used for process remove staff record operation
    //Implement MediatR IRequestHandler for DeleteStaffCommand 
    public class DeleteStaffCommandHandler : IRequestHandler<DeleteStaffCommand, ResponseDto>
    {
        //Dependency for handling user related operations
        private readonly IUserService _userService;
        
        //Constructor used for the dependency inject of IUserService
        //The service is assigned to private field for use in the handler
        public DeleteStaffCommandHandler(IUserService userService) 
        {
            //Injected service used to perform delete staff operation
            _userService = userService;
        }

        //Handles the DeleteStaffCommand requests
        //This method calls the UserService to delete staff data 
        public async Task<ResponseDto> Handle(DeleteStaffCommand request, CancellationToken cancellationToken)
        {
            //Pass the staff Id to the service
            return await _userService.RemoveStaffAsync(request.Id);
        }
    }
}
