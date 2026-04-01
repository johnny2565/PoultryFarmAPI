using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Services.Expenses
{
    /// <summary>
    /// Defines operations for managing the expenses records.
    /// provides functionality for creating, retrieving, updating
    /// and generating summaries of expenses of expenses data.
    /// </summary>
    /// 
    public interface IExpensesService
    {
        /// <summary>
        /// Creates the new expenses record.
        /// </summary>
        /// <param name="expenses">The expense data to be created.</param>
        /// <returns>A response containing the result of operation</returns>
        Task<ResponseDto> AddNewExpensesRecordAsync(Application.Dtos.ExpensesDto expenses);

        /// <summary>
        /// Retrievs all expenses records
        /// </summary>
        /// <returns>
        /// A response containing the list of records
        /// </returns>
        Task<ResponseDto> GetExpensesAsync();

        /// <summary>
        /// Retrieves expenses record by its identifier
        /// </summary>
        /// <param name="expensesId">The unique identifier of the record</param>
        /// <returns>The responses containing the result of operation</returns>
        Task<ResponseDto> GetExpensesByIdAsync(int expensesId);

        /// <summary>
        /// Retrieves expenses record by its category
        /// </summary>
        /// <param name="expensesCategory">The identifier of the category.</param>
        /// <returns>The responses the containing the result of operation.</returns>
        Task<ResponseDto> GetExpensesByCategoryAsync(string expensesCategory);

        /// <summary>
        /// Retrieves monthly summary of milk production
        /// </summary>
        /// <returns>A responses containing total expenses grouped by date.</returns>
        Task<ResponseDto> GetExpensesByMonthAsync();

        /// <summary>
        /// Updates an existing expenses record
        /// </summary>
        /// <param name="expensesId">The identifier of the record to be updated.</param>
        /// <param name="expenses">The updated data.</param>
        /// <returns>A response containing the result of operation.</returns>
        Task<ResponseDto> UpdateExpensesAsync(int expensesId, Application.Dtos.ExpensesDto expenses);

        /// <summary>
        /// Deletes an existing expenses record.
        /// </summary>
        /// <param name="expensesId">The identifier of the record be deleted.</param>
        /// <returns>The response containing the result of operation.</returns>
        Task<ResponseDto> DeleteExpensesAsync(int expensesId);
    }
}
