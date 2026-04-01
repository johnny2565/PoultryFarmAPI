//using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using PoultryFarmAPI.Application.Commands.Expenses;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Expenses;

namespace PoultryFarmAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/expenses")]

    ///<summary>
    /// Controller responsible for managing Expenses operation
    /// 
    /// This controller exposes endpoints used to create, retrieve, 
    /// update and delete expenses records in the system
    /// All requests are processed using the CQRS pattern via MediatR.
    ///</summary>
    public class ExpensesController : BaseController
    {
        #region CREATE OPERATION
        ///<summary>
        /// Creates a new expenses record
        /// </summary>
        /// <param name="command">
        /// Command object containing the required information for creating the record. 
        /// </param>
        /// 
        /// <returns>
        /// A <see cref="ResponseDto"/> indicating whether the operation was successful.
        /// </returns>

        // POST: api/expenses

        [HttpPost]
        public async Task<ResponseDto> AddNewExpensesRecordAsync(AddExpensesCommand expenses)
        {
            return await Mediator.Send(expenses);
        }

        #endregion


        #region READ OPERATION
        ///<summary>
        /// Retrieves all entity records.
        ///</summary>
        ///<remarks>
        /// This endpoint returns a list of all available records in the system. 
        ///</remarks>
        ///<returns>
        ///A <see cref="ResponseDto"/> containing a collection of expenses records.
        ///</returns>

        // GET api/expenses

        [HttpGet]
        public async Task<ResponseDto> GetAllExpensesRecordAsync()
        {
            return await Mediator.Send(new GetAllExpensesQuery() { });
        }

        #endregion


        #region READ SINGLE RECORD OPERATION

        /// <summary>
        /// Retrieves a specific expenses record using its unique identifier
        /// </summary>
        /// <param name="Id">The unique identifier of the expenses</param>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing the requested record if found.
        /// </returns>
        /// 

        // GET api/expenses/value
        [HttpGet("{Id}")]
        public async Task<ResponseDto> GetExpensesByIdAsync([FromRoute] int Id)
        {
            return await Mediator.Send(new GetExpensesByIdQuery() { ExpensesId = Id});
        }

        #endregion


        #region UPDATE OPERATION 
        /// <summary>
        ///  Updating an existing expenses record.
        /// </summary>
        ///  <paramref name="expenses">The updated expenses record</paramref> 
        ///  <paramref name="Id">The identifier for the record to update</paramref>
        /// <returns>
        /// A <see cref="ResponseDto"/> indicating whether the update was successful or not
        /// </returns>


        [HttpPut("{Id}")]
        public async Task<ResponseDto> UpdateExpensesAsync([FromRoute] int Id, UpdateExpensesCommand expenses)
        {
            expenses.ExpensesId = Id;
            return await Mediator.Send(expenses);
        }

        #endregion

        #region DELETE OPERATION
        /// <summary>
        /// Delete an expenses using a unique identifier 
        /// </summary>
        /// <param name="Id">The unique identifier of the record to delete</param>
        /// <returns>
        /// A <see cref="ResponseDto"/> indicating wheather deletion was succcessful or not
        /// </returns>
        [HttpDelete("{Id}")]
        public async Task<ResponseDto> DeleteExpensesAsync([FromRoute] int Id)
        {
            return await Mediator.Send(new DeleteExpensesCommand() { ExpensesId = Id });
        }

        #endregion


        #region READ EXPENSES BY CATEGORY OPERATION

        /// <summary>
        ///  Retrieves records that match a specified filter value
        /// </summary>
        /// <param name="catergory">The value used to filter record</param>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing the filtered if successfull; otherwise, a failed response
        /// </returns>
        [HttpGet("category/{catergory}")]
        public async Task<ResponseDto> GetExpensesByCategoryAsync([FromRoute] string catergory)
        {
            return await Mediator.Send(new GetExpensesByCategoryQuery() { expensesCategory = catergory });
        }

        #endregion


        #region READ MONTHLY EXPENSES OPERATION

        /// <summary>
        /// Retrieves monthly record of expenses
        /// </summary>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing the result of the requested result if successful; otherwise, a failure
        /// </returns>
        [HttpGet("monthly-summary")]
        public async Task<ResponseDto> GetMonthlySummaryAsync()
        {
            return await Mediator.Send(new GetMonthlyExpensesQuery() { });
        }

        #endregion

    }
}
