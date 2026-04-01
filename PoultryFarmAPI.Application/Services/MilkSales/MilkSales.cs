using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Domain.Entities;
using PoultryFarmAPI.Infrastructure.Data;

namespace PoultryFarmAPI.Application.Services.MilkSales
{
    /// <summary>
    /// Service that is responsible for handling all the milksales operations, this includes:
    /// CREATE, READ, UPDATE and DELETE
    /// </summary>
    public class MilkSales : IMilkSales
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _dbContext;
        private ResponseDto _responses;

        /// <summary>
        /// Initialize a new instance of the <see cref="MilkSales"/> class.
        /// </summary>
        /// <param name="mapper">Mapper used for converting between entities and DTO.</param>
        /// <param name="dbContext">Database context used for data access.</param>

        public MilkSales(IMapper mapper, AppDbContext dbContext) 
        {
            _mapper = mapper;
            _dbContext = dbContext;
            _responses = new ResponseDto();
        }

        /// <summary>
        /// Creates a new milk sales record
        /// </summary>
        /// <param name="record">The milk production record to be created</param>
        /// <returns>A record containing the result of the operatiopn</returns>
        public async Task<ResponseDto> AddNewMilkSalesRecordAsync(MilkSaleDto record)
        {
            try
            {
                var mappedToEntity = _mapper.Map<MilkSale>(record);
                await _dbContext.MilkSales.AddAsync(mappedToEntity);
                await _dbContext.SaveChangesAsync();
                _responses.Message = "Record added successfully";
            }
            catch (Exception ex) 
            {
                _responses.Success = false;
                _responses.Message = ex.Message;
            }

            return _responses;
        }

        /// <summary>
        /// Deletes the milk sales
        /// </summary>
        /// <param name="id">The identifier of the record to delete</param>
        /// <returns>A response containing the result of operation.</returns>
        public async Task<ResponseDto> DeleteMilkSalesRecordAsync(int id)
        {
            try
            {
                var record = await _dbContext.MilkSales.SingleAsync(x => x.Id == id);
                
                if(record == null)
                {
                    _responses.Success = false;
                    _responses.Message = "No information matching this record was found";
                    return _responses;
                }

                _dbContext.MilkSales.Remove(record);
                await _dbContext.SaveChangesAsync();
            }
            catch(Exception ex) 
            {
                _responses.Success = false;
                _responses.Message = ex.Message;
            }

            return _responses;
        }

        /// <summary>
        ///  Retrieves the records of sales
        /// </summary>
        /// <returns>The response containing the result of operations.</returns>
        public async Task<ResponseDto> GetAllMilkSalesAsync()
        {
            try
            {
                var records = await _dbContext.MilkSales.ToListAsync();
                var recordsToDto = _mapper.Map<IEnumerable<MilkSaleDto>>(records);
                _responses.Result = recordsToDto;
            }
            catch(Exception ex)
            {
                _responses.Success = false;
                _responses.Message = ex.Message;
            }
            return _responses;
        }

        /// <summary>
        ///  Retrieves a milk sales operation by its identifier
        /// </summary>
        /// <param name="id">The identifier of record to delete</param>
        /// <returns>The responses containing the result operation.</returns>
        public async Task<ResponseDto> GetMilkSalesByIdAsync(int id)
        {
            try
            {
                var record = await _dbContext.MilkSales.SingleAsync(x=>x.Id == id);

                if(record == null)
                {
                    _responses.Message = "No record found";
                    _responses.Success = false;
                    return _responses;
                }

                var recordToDto = _mapper.Map<MilkSaleDto>(record);
                _responses.Result = recordToDto;
            }
            catch (Exception ex) 
            {
                _responses.Success = false;
                _responses.Message = ex.Message;
            }
            return _responses;
        }

        /// <summary>
        ///  Updates the milk sales record
        /// </summary>
        /// <param name="id">The identifier of the record to update</param>
        /// <param name="sale">The updated record</param>
        /// <returns>Response containing the result operation </returns>
        public async Task<ResponseDto> UpdateMilkSalesRecordAsync(int id, MilkSaleDto sale)
        {
            try
            {
                var record = await _dbContext.MilkSales.SingleAsync(x=>x.Id == id);
                
                if(record == null)
                {
                    _responses.Message = "No record found";
                    _responses.Success = false;
                    return _responses;
                }

                _mapper.Map(sale, record);
                _dbContext.MilkSales.Update(record);
                await _dbContext.SaveChangesAsync();

            }
            catch(Exception ex)
            {
                _responses.Success = false;
                _responses.Message = ex.Message;
            }
            return _responses;
        }


        /// <summary>
        /// Retrieves daily sales production summary.
        /// Groups records by date and calculate total milk per day
        /// </summary>
        /// <returns>A response containing daily production summaries</returns>
        public async Task<ResponseDto> GetMilkSalesDailyRevenueRecordsAsync()
        {
            try
            {
                var record = await _dbContext.MilkSales
                                             .GroupBy(x => x.Date)
                                             .Select(group=> new
                                             {
                                                 Date = group.Key,
                                                 TotalExpenses = group.Sum(x=>x.TotalAmount)
                                             })
                                             .OrderBy(x=>x.Date)
                                             .ToListAsync();
                
                if(!record.Any())
                {
                    _responses.Success = false;
                    _responses.Message = "No records found";
                    return _responses;
                }

                _responses.Result = record;
            }
            catch(Exception ex) 
            {
                _responses.Success = false;
                _responses.Message = ex.Message;
            }

            return _responses;
        }

        /// <summary>
        /// Retrives monthly sales production summary
        /// Group records by month and year and calcluate TotalExpenses
        /// </summary>
        /// <returns>A responses containing the result of the operation</returns>
        public async Task<ResponseDto> GetMilkSalesMonthlyRevenueRecordsAsync()
        {
            try
            {
                var records = await _dbContext.MilkSales.GroupBy(x => new { x.Date.Year, x.Date.Month })
                                                        .Select(group => new
                                                        {
                                                            Year = group.Key.Year,
                                                            MonthInNumber = group.Key.Month,
                                                            TotalExpenses = group.Sum(x => x.TotalAmount)
                                                        })
                                                        .OrderBy(x => x.Year)
                                                        .ThenBy(x => x.MonthInNumber)
                                                        .ToListAsync();

                var formattedResult = records.Select(x => new
                {
                    x.Year,
                    Month = new DateTime(x.Year, x.MonthInNumber, 1).ToString("MMMM"),
                    x.TotalExpenses
                });

                _responses.Result = formattedResult;
            }
            catch (Exception ex) 
            {
                _responses.Success = false;
                _responses.Message = ex.Message;
            }

            return _responses;
        }
    }
}
