using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHistoryService.DTOs;
using ServiceHistoryService.Models;
using ServiceHistoryService.Repository;
using ServiceHistoryService.Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ServiceHistoryService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ServiceHistoryController : ControllerBase
    {
        private readonly ServiceHistoryServices _service;
        
        
        public ServiceHistoryController(ServiceHistoryServices service)
        {
            _service = service;
        }
        // GET: api/<ServiceHistoryController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceHistory>>> Get()
        {
            var serviceHistories = await _service.GetAllServiceHistories();
            return Ok(serviceHistories);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceHistory>> Get(int id)
        {
            var serviceHistory = await _service.GetServiceHistoryById(id);
            if (serviceHistory == null)
            {
                return NotFound();
            }
            return Ok(serviceHistory);
        }

        // POST api/<ServiceHistoryController>
        /*  [HttpPost]
          public async Task<IActionResult> Post([FromBody] CreateServiceHistoryDTO serviceHistory)
          {
              //if(serviceHistory == null)
              //{
              //    return BadRequest();
              //}
              //var createdServiceHistory = await _service.AddServiceHistory(serviceHistory);

              //if(createdServiceHistory == null)
              //{
              //    return NotFound();
              //}
              //return CreatedAtAction(nameof(Get), new { id = createdServiceHistory.HistoryId }, createdServiceHistory);

              try
              {
                  var createdServiceHistory = await _service.AddServiceHistory(serviceHistory);
                  return Ok(new { Message = "service history process successfully" });
              }
              catch(ArgumentException ex)
              {
                  return BadRequest(ex.Message);
              }
              catch(KeyNotFoundException ex)
              {
                  return NotFound(ex.Message);
              }
              catch (HttpRequestException ex)
              {
                  return StatusCode(StatusCodes.Status502BadGateway, new { Error = "Interservice communication failure.", Details = ex.Message });
              }
          } */

        // POST api/<ServiceHistoryController>
        [HttpPost]
      
        public async Task<IActionResult> Post([FromBody] CreateServiceHistoryDTO serviceHistory)
        {
            try
            {
                // 🚀 1. EXTRACT THE CURRENT TOKEN STRING FROM HTTP HEADERS
                string jwtToken = Request.Headers["Authorization"].ToString();

                // 🚀 2. FORWARD IT DOWN INTO THE SERVICE LAYER
                var createdServiceHistory = await _service.AddServiceHistory(serviceHistory, jwtToken);
                return Ok(new { Message = "service history process successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new { Error = "Interservice communication failure.", Details = ex.Message });
            }
        }

        //// PUT api/<ServiceHistoryController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        // DELETE api/<ServiceHistoryController>/5

        [HttpDelete("{id}")]
     
        public async Task<ActionResult<ServiceHistory>> Delete(int id)
        {

            var deletedServiceHistory = await _service.DeleteHistory(id);
            if (deletedServiceHistory == null)
            {
                return NotFound();
            }
            return Ok(deletedServiceHistory);
        }


        [HttpGet("getcompletedservicetech/{id}")]
        public async Task<ActionResult<ServiceHistory>> Getcompletedservice(string id)
        {
            var serviceHistory = await _service.Getcompleteservice(id);
            if (serviceHistory == null)
            {
                return NotFound();
            }
            return Ok(serviceHistory);
        }
        [HttpGet("getbyvehicleid/{id}")]
        public async Task<ActionResult<ServiceHistory>> Getbyvehicle(string id)
        {
            var serviceHistory = await _service.Getbyvehicle(id);
            if (serviceHistory == null)
            {
                return NotFound();
            }
            return Ok(serviceHistory);
        }



    }
}
