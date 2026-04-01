
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Domain.Entities;
using PoultryFarmAPI.Infrastructure.Data;

namespace PoultryFarmAPI.Application.Services.Cattle
{
    /// <summary>
    /// Service responsible for cattle operations
    /// Such as add, remove, update, delete and fetch
    /// </summary>
    public class CattleService : ICattleService
    {
        // Database context used for accessing cattle record
        private readonly AppDbContext _dbContext;

        // IMapper interface for mapping from Dto to entity and vice-versa
        private readonly IMapper _mapper;

        // Standard response object returned by cattle service
        private ResponseDto _response;


        /// <summary>
        /// Constructor used for dependency inject
        /// Initialzes the object need for cattle operations
        /// </summary>
        /// <param name="dbContext"></param>
        public CattleService(AppDbContext dbContext, IMapper mapper) 
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        /// <summary>
        /// For handling the operation for adding new cattles.
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDto> AddNewCattleAsync(CattleDto cattle)
        {
            try
            {
                // mapping the incoming payload into the cattle entity
                var cattleEntity = _mapper.Map<Domain.Entities.Cattle>(cattle);

                // Converting the date to fit the model acceptable by Postgres
                cattleEntity.DateOfBirth = DateTime.UtcNow;

                // Writting the new record to the database
                await _dbContext.Cattles.AddAsync(cattleEntity);

                // Saving the records to database
                await _dbContext.SaveChangesAsync();

                _response.Message = "Cattle record added successfully";
            }
            catch (Exception ex) 
            {
                // Catches exception and returns the failed response
                _response.Message = ex.Message;
                _response.Success = false;
            }

            return _response;
        }

        /// <summary>
        /// Handles delete operations on the cattle database
        /// </summary>
        /// <param name="cattleId"></param>
        /// <returns></returns>
        public async Task<ResponseDto> DeleteCattleAsync(int cattleId)
        {
            try
            {
                // Checking for the existence of record
                var result = await _dbContext.Cattles.SingleOrDefaultAsync(x=>x.Id ==  cattleId);
                
                // Handles invalid result responses
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "Record does not exist";
                    return _response;
                }

                // Removes selected records
                _dbContext.Cattles.Remove(result);

                //Saving Changes
                await _dbContext.SaveChangesAsync();

                // Returns success response
                _response.Message = "Record deleted successfully";

            }
            catch (Exception ex)
            {
                // Catches and returns exceptions in the responses
                _response.Message = ex.Message;
                _response.Success = false;
            }

            return _response;
        }


        /// <summary>
        /// For fetching result for a single user, using the ID
        /// </summary>
        /// <param name="cattleId"></param>
        /// <returns></returns>
        public async Task<ResponseDto> GetCattleByIdAsync(int cattleId)
        {
            try
            {
                // Querying the database for specific record
                var result = await _dbContext.Cattles.SingleOrDefaultAsync(x => x.Id == cattleId);

                // Checking for a valid result
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "Record does not exist";
                    return _response;
                }

                // Assigning the result to a the response properties
                _response.Result = result;
            }
            catch(Exception ex)
            {
                // Catching and returning the error to the response
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// For fetching records from the database
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDto> GetCattlesAsync()
        {
            try
            {
                // Retrieving data from database
                var listOfCattleEntity = await _dbContext.Cattles.ToListAsync();

                // Mapping the entity to dto
                var listOfCattleDto = _mapper.Map<IEnumerable<CattleDto>>(listOfCattleEntity);

                // Assigning the mapped value to the result property of response
                _response.Result = listOfCattleDto;

            }
            catch(Exception ex)
            {
                // Catching the result and returning the response with error details
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        /// <summary>
        /// The method for updating the cattle record 
        /// </summary>
        /// <param name="cattleId"></param>
        /// <returns></returns>
        public async Task<ResponseDto> UpdateCattleAsync(int cattleId, CattleDto cattleDto)
        {
            try
            {
                // Checking for the existing of the result
                var result = await _dbContext.Cattles.SingleOrDefaultAsync(x => x.Id == cattleId);

                // The block for handling the result of the query above, if it turns out null
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "No record found";
                    return _response;
                }

                // mapping the incoming changes from payload to existing return from Db
                _mapper.Map(cattleDto, result);

                result.DateOfBirth = DateTime.UtcNow;

                // Updating the changes 
                _dbContext.Cattles.Update(result);

                // Saving changes to Db
                await _dbContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                // Catches exceptions and return failed response
                _response.Success = false;
                _response.Message = ex.Message;
            }

            return _response;
        }
    }
}
