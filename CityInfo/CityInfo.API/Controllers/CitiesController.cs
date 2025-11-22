// Đảm bảo namespace này chứa CityDto, CityForCreationOrUpdateDto và CitiesDataStore
using AutoMapper;
using CityInfo.API.Models;
using CityInfo.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace CityInfo.API.Controllers
{
    [ApiController]
    [Route("api/cities")]
    public class CitiesController : ControllerBase
    {
        //private readonly ILogger<CitiesController> _logger;
        //private readonly IMailService _mailService;
        private readonly ICityInfoRepository _cityInfoRepository;
        private readonly IMapper _mapper;

        public CitiesController(ICityInfoRepository cityInfoRepository, IMapper mapper)//(ILogger<CitiesController> logger, IMailService localMailService)
        {
            //_logger = logger; // TODO: throw
            //_mailService = localMailService;
            _cityInfoRepository = cityInfoRepository;
            _mapper = mapper;
        }
        private List<CityDto> _dataStore => CitiesDataStore.Current.Cities;


        // --- 1. GET (Lấy tất cả thành phố) ---
        [HttpGet] 
        public async Task<ActionResult<IEnumerable<CityWithoutPointOfInterestDto>>> GetCities()
        {
            var cityEntities = await _cityInfoRepository.GetCitiesAsync();
            //var results = new List<CityWithoutPointOfInterestDto>();
            //foreach ( var cityEntity in cityEntities )
            //{
            //    results.Add(new CityWithoutPointOfInterestDto
            //    {
            //        Id = cityEntity.Id,
            //        Description = cityEntity.Description,
            //        Name = cityEntity.Name,
            //    });
            //}
            //return Ok(results); // maping thủ công
            //return Ok(_dataStore); // không sử dụng repository mà dùng datastore
            return Ok(_mapper.Map<IEnumerable<CityWithoutPointOfInterestDto>>(cityEntities));
        }
         
        // --- 2. GET by ID  ---
        [HttpGet("{id}")]
        public async Task<ActionResult<CityDto>> GetCity(int id, bool includePointOfInterest = false) // lấy những thành phố mà không có điểm tham quan
        {
            //var city = _dataStore.FirstOrDefault(c => c.id == id);

            //if (city == null)
            //{
            //    // trả về 404 
            //    return NotFound();
            //}

            //return Ok(city); // Lấy 1 thành phố cụ thể
            var city = await _cityInfoRepository.GetCityAsync(id, includePointOfInterest) ;
            if (city == null)
            {
                // trả về 404
                return NotFound();
            }
            if (includePointOfInterest)
            {
                return Ok(_mapper.Map<CityDto>(city));
            }    

            return Ok(_mapper.Map<CityWithoutPointOfInterestDto>(city)); 
        }

        // --- 3. POST (Tạo thành phố mới) ---
            [HttpPost]
            public ActionResult CreateCity([FromBody] PointOfInterestForCreationDto cityRequest)
            {
                // Tạo ID mới
                var maxId = _dataStore.Any() ? _dataStore.Max(c => c.id) : 0;

                var newCity = new CityDto
                {
                    id = maxId + 1,
                    Name = cityRequest.Name,
                    Description = cityRequest.Description
                };

                _dataStore.Add(newCity);

                //  trả về mã 201 Created 
                return CreatedAtRoute(
                    "GetCity",
                    new { id = newCity.id },
                    newCity);
            }

        // --- 4. PUT (Cập nhật hoàn toàn) ---
        [HttpPut("{id}")]
        public ActionResult UpdateCity(int id, [FromBody] PointOfInterestForCreationDto cityRequest)
        {
            var cityToUpdate = _dataStore.FirstOrDefault(c => c.id == id);

            if (cityToUpdate == null)
            {
                return NotFound();
            }

            cityToUpdate.Name = cityRequest.Name;
            cityToUpdate.Description = cityRequest.Description;

            // trả về mã 204 ( đã cập nhật thành công )
            return NoContent();
        }

        // --- 5. DELETE (Xóa) ---
        [HttpDelete("{id}")]
        public ActionResult DeleteCity(int id)
        {
            var cityToDelete = _dataStore.FirstOrDefault(c => c.id == id);

            if (cityToDelete == null)
            {
                return NotFound();
            }

            _dataStore.Remove(cityToDelete);

            // trả về 204 ( đã xóa thành công ) 
            return NoContent();
        }
        //[HttpGet("{id}/pointofinterests")]
        //public ActionResult GetPointsOfInterest(int id)
        //{
        //    throw new Exception("Exception sample"); // hiển thị lỗi chi tiết trong môi trường Development ( Không hiển thị trong các môi trường khác như Production ).
        //    try
        //    {
        //        var city = _dataStore.FirstOrDefault(c => c.id == id);

        //        if (city == null)
        //        {
        //            _logger.LogInformation($" City with {id} is not found when accessing point of interest. ");
        //            return NotFound();
        //        }

        //        // Trả về danh sách điểm tham quan của thành phố đó
        //        return Ok(city.PointsOfInterest);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogCritical($"Exception while geeting points of interest for city with id {id}", ex);
        //        return StatusCode(500, "A problem while handling your request");
        //    }
        //}
        [HttpDelete("{id}/pointofinterests/{pointOfInterestId}")]
        public ActionResult DeletePointOfInterest(int id, int pointOfInterestId)
        {
            var city = _dataStore.FirstOrDefault(c => c.id == id);
            if (city == null)
            {
                return NotFound("City is not found");
            }

            var poinOfInterestFromStore = city.PointsOfInterest.FirstOrDefault(c => c.Id == pointOfInterestId);
            if (poinOfInterestFromStore != null)
            {
                city.PointsOfInterest.Remove(poinOfInterestFromStore);
            }
            //_mailService.Send("Point of interest deleted", $"Point of interest {poinOfInterestFromStore.Name} with id {poinOfInterestFromStore.Id} was delete.");
            return NoContent();
        }
    }
}