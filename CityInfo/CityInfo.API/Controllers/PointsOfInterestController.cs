using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using CityInfo.API.Models;
using Microsoft.AspNetCore.JsonPatch;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using CityInfo.API.Services;

namespace CityInfo.API.Controllers
{
    [ApiController]
    [Route("api/pointsofinterest")]
    public class PointsOfInterestController : ControllerBase
    {
        private readonly ILogger <PointsOfInterestController> _logger;
        private readonly LocalMailService _mailService;
        public PointsOfInterestController ( ILogger<PointsOfInterestController> logger, LocalMailService localMailService)
        {
            _logger = logger; // TODO: throw
            _mailService = localMailService;
        }
        private List<CityDto> _dataStore => CitiesDataStore.Current.Cities;

        //--- 1. GET ALL(Lấy tất cả điểm tham quan của một thành phố) ---
        //GET /api/pointsofinterest/cities/1
        [HttpGet]
        public ActionResult GetPointsOfInterest(int cityId)
        {
            var city = _dataStore.FirstOrDefault(c => c.id == cityId);

            if (city == null)
            {
                // Nếu thành phố cha không tồn tại, trả về 404
                return NotFound();
            }

            // Trả về danh sách điểm tham quan của thành phố đó
            return Ok(city.PointsOfInterest);
        }

        // --- 2. GET BY ID (Lấy một điểm tham quan cụ thể) ---
        // GET /api/pointsofinterest/101/cities/1
        [HttpGet("{pointOfInterestId}", Name = "GetPointOfInterest")]
        public ActionResult<PointOfInterestDto> GetPointOfInterest(int cityId, int pointOfInterestId)
        {
            var city = _dataStore.FirstOrDefault(c => c.id == cityId);

            if (city == null)
            {
                _logger.LogWarning($"City with {cityId} is not found when accessing point of interest. "); // TODO: có các mức độ loglevel từ thấp đến cao như sau: trace, debug, information, warning, error, critical
                return NotFound();
            }

            var poi = city.PointsOfInterest.FirstOrDefault(p => p.Id == pointOfInterestId);

            if (poi == null)
            {
                // Nếu điểm tham quan con không tồn tại, trả về 404
                return NotFound();
            }

            return Ok(poi);
        }

        // --- 3. POST (Tạo điểm tham quan mới) ---
        // POST /api/pointsofinterest/cities/1
        [HttpPost]
        public ActionResult<PointOfInterestDto> CreatePointOfInterest(
            int cityId,
            [FromBody] PointOfInterestForCreationDto poiRequest)
        {

            var city = _dataStore.FirstOrDefault(c => c.id == cityId);
            if (city == null)
            {
                return NotFound();
            }

            // Tạo ID mới cho tài nguyên con
            var maxPoiId = city.PointsOfInterest.Any() ? city.PointsOfInterest.Max(p => p.Id) : 0;

            var newPoi = new PointOfInterestDto
            {
                Id = maxPoiId + 1,
                Name = poiRequest.Name,
                Description = poiRequest.Description
            };

            city.PointsOfInterest.Add(newPoi);

            // Trả về 201 Created và đường dẫn đến tài nguyên con mới
            return CreatedAtRoute(
                "GetPointOfInterest",
                new { cityId = cityId, pointOfInterestId = newPoi.Id },
                newPoi);
        }

        //PUT /api/pointsofinterest/cities/1
        [HttpPut("{pointofinterestid}/cities/{cityId}")]
        public ActionResult UpdatePointOfInterest(int cityId, int pointOfInterestId,
            [FromBody] PointOfInterestForUpdateDto pointOfInterest)
        {
            var city = _dataStore.FirstOrDefault(c => c.id == cityId);
            if (city == null)
            {
                return NotFound();
            }

            var pointOfInterestFromStore = city.PointsOfInterest.FirstOrDefault(c => c.Id == cityId);
            if (pointOfInterestFromStore == null)
            {
                return NotFound();
            }

            pointOfInterestFromStore.Name = pointOfInterest.Name;
            pointOfInterestFromStore.Description = pointOfInterest.Description;
            return NoContent();
        }

        // PATCH api/{pointOfInterestId}/cities/{cityId}
        [HttpPatch("{pointOfInterestId}/cities/{cityId}")]
        public ActionResult PartiallyUpdatePointOfInteres(int pointOfInterestId,int cityId,
            [FromBody] JsonPatchDocument <PointOfInterestForUpdateDto> patchDocument)
        {
            var city = _dataStore.FirstOrDefault(c => c.id == cityId);
            if (city == null)
            {
                return NotFound("City is not found");
            }

            var pointOfInterestFromStore = city.PointsOfInterest.FirstOrDefault(c => c.Id == pointOfInterestId);
            if (pointOfInterestFromStore == null)
            {
                var newPoiDto = new PointOfInterestForUpdateDto();
                patchDocument.ApplyTo(newPoiDto, ModelState);
                if (!ModelState.IsValid) { return BadRequest(400); }
                var maxPoiId = city.PointsOfInterest.Any() ? city.PointsOfInterest.Max(p => p.Id) : 0;
                var newPoi = new PointOfInterestDto
                {
                    Id = maxPoiId + 1,
                    Name = newPoiDto.Name,
                    Description = newPoiDto.Description
                };
                city.PointsOfInterest.Add(newPoi);

                return CreatedAtRoute(
                    "GetPointOfInterest",
                    new { cityId = cityId, pointOfInterestId = newPoi.Id },
                    newPoi);
            }
            else
            {
                //var obj2 = JsonConvert.DeserializeObject<PointOfInterestForUpdateDto>(patchDocument.ToString()); // TODO: có sử dụng thêm ApllyTo. //Nếu muốn sử dụng thì không sử dụng patchDocument.
                var pointOfInterestToPatch = new PointOfInterestForUpdateDto
                {
                    Name = pointOfInterestFromStore.Name,
                    Description = pointOfInterestFromStore.Description
                };
                patchDocument.ApplyTo(pointOfInterestToPatch, ModelState);
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                if (!TryValidateModel(pointOfInterestToPatch))
                {
                    return BadRequest(ModelState);
                } 
                pointOfInterestFromStore.Name = pointOfInterestToPatch.Name;
                pointOfInterestFromStore.Description = pointOfInterestToPatch.Description;

                return NoContent();
            }
        }
        [HttpDelete ("{pointOfInterestId}")]
        public ActionResult DeletePointOfInterest (int cityId, int pointOfInterestId)
        {
            var city = _dataStore.FirstOrDefault(c => c.id == cityId);
            if (city == null)
            {
                return NotFound("City is not found");
            }    

            var poinOfInterestFromStore = city.PointsOfInterest.FirstOrDefault(c => c.Id == pointOfInterestId);
            if (poinOfInterestFromStore != null)
            {
                city.PointsOfInterest.Remove(poinOfInterestFromStore);
            }
            _mailService.Send("Point of interest deleted",
                $"Point of interest {poinOfInterestFromStore.Name} with id {poinOfInterestFromStore.Id} was delete.");
            return NoContent();
        }
    }
}