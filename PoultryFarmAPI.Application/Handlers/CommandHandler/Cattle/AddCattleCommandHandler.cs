using FluentValidation;
using MediatR;
using PoultryFarmAPI.Application.Commands.Cattle;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Cattle;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Cattle
{
    public class AddCattleCommandHandler : IRequestHandler<AddCattleCommand, ResponseDto>
    {
        //private readonly IValidator<AddCattleCommand> _validator;
        private readonly ICattleService _cattleService;
        private ResponseDto _response;
        public AddCattleCommandHandler(
            //IValidator<AddCattleCommand> validator, 
            ICattleService cattleService
            )
        {
            //_validator = validator;
            _cattleService = cattleService;
            _response = new ResponseDto();
        }

        public async Task<ResponseDto> Handle(AddCattleCommand request, CancellationToken cancellationToken)
        {
            //var validationResult = await _validator.ValidateAsync(request);
            
            //if(!validationResult.IsValid)
            //{
            //    _response.Result = validationResult.Errors.Select(e=> new {e.PropertyName, e.ErrorMessage});
            //    _response.Success = false;

            //    return _response;
            //}

            return await _cattleService.AddNewCattleAsync(request.Cattle);

        }
    }
}
