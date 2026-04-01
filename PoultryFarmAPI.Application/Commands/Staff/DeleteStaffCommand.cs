using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Staff
{
    // Command request used by the handler to handle the Delete operation
    // Implement MediatR IRequest for ResponseDto
    public class DeleteStaffCommand : IRequest<ResponseDto>
    {
        //User Id to be passed to the UserService for delete operation
        public int Id { get; set; }
    }
}
