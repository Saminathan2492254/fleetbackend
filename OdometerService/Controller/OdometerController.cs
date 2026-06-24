using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OdometerService.DTO;
using OdometerService.Models;
using OdometerService.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OdometerService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OdometerController : ControllerBase
    {
        private readonly OdometerServices _Service;
        private readonly HttpClient _httpClient;
        public OdometerController(OdometerServices service,HttpClient httpClient)
        {
            _Service = service;
            _httpClient = httpClient;
        }

        // GET: api/<OdometerController>
        [HttpGet]
        public async Task<ActionResult<Odometer>> GetAllReadings()
        {
            var odometerreading = await _Service.GetAllReadings();
            return Ok(odometerreading);
           
        }

        // GET api/<OdometerController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Odometer>> GetReadingsById(string id)
        {
            var odometerReading = await _Service.GetReadingsbyID(id);
            if (odometerReading == null) {
                return NotFound("reading id not exists");


            }
            return Ok(odometerReading);
        }

        // POST api/<OdometerController>
        [HttpPost]
        public async Task<ActionResult<Odometer>> Post([FromBody] OdometerDTO value)
        {

            string jwtToken = string.Empty;


            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
       
                jwtToken = authHeader.ToString();
            }
            else
            {
                
                return Unauthorized(new { message = "Authorization header is missing from the request context." });
            }

            var odometer = await _Service.AddReadings(value,jwtToken);
            

            return Ok(odometer);
        }

        //// PUT api/<OdometerController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<OdometerController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}


           }
}
