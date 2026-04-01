using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.User;
using PoultryFarmAPI.Application.Services.User;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Staff
{
    public class GetAllStaffQueryHandler : IRequestHandler<GetAllStaffQuery, ResponseDto>
    {
        //Declaring the dependencies that are to be injected
        private readonly IUserService _userService;

        //Defining a constructor and passing the dependencies into the method as parameters to be evoked when the contructor is evoked 
        public GetAllStaffQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        //Implementing the method Hanlde from IRequesthandler
        public async Task<ResponseDto> Handle(GetAllStaffQuery request, CancellationToken cancellationToken)
        {
            //Calling on GetAllStaffAsync method to retrun all the records in the staff database
            return await _userService.GetAllStaffAsync();
        }
    }
}
