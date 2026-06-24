using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScheduleService.DTOs; 
using ScheduleService.Models;
using ScheduleService.Services;
 
namespace ScheduleService.Controllers
{
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class ServiceScheduleController : ControllerBase
    {
        private readonly ServiceScheduleService _scheduleService;

        public ServiceScheduleController(ServiceScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }


        [HttpPost("insert")]
      
        public async Task<IActionResult> InsertSchedule([FromBody] ScheduleServiceDTO income)
        {
            if(income == null)
            {
                return BadRequest();
            }

            var n = new ServiceSchedule
            {
                ServiceId = "SRV-" + Guid.NewGuid().ToString()[..8].ToUpper(), // ✅ Fixes DB crash
                RegId = income.RegId,
                Type = income.Type,
                Model = income.Model,
                NameOfService = income.NameOfService,
                Description = income.Description,
                LastServiceDate = income.LastServiceDate,
                ScheduleDate = income.ScheduleDate,
                Kilometer = income.Kilometer,
                Status = income.Status

            };
            bool t = await _scheduleService.CreateScheduleAsync(n);

            if (t)
            {
                // Return 200 OK or 201 Created back to VehicleService
                return Ok(new { Message = "Schedule generated successfully inside Service C." });
            }

            return StatusCode(500, "Failed to write schedule record to the database.");

        }

        // GET: api/ServiceSchedule
        [HttpGet]
       
        public async Task<ActionResult<IEnumerable<ServiceSchedule>>> GetSchedules()
        {
            var schedules = await _scheduleService.GetAllSchedulesAsync();
            return Ok(schedules);
        }

        // GET: api/ServiceSchedule/{ServiceId}
        [HttpGet("{ServiceId}")]
      
        public async Task<ActionResult<ServiceSchedule>> GetSchedule(string ServiceId)
        {
            var schedule = await _scheduleService.GetScheduleByIdAsync(ServiceId);

            if (schedule == null)
            {
                return NotFound(new { message = $"Schedule with ID '{ServiceId}' not found." });
            }

            return Ok(schedule);
        }


        [HttpGet("getstatus/{status}")]

        public async Task<ActionResult<ServiceSchedule>> GetStatus(string status)

        {

            var schedule = await _scheduleService.GetScheduleByStausAsync(status);

            if (schedule == null)

            {

                return NotFound(new { message = $"Schedule with ID '{status}' not found." });

            }


            return Ok(schedule);



        }

        // POST: api/ServiceSchedule
        //[HttpPost]
        //public async Task<ActionResult<ServiceSchedule>> PostSchedule(ServiceSchedule schedule)
        //{
        //    if (schedule == null)
        //    {
        //        return BadRequest();
        //    }

        //    var createdSchedule = await _scheduleService.CreateScheduleAsync(schedule);

        //    if (createdSchedule == null)
        //    {
        //        return Conflict(new { message = $"A schedule with ID '{schedule.ServiceId}' already exists." });
        //    }

        //    // FIXED: Key changed from 'id' to 'ServiceId' to match the GetSchedule parameter
        //    return CreatedAtAction(nameof(GetSchedule), new { ServiceId = createdSchedule.ServiceId }, createdSchedule);
        //}

        // ==========================================
        // NEW ENDPOINTS TO SUPPORT INTER-SERVICE FLOWS
        // ==========================================

        // POST: api/ServiceSchedule/trigger
        // Automatically fetches from Vehicle, Master, and Odometer services
        //[HttpPost("trigger")]
        //public async Task<ActionResult<ServiceSchedule>> TriggerSchedule([FromQuery] string regId, [FromQuery] string type, [FromQuery] string serviceName)
        //{
        //    var schedule = await _scheduleService.TriggerAndGenerateScheduleAsync(regId, type, serviceName);
        //    if (schedule == null)
        //    {
        //        return BadRequest("Unable to generate schedule. Please check external microservice dependencies.");
        //    }
        //    return Ok(schedule);
        //}

        // GET: api/ServiceSchedule/technicians
        //// Populates the fleet manager's assignment modal with available staff
        //[HttpGet("technicians")]
        //[Authorize(Roles = "FleetManager")]
        //public async Task<ActionResult<IEnumerable<TechnicianDTO>>> GetAvailableTechnicians()
        //{
        //    string token = Request.Headers["Authorization"].ToString();
        //    var technicians = await _scheduleService.GetTechniciansForDropdownAsync();
        //    return Ok(technicians);
        //}

        // POST: api/ServiceSchedule/assign
        // Submits the finalized work details straight to ScheduleAssignmentService
        //[HttpPost("assign")]
        //[Authorize(Roles = "FleetManager")]
        //public async Task<IActionResult> AssignTechnician([FromBody] AssignmentRequest request)
        //{
        //    string token = Request.Headers["Authorization"].ToString();
        //    var success = await _scheduleService.AssignTechnicianAsync(request.ServiceId, request.TechnicianId);
        //    if (!success)
        //    {
        //        return BadRequest("Assignment failed. Verify connection to Technician service or check ServiceId.");
        //    }
        //    return Ok(new { message = "Work successfully assigned to technician." });
        //}


        [HttpPut("update-status/{ServiceId}/{Status}")]


        public async Task<IActionResult> UpdateStatus([FromRoute] string ServiceId, [FromRoute] string Status)
        {
            try
            {
                var statusupdate = await _scheduleService.UpdateStatus(ServiceId, Status);
                return Ok(new { Message = "Status updated successfully", Data = statusupdate });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error {ex.Message}");
            }
        }


        [HttpPut("update-status/{ServiceId}")]

        public async Task<IActionResult> UpdateStatus(string ServiceId)
        {
            try
            {
                string Status = "In-Progress";
                var statusupdate = await _scheduleService.UpdateStatus(ServiceId, Status);
                return Ok(new { Message = "Status updated successfully", Data = statusupdate });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error {ex.Message}");
            }
        }


        [HttpPut("update-stat/{ServiceId}")]

        public async Task<IActionResult> UpdateStat(string ServiceId)
        {
            try
            {
                string Status = "Completed";
                var statusupdate = await _scheduleService.UpdateStatus(ServiceId, Status);
                return Ok(new { Message = "Status updated successfully", Data = statusupdate });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error {ex.Message}");
            }
        }


        
        [HttpPut("update-odometer/{RegId}")]
        public async Task<IActionResult> UpdateOdometer(string RegId, [FromQuery] int Kilometer)
        {
            try
            {


                var exists = await _scheduleService.UpdateOdometer(RegId, Kilometer);
                return Ok(new { Message = "update successfully", Data = exists });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}