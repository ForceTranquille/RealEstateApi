using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateApi.Data;
using RealEstateApi.Models;
using System.Security.Claims;

namespace RealEstateApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertiesController : ControllerBase
    {
        ApiDbContext _dbContext = new ApiDbContext();

        [HttpGet("PropertyList")]
        [Authorize]
        public IActionResult GetProperties(int categoryId)
        {
            var propertiesResult = _dbContext.Properties.Where(c => c.CategoryId == categoryId);
            if (propertiesResult == null) { return NotFound(); }
            return Ok(propertiesResult);
        }
        [HttpGet("PropertyDetail")]
        [Authorize]
        public IActionResult GetPropertyDetail(int id)
        {
            var propertiesResult = _dbContext.Properties.FirstOrDefault(p => p.Id == id);
            if (propertiesResult == null) { return NotFound(); }
            return Ok(propertiesResult);
        }
        [HttpGet("TrendingProperties")]
        [Authorize]
        public IActionResult GetTrendingProperties()
        {
            var propertiesResult = _dbContext.Properties.Where(c => c.IsTrending == true);
            if (propertiesResult == null) { return NotFound(); }
            return Ok(propertiesResult);
        }
        [HttpGet("SearchProperties")]
        [Authorize]
        public IActionResult GetSearchProperties(string address)
        {
            var propertiesResult = _dbContext.Properties.Where(p => p.Address.Contains(address));
            if (propertiesResult == null) { return NotFound(); }
            return Ok(propertiesResult);
        }
        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody] Property property)
        {
            if (property == null)
            {
                return NoContent();
            }
            else
            {
               var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
               var user = _dbContext.Users.FirstOrDefault(u => u.Email == userEmail);
               if (user == null) return NotFound();
               property.IsTrending = false;
               property.UserId = user.Id;
               _dbContext.Properties.Add(property);
               _dbContext.SaveChanges();
               return StatusCode(StatusCodes.Status201Created);

            }

        }
        [HttpPut("{id}")]
        [Authorize]
        public IActionResult Put(int id, [FromBody] Property property)
        {
            var propretyResult = _dbContext.Properties.FirstOrDefault(p => p.Id == id);
            if (propretyResult == null)
            {
                return NotFound();
            }
            else
            {
                var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                var user = _dbContext.Users.FirstOrDefault(u => u.Email == userEmail);
                if (user == null) return NotFound();
                if (propretyResult.UserId == user.Id)
                {
                    propretyResult.Name = property.Name;
                    propretyResult.Detail = property.Detail;
                    propretyResult.Price = property.Price;
                    propretyResult.Address = property.Address;
                    property.IsTrending = false;
                    property.UserId = user.Id;

                    _dbContext.SaveChanges();
                    return Ok("Record updated successfully");
                }
                return BadRequest();
            }

        }
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            var propretyResult = _dbContext.Properties.FirstOrDefault(p => p.Id == id);
            if (propretyResult == null)
            {
                return NotFound();
            }
            else
            {
                var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                var user = _dbContext.Users.FirstOrDefault(u => u.Email == userEmail);
                if (user == null) return NotFound();
                if (propretyResult.UserId == user.Id)
                {

                    _dbContext.Properties.Remove(propretyResult);

                    _dbContext.SaveChanges();
                    return Ok("Record deleted successfully");
                }
                return BadRequest();
            }

        }
    }

}
