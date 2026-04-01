using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Auth;
using PoultryFarmAPI.Domain.Entities;
using PoultryFarmAPI.Infrastructure.Data;

namespace PoultryFarmAPI.Application.Services.User
{
    public class UserService : IUserService
    {
        //Declarinng parameters, that are to be injected and evoked during execution
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;
        private ResponseDto _response;
        
        //Defining a constructor with the neccessary parameters that are to be injected at runtime
        public UserService(AppDbContext dbContext, IMapper mapper, IAuthService authService) 
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _authService = authService;
            _response = new ResponseDto();
        }
        public async Task<ResponseDto> GetAllStaffAsync()
        {

            try
            {
                //This calls the staff database to fetch all the records in it 
                var result = await _dbContext.Users.ToListAsync();
                //The codeblock below check for a valid result, if it's null it results an empty list
                if(result == null)
                {
                    _response.Message = "No Records Found";
                    _response.Success = false;
                    return _response;
                }

                //else if it finds data it processes them and return the appropriate result to the controller

                //Mapping the list of staff it to StaffDto
                var staffListDto = _mapper.Map<IEnumerable<StaffDto>>(result);

                //Preparing it for the display on the controller, by writting results to ResponseDto
                _response.Result = staffListDto;
                _response.Message = "List of Staff";
            }
            catch (Exception ex) 
            {
                //Returns results to the controller, in case of a failed request, showing the success status, and the cause of failure
                _response.Success = false;
                _response.Message = ex.Message;
            }

            //Sending result to the controller
            return _response;
        }

        public async Task<ResponseDto> GetStaffByIdAsync(int staffId)
        {
            try
            {
                //Quering the database to see if user exists
                var result = await _dbContext.Users.Where(x=>x.Id == staffId).FirstOrDefaultAsync();
                //Checking for the validness of the result
                if (result == null)
                {
                    _response.Success = false;
                    _response.Message = "User does not exist";
                    return _response;
                }

                //Returns user record for a valid result after processing

                //Converting from Staff Entity to StaffDto
                var staffDto = _mapper.Map<StaffDto>(result);
                
                //Preparing response for Controller 
                _response.Result = staffDto;
                
            }
            catch(Exception ex) 
            {
                //Returns result incase of failure with details on the request success status and the cause of failure
                _response.Success = false;  
                _response.Message = ex.Message;
            }

            //Sending result to the controller
            return _response;
        }

        public async Task<ResponseDto> RegisterNewStaffAsync(StaffDto staff)
        {
           
           try
           {
                //Converting from StaffDto into a Staff Entity
                var staffEntity = _mapper.Map<Staff>(staff);

                //Assigning a role
                staffEntity.Role = string.IsNullOrEmpty(staffEntity.Role) ? "User" : staffEntity.Role;
                //Adding record to database
                await _dbContext.Users.AddAsync(staffEntity);
                
                //Declaring and assigning value
                var credentials = new Credential 
                { 
                    Email = staffEntity.Email, 
                    Password = "123456789",
                    CreatedAt = DateTime.Now,
                    Role = staffEntity.Role,
                    HashPassword = "123456789",
                    RefreshToken = ""
                };

                //Saving the changes made to the database
                await _dbContext.Credentials.AddAsync(credentials);
                //Saving the changes made to the database
                await _dbContext.SaveChangesAsync();
                // Writting the result to ResponseDto for display in the controller
                _response.Message = $"You have successfully added {staff.Name.ToUpper()} as a new staff";
           }
           catch(Exception ex)
           {
                //Returns result incase of failure, with the request success status and the reason for failure
                _response.Success = false;
                _response.Message = ex.Message;
           }

            //Sending result to the controller
            return _response;
        }

        public async Task<ResponseDto> RemoveStaffAsync(int staffId)
        {
            try
            {
                //Querying the database for a result on the staff, using the staffId
                var result = await _dbContext.Users.FirstOrDefaultAsync(x=>x.Id == staffId);
                //Checking the result for validness
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "User does not exist";
                    return _response;
                }

                //Removing record from database
                 _dbContext.Users.Remove(result);
                await _dbContext.SaveChangesAsync();

                //Returning response to the controller
                _response.Message = "User record has been deleted successfully";
            }
            catch(Exception ex)
            {
                // This is the result returned incase of a failed request, which contains the cause of failure and the request success status
                _response.Success = false;
                _response.Message = ex.Message;
            }

            //Sending result to the controller
            return _response;
        }

        public async Task<ResponseDto> UpdateStaffRecordAsync(int staffId, StaffDto staff)
        {
            try
            {
                //Querying database for user record
                var result = await _dbContext.Users.FirstOrDefaultAsync(x=>x.Id == staffId);
                //Checking the validness of the result obtained
               
                //The codeblock below returns an empty result, with a corresponsing message to the controller, if record does not exist
                if(result == null)
                {
                    _response.Success = false;
                    _response.Message = "User does not exist";
                    return _response;
                }

                //Mapping the changes
                var staffEntity = _mapper.Map(staff,result);

                //Saving changes to database
                _dbContext.Users.Update(staffEntity);
                await _dbContext.SaveChangesAsync();

                _response.Message = "Staff record(s) updated successfully";
            }
            catch (Exception ex) 
            {
                //This codeblock returns a result to the controller, when the request fails, containing the reason for failure.
                _response.Success = false;
                _response.Message = ex.Message;
            }

            //Sending result to the controller
            return _response;
        }
    }
}
