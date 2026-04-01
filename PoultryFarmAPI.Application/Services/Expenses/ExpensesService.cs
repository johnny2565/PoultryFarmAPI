using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Infrastructure.Data;

namespace PoultryFarmAPI.Application.Services.Expenses
{
    /// <summary>
    /// Provide implementation for managing expenses records
    /// Handles creation, retrival, update, deletion and reporting operation
    /// </summary>
    public class ExpensesService : IExpensesService
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private ResponseDto _response;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpensesService"/> class.
        /// </summary>
        /// <param name="dbContext"> Database context used for data access. </param>
        /// <param name="mapper"> Mapper used for converting between entities and DTOs </param>
        public ExpensesService(AppDbContext dbContext, IMapper mapper) 
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        /// <summary>
        /// Creates a new Expenses record 
        /// </summary>
        /// <param name="expenses"> The expenses record to be created </param>
        /// <returns> A response containing the result of the operation. </returns>
        public async Task<ResponseDto> AddNewExpensesRecordAsync(Application.Dtos.ExpensesDto expenses)
        {

            try
            {
                // Map DTO to entity
                var expensesEntity = _mapper.Map<Domain.Entities.Expenses>(expenses);
                await _dbContext.Expenses.AddAsync(expensesEntity);
                await _dbContext.SaveChangesAsync();

                _response.Message = "Record added successfully";
            }
            catch(Exception ex)
            {
                _response.Success = false;
                _response.Message = ex.Message;

            }

            return _response;
        }

        /// <summary>
        /// Delete an expenses record.
        /// </summary>
        /// <param name="expensesId">The identifier of the record to be delete.</param>
        /// <returns>A response containing the result of the operation.</returns>
        
        public async Task<ResponseDto> DeleteExpensesAsync(int expensesId)
        {
            try
            {
                // Find record to delete
                var result = await _dbContext.Expenses.SingleAsync(x=>x.Id == expensesId);

                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "Records does'nt exist";
                    return _response;
                }

                _dbContext.Expenses.Remove(result);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// Retrieves all expenses record
        /// </summary>
        /// <returns>A response containing all expenses records</returns>
        
        public async Task<ResponseDto> GetExpensesAsync()
        {
            try
            {
                var records = await _dbContext.Expenses.ToListAsync();
                if (!records.Any())
                {
                    _response.Success = false;
                    _response.Message = "No records founds.";
                    return _response;
                }

                // Map Entity to DTO
                var recordsDto = _mapper.Map<IEnumerable<Application.Dtos.ExpensesDto>>(records);

                // Assign records result to response object
                _response.Result = recordsDto;
            }

            catch (Exception ex)
            {
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expensesCategory"></param>
        /// <returns></returns>
        public async Task<ResponseDto> GetExpensesByCategoryAsync(string expensesCategory)
        {
            try
            {
                var records = await _dbContext.Expenses
                                    .Where(x=>x.Category.ToLower() == expensesCategory.ToLower())
                                    .ToListAsync(); 

                if(!records.Any())
                {
                    _response.Message = "No expenses found for the specified category";
                    _response.Success = false;
                    return _response;
                }

                // Assign the retrieved result to the response
                _response.Result = records;
            }
            catch(Exception ex)
            {
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// Retrieves expenses record by its identifier
        /// </summary>
        /// <param name="expensesId"> The identifier of the record</param>
        /// <returns>A response containing the requested record</returns>
        public async Task<ResponseDto> GetExpensesByIdAsync(int expensesId)
        {
            try
            {
                // Find record to return as response
                var record = await _dbContext.Expenses.SingleAsync(x => x.Id == expensesId);
                
                if(record == null)
                {
                    _response.Success = false;
                    _response.Message = "No record found.";
                    return _response;
                }

                // Map Entity to DTO
                var recordDto = _mapper.Map<Application.Dtos.ExpensesDto>(record);
                _response.Result = recordDto;
            }
            catch(Exception ex)
            {
                _response.Success = false;
                _response.Message = ex.Message;
            }
            return _response;
        }


        /// <summary>
        /// Retrieves all expense records that belong to a specified category.
        /// </summary>
        /// <param name="expensesCategory">
        /// The category used to filter expense records (for example: Feed, Transport, Medication, Maintenance).
        /// </param>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing the list of expenses that match the provided category.
        /// Returns a failed response if no records are found or an error occurs.
        /// </returns>
        //public async Task<ResponseDto> GetExpensesByCategoryAsync(string expensesCategory)
        //{
        //    try
        //    {
        //        // Retrieve all expenses that match the specified category
        //        var result = await _dbContext.Expenses
        //            .Where(x => x.ExpensesCategory == expensesCategory)
        //            .ToListAsync();

        //        // Check if no record exists for the provided category
        //        if (!result.Any())
        //        {
        //            _response.Success = false;
        //            _response.Message = "No expenses found for the specified category";
        //            return _response;
        //        }

        //        // Assign the result to the response object
        //        _response.Result = result;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle unexpected errors
        //        _response.Success = false;
        //        _response.Message = ex.Message;
        //    }

        //    return _response;
        //}


        // ========= By cat anoni =====

        /// <summary>
        /// Retrieves all expense records that belong to a specified category.
        /// </summary>
        /// <param name="expensesCategory">
        /// The category used to filter expense records (e.g., Feed, Maintenance, Transport).
        /// </param>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing the list of expenses that match the provided category.
        /// Returns a failed response if no matching records are found.
        /// </returns>
        //public async Task<ResponseDto> GetExpensesByCategoryAsync(string expensesCategory)
        //{
        //    try
        //    {
        //        // Retrieve expenses that match the specified category
        //        var result = await _dbContext.Expenses
        //            .Where(x => x.Category.ToLower() == expensesCategory.ToLower())
        //            .ToListAsync();

        //        // Validate if any record was found
        //        if (!result.Any())
        //        {
        //            _response.Success = false;
        //            _response.Message = "No expenses found for the specified category";
        //            return _response;
        //        }

        //        // Assign the retrieved records to the response
        //        _response.Result = result;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Capture unexpected errors
        //        _response.Success = false;
        //        _response.Message = ex.Message;
        //    }

        //    return _response;
        //}

        // ========= ==================


        /// x.Category.ToLower().Trim() == expensesCategory.ToLower().Trim()




        // ******************************************

        /// <summary>
        /// Retrieves a monthly summary of expenses.
        /// 
        /// The method groups expenses by year and month and calculates
        /// the total amount spent in each month.
        /// </summary>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing a collection of monthly expense summaries.
        /// Each record includes the year, month, and total expenses.
        /// </returns>
        //public async Task<ResponseDto> GetExpensesByMonthAsync()
        //{
        //    try
        //    {
        //        // Group expenses by year and month and calculate total expenses
        //        var result = await _dbContext.Expenses
        //            .GroupBy(x => new { x.Date.Year, x.Date.Month })
        //            .Select(group => new
        //            {
        //                Year = group.Key.Year,
        //                Month = group.Key.Month,
        //                TotalExpenses = group.Sum(x => x.Amount)
        //            })
        //            .OrderBy(x => x.Year)
        //            .ThenBy(x => x.Month)
        //            .ToListAsync();

        //        // Validate if any summary record exists
        //        if (!result.Any())
        //        {
        //            _response.Success = false;
        //            _response.Message = "No expense records found";
        //            return _response;
        //        }

        //        // Assign result to response object
        //        _response.Result = result;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle unexpected errors
        //        _response.Success = false;
        //        _response.Message = ex.Message;
        //    }

        //    return _response;
        //}
        // ******************************************



        /// <summary>
        /// Retrieves a monthly summary of expenses.
        /// 
        /// The method groups expense records by month and year and calculates
        /// the total amount spent for each month.
        /// </summary>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing a collection of monthly expense summaries.
        /// Each summary includes the year, month, and total expenses for that month.
        /// Returns a failed response if no records exist.
        /// </returns>
        //public async Task<ResponseDto> GetExpensesByMonthAsync()
        //{
        //    try
        //    {
        //        // Group expenses by year and month, then calculate the total amount spent
        //        var result = await _dbContext.Expenses
        //            .GroupBy(x => new { x.Date.Year, x.Date.Month })
        //            .Select(group => new
        //            {
        //                Year = group.Key.Year,
        //                Month = group.Key.Month,
        //                TotalExpenses = group.Sum(x => x.Amount)
        //            })
        //            .OrderBy(x => x.Year)
        //            .ThenBy(x => x.Month)
        //            .ToListAsync();

        //        // Validate if any monthly summary was generated
        //        if (!result.Any())
        //        {
        //            _response.Success = false;
        //            _response.Message = "No expense records found";
        //            return _response;
        //        }

        //        // Assign the result to the response object
        //        _response.Result = result;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle unexpected errors
        //        _response.Success = false;
        //        _response.Message = ex.Message;
        //    }

        //    return _response;
        //}


        public async Task<ResponseDto> GetExpensesByMonthAsync()
        {
            try
            {
                var result = await _dbContext.Expenses
                                   .GroupBy(x => new { x.Date.Year, x.Date.Month })
                                   .Select(group => new
                                   {
                                       Year = group.Key.Year,
                                       MonthNumner = group.Key.Month,
                                       TotalExpenses = group.Sum(x => x.Amount)
                                   })
                                   .OrderBy(x => x.Year)
                                   .ThenBy(x => x.MonthNumner)
                                   .ToListAsync();

                // Convert Number to month Name
                var formattedResult = result.Select(x => new
                {
                    x.Year,
                    Month = new DateTime(x.Year, x.MonthNumner,1).ToString("MMMM"),
                    x.TotalExpenses
                });

                _response.Result = formattedResult;
            }
            catch (Exception ex) 
            {
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// Update an existing expenses record
        /// </summary>
        /// <param name="expensesId">The identifier of the record to update.</param>
        /// <param name="expenses">The updated expenses data.</param>
        /// <returns>A response containing the response</returns>
        public async Task<ResponseDto> UpdateExpensesAsync(int expensesId, Dtos.ExpensesDto expenses)
        {
            try
            {
                // Find record to be updated
                var record = await _dbContext.Expenses.SingleAsync(x => x.Id == expensesId);

                if(record == null)
                {
                    _response.Message = "No record found.";
                    _response.Success = false;
                    return _response;
                }

                // Map DTO into Entity
                _mapper.Map(expenses, record);
                _dbContext.Expenses.Update(record);
                await _dbContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }
    }
}
