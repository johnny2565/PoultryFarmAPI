using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.MilkProduction;
using PoultryFarmAPI.Domain.Entities;
using PoultryFarmAPI.Infrastructure.Data;

namespace PoultryFarmAPI.Application.Services.MilkProductionService
{
    /// <summary>
    /// Service that is responsible for handling all the milkproduction operations, this includes:
    /// CREAT, READY, UPDATE, and DELETE
    /// </summary>
    public class MilkProductionService : IMilkProductionService
    {
        /// <summary>
        /// Injecting the AppDbContext, required for database operations
        /// </summary>
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private ResponseDto _response;
        public MilkProductionService(AppDbContext dbContext, IMapper mapper) 
        {
            // Assigning injected context to a private field
            _dbContext = dbContext;
            _mapper = mapper;

            // Assigning and Initializing standard response
            _response = new ResponseDto();
        }

        /// <summary>
        /// Function for handling the creating of new milk-production record
        /// </summary>
        /// <param name="milkProduction"></param>
        /// <returns></returns>
        public async Task<ResponseDto> AddNewMilkProductAsync(MilkProductionDto milkProduction)
        {
            try
            {
                // Querying databse for milked cattle records 
                var getCattle = await _dbContext.Cattles.SingleAsync(x => x.Id == milkProduction.CowId);
                
                // Checking if the returned result is valid, a null result returns, invalid responses to the client
                if(getCattle == null)
                {
                    _response.Message = $"Cattle with {milkProduction.CowId}, does not exist";
                    _response.Success = false;
                    return _response;
                }

                // Converting incoming payload to milkproduction entity, via mapping
                var milkProductionEntity = _mapper.Map<Domain.Entities.MilkProduction>(milkProduction);

                // Assigning cattleId to the record, for relationship purposes
                milkProductionEntity.CowId = getCattle.Id;

                // Assigning cattle entity to the cattle property of milkproduction classs, for cascading purposes 
                milkProductionEntity.Cattle = getCattle;

                // Assigning entry date
                //milkProductionEntity.Date = DateTime.UtcNow;
                milkProductionEntity.Date = DateOnly.FromDateTime(DateTime.UtcNow);

                // Adding recording to milkproduction database
                await _dbContext.MilkProductions.AddAsync(milkProductionEntity);

                //Saving changes to the database
                await _dbContext.SaveChangesAsync();

                // Response returned on a successfull execution
                _response.Message = "Record added successfully";
            }
            catch (Exception ex) 
            {
                // Catches exceptions and returns failed execution operation, message
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }


        /// <summary>
        /// Function for deleting removing milk-production records
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseDto> DeleteMilkProductionAsync(int id)
        {
            try
            {
                // Querying database for record to be deleted
                var result = await _dbContext.MilkProductions.SingleAsync(x => x.Id == id);
              
                // Checking query result for validity or null. A null response, returns failed operation message.
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "Record does not exist";
                    return _response;
                }

                // Removing record from database
                _dbContext.MilkProductions.Remove(result);

                // Saving effected changes to database
                await _dbContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                // Catches exceptions and return a failed operation response
                _response.Message = ex.Message;
                _response.Success = false;
            }

            return _response;
        }

        /// <summary>
        /// Function for fetching a milk-production record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseDto> GetMilkProductionByIdAsync(int id)
        {

           try
           {
                // Querying database to verify if record exists
                var result = await _dbContext.MilkProductions.SingleAsync(x=>x.Id  == id);

                // Checking the vaidity of the returned result. If not valid a failed response is returned
                if(result == null)
                {
                    _response.Message = "Record does not exist";
                    _response.Success = false;
                    return _response;
                }

                // Removing the record from database
                // _dbContext.MilkProductions.Remove(result);

                // Saving changes to database
                //await _dbContext.SaveChangesAsync();
                _response.Result = result;
           }
           catch(Exception ex)
           {
                // Catches exceptions and returns failed operation message
                _response.Success = false;
                _response.Message = ex.Message;
           }

           return _response;
        }

        /// <summary>
        /// Function to get milk-production by cowId
        /// </summary>
        /// <param name="cowId"></param>
        /// <returns></returns>
        public async Task<ResponseDto> GetMilkProductionByCowIdAsync(int cowId)
        {
            try
            {
                // Querying the database for a record with a cowId
                var result = await _dbContext.MilkProductions.SingleAsync(x=>x.CowId == cowId);
                
                // Checking the validity of the result of the query
                if (result == null) 
                {
                    _response.Message = "No record found";
                    _response.Success = false;
                    return _response;
                }
            }
            catch (Exception ex) 
            {
                // Catches the exception and error and returns it to the controller
                _response.Message = ex.Message;
                _response.Success = false;
            }

            return _response;
        }

        /// <summary>
        ///  Function to get milk-record by date
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<ResponseDto> GetMilkProductionByDateAsync(DateOnly date)
        {
            try
            {
                // Querying the database for records
                var result = await _dbContext.MilkProductions.Where(x=>x.Date == date).ToListAsync();
               
                // Validating the result of the query and returning the response, depending upon a failed outcome
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "Record does not exist";
                    return _response;
                }

                // Filtering the selected records to just the provided date
                // result.Where(x => x.Date == date);

                // Assigning the result
                _response.Result = result;

            }
            catch (Exception ex) 
            {
                // Catches the exception and errors, that are return as responses 
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }



        /// <summary>
        /// Function for get-all the records from database
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDto> GetMilkProductionsAsync()
        {
            try
            {
                // Querying and Fetching records from database 
                var listOfProductedMilkRecords = await _dbContext.MilkProductions.ToListAsync();
                
                // Checking if records results are null. If result is zero(0) it returns a `No record found` response
                if(listOfProductedMilkRecords.Count == 0)
                {
                    _response.Success = false;
                    _response.Message = "No records found";
                    return _response;
                }

                // Converting result to Dto format, for abstraction purposes
                var listOfProductedMilkRecordsDto = _mapper.
                                                    Map<IEnumerable<MilkProductionDto>>(listOfProductedMilkRecords);

                // Assigning result to the standard response Result property
                _response.Result = listOfProductedMilkRecordsDto;
            }
            catch (Exception ex) 
            {
                // Catches exceptions and errors, which is returned to the client.
                _response.Message = ex.Message;
                _response.Success = false;
            }

            return _response;
        }


        /// <summary>
        /// Function for Updating the milk-production records
        /// </summary>
        /// <param name="id"></param>
        /// <param name="milkProduction"></param>
        /// <returns></returns>
        
        public async Task<ResponseDto> UpdateMilkProductionAsync(int id, MilkProductionDto milkProduction)
        {
            try
            {
                // Querying the database for record to be updated
                var result = await _dbContext.MilkProductions.SingleAsync(x=> x.Id == id);
                
                // Checking the validity of the result. A null resutl will return a corresponsing response to the client as seen below
                if(result == null)
                {
                    _response.Message = "No records found";
                    _response.Success = false;
                    return _response;
                }

                // making the changes, by means of mapping, this assigns the new values in place
                _mapper.Map(milkProduction, result);

                // Updating the changes 
                _dbContext.MilkProductions.Update(result);

                // Saving the updated changes to database
                await _dbContext.SaveChangesAsync();


                _response.Message = "Record Updated Succcessfully"; 
            }
            catch(Exception ex)
            {
                // Catches exceptions and errors and returns these as respectively to the client
                _response.Success = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        /// <summary>
        /// Retrieves a daily record for milk product
        /// 
        /// The method groups milk production records by date and calculates
        /// the total quantity of milk produce each day
        /// </summary>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing a collection of daily summaries.
        /// Each summary contain the production date and the total milk produced on that date.
        /// Returns a failed response if no records exist.
        /// </returns>
        public async Task<ResponseDto> GetMilkProductionDailySummaryAsync()
        {
            try
            {

                // Group the records by date calculate total production per day
                var result = await _dbContext.MilkProductions
                                    .GroupBy(x => x.Date)
                                    .Select(group => new
                                    {
                                        Date = group.Key,
                                        TotalMilkProduced = group.Sum(x => x.TotalMilk)
                                    })
                                    .OrderBy(x => x.Date)
                                    .ToListAsync();
                

                // Validate whether any summary record was generated
                if(!result.Any())
                {
                    _response.Success = false;
                    _response.Message = "No milk production records found";
                    return _response;
                }

                // Assign result to the response object
                _response.Result = result;

            }
            catch(Exception ex)
            {
                // Handle unexpected errors and return a failed response
                _response.Success = false;
                _response.Message= ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// Retrieves a monthly summary of milk production
        /// 
        /// The method groups milk production by milk and year,
        /// then calculates the total quantity of milk produced for each month.
        /// </summary>
        /// 
        /// <returns>
        /// A <see cref="ResponseDto"/> containing a collection of monthly summaries.
        /// Each summary includes the month and total milk produced
        /// Returns a failed response if no record exist
        /// </returns>
        public async Task<ResponseDto> GetMilkProdutionMonthlySummaryAsync()
        {

            try
            {
                // Groups records by month, then calculate total production
                var result = await _dbContext.MilkProductions
                                    .GroupBy(x=> new {x.Date.Month,  x.Date.Year})
                                    .Select(group=>new 
                                     {
                                        Year = group.Key.Year,
                                        Month = group.Key.Month,
                                        TotalMilkProduction = group.Sum(x=>x.TotalMilk)
                                     })
                                    .OrderBy(x=>x.Year)
                                    .ThenBy(x=>x.Month)
                                    .ToListAsync();


                // Validate the result
                if(!result.Any())
                {
                    _response.Message = "Record does not exist";
                    _response.Success = false;
                    return _response;
                }

                // Assign the result to the response object
                _response.Result = result;
            }
            catch(Exception ex)
            {
                // Handle unexpected errors and return a failed response
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }
    }
}
