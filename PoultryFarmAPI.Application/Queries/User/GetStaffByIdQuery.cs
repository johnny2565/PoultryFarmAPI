using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.User
{
    /// <summary>
    /// Query responsible for handling the retrieval of record by the use of an identifier
    /// </summary>
    public class GetStaffByIdQuery : IRequest<ResponseDto>
    {
        /// <summary>
        /// The identifier for the record to be retrieved
        /// </summary>
        public int Id { get; set; }
    }
}
