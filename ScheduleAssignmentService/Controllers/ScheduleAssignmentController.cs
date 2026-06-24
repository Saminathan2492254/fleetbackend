using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScheduleAssignmentService.DTO;
using ScheduleAssignmentService.Models;
using ScheduleAssignmentService.Services;

namespace ScheduleAssignmentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ScheduleAssignmentController : ControllerBase
    {
        private readonly Schedule_Assignment_Service _service;
        private readonly Schedule_Assignment_Context _context;

        public ScheduleAssignmentController(Schedule_Assignment_Service service,Schedule_Assignment_Context context)
        {
            _service = service;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _service.GetAllAssignmentsAsync();
            return Ok(assignments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var assignment = await _service.GetAssignmentByIdAsync(id);
            if (assignment == null) return NotFound($"Assignment with ID {id} not found.");
            return Ok(assignment);
        }

        [HttpGet("s/{id}")]
        public async Task<IActionResult> GetByIds(string id)
        {
            var assignment = await _service.GetAssignmentBySId(id);
            if (assignment == null) return NotFound($"Assignment with ID {id} not found.");
            return Ok(assignment);
        }

        /* [HttpPost("create")]
         public async Task<IActionResult> Create([FromBody] CreateAssignmentDTO request)
         {
             try
             {
                 var createdAssignment = await _service.CreateAssignmentAsync(request);
                 return Ok(new { Message = "Technician assignment processed successfully", Assignment = createdAssignment });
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
         }  */

        [HttpPost("create")]
     
        public async Task<IActionResult> Create([FromBody] CreateAssignmentDTO request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ServiceId)) return BadRequest("ServiceId is missing!");
                if (string.IsNullOrEmpty(request.TechnicianId)) return BadRequest("TechnicianId is missing!");
               
                string jwtToken = Request.Headers["Authorization"].ToString();
                Console.WriteLine($"---> DEBUG: RECEIVED AUTH HEADER: {jwtToken}");

                //  PASS THE TOKEN INTO YOUR SERVICE PIPELINE
                var createdAssignment = await _service.CreateAssignmentAsync(request, jwtToken);
                return Ok(new { Message = "Technician assignment processed successfully", Assignment = createdAssignment });
            }
            catch (ArgumentException ex)
            {
                //return BadRequest(ex.Message);
                return BadRequest(new { Message = ex.Message, Inner = ex.InnerException?.Message });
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

        //[HttpPut]
        //public async Task<IActionResult> Update([FromBody] Schedule_Assignment scheduleAssignment)
        //{
        //    var updated = await _service.UpdateAssignmentAsync(scheduleAssignment);
        //    if (updated == null) return NotFound($"Assignment with ID {scheduleAssignment.AssignmentId} not found.");
        //    return Ok(updated);
        //}

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(string id)
        //{
        //    var success = await _service.DeleteAssignmentAsync(id);
        //    if (!success) return NotFound($"Assignment with ID {id} not found.");
        //    return Ok(new { Message = "Assignment deleted successfully." });
        //}

        //[HttpPost("complete/{id}")]
        //public async Task<IActionResult> CompleteService(string id)
        //{
        //    var result = await _service.CompleteAssignmentServiceAsync(id);
        //    if (result.Contains("not found")) return NotFound(result);
        //    return Ok(new { Message = result });
        //}

        //[HttpPut("upd-status/{ServiceId}")]

        //public async Task<IActionResult> UpdateStatus(string ServiceId, [FromQuery] string Status)
        //{
        //    try
        //    {
        //        var statusupdate = await _service.UpdateStatus(ServiceId, Status);
        //        return Ok(new { Message = "Status updated successfully", Data = statusupdate });
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new { Error = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal Server Error {ex.Message}");
        //    }
        //}

        [HttpPut("upd-status/{ServiceId}")]

        public async Task<IActionResult> UpdateStatus(string ServiceId)
        {
            try
            {
                string Status = "In-Progress";
                var statusupdate = await _service.UpdateStatus(ServiceId, Status);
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

        [HttpPut("upd-stat/{ServiceId}")]

        public async Task<IActionResult> UpdateStat(string ServiceId)
        {
            try
            {
                string Status = "Completed";
                var statusupdate = await _service.UpdateStatus(ServiceId, Status);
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


        //Technician frontend methods//

        //To get last three urgent services
        [HttpGet("urgent-tasks/{technicianId}")]
        public async Task<IActionResult> GetUrgentTasks(string technicianId)
        {
            // Fetch the 3 most recently inserted rows for the technician
            var urgentTasks = await _context.Schedule_Assignments
                .Where(s => s.TechnicianId == technicianId && s.Status == "Assigned")
                .ToListAsync();
            var ut =urgentTasks.Take(3).ToList();

            return Ok(ut);
        }

        //Count In-Progress

        [HttpGet("countip/{technicianId}")]
        public async Task<IActionResult> GetInProgressCount(string technicianId)
        {
            // Filter by both TechnicianId and Status
            int count = await _context.Schedule_Assignments
                .Where(s => s.TechnicianId == technicianId && s.Status == "In-Progress")
                .CountAsync();

            return Ok(count);
        }

        

        //Pending Completed
        [HttpGet("countpend/{technicianId}")]
        public async Task<IActionResult> GetPendingCount(string technicianId)
        {
            // Filter by both TechnicianId and Status
            int count = await _context.Schedule_Assignments
                .Where(s => s.TechnicianId == technicianId && s.Status == "Assigned")
                .CountAsync();

            return Ok(count);
        }

        //Count Completed
        [HttpGet("countc/{technicianId}")]
        public async Task<IActionResult> GetCompletedCount(string technicianId)
        {
            // Filter by both TechnicianId and Status
            int count = await _context.Schedule_Assignments
                .Where(s => s.TechnicianId == technicianId && s.Status == "Completed")
                .CountAsync();

            return Ok(count);
        }






    }
}