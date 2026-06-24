using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ScheduleAssignmentService.Models;
using ScheduleAssignmentService.DTO;

namespace ScheduleAssignmentService.Repository
{
    public class Schedule_Assignment_Repository
    {
        private readonly Schedule_Assignment_Context _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public Schedule_Assignment_Repository(Schedule_Assignment_Context context,IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }


        public async Task<IEnumerable<Schedule_Assignment>> GetAll()
        {
            return await Task.FromResult(_context.Schedule_Assignments.ToList());
        }



        /*public async Task<Schedule_Assignment> CreateTask([FromBody] CreateAssignmentDTO request)
        {
            var scheduleClient = _httpClientFactory.CreateClient("ScheduleService");
            var techClient = _httpClientFactory.CreateClient("TechnicianService");

            var scheduleRes = await scheduleClient.GetAsync($"api/ServiceSchedule/{request.ServiceId}");
            if (!scheduleRes.IsSuccessStatusCode)
            {
                // return BadRequest("Failed to fetch the request");
                throw new HttpRequestException($"Failed to fetch schedule order. Status: {scheduleRes.StatusCode}");

            }

            var scheduleData = await scheduleRes.Content.ReadFromJsonAsync<ScheduleDetailsDTO>();

            var TechnicianRes = await techClient.GetAsync($"api/Technicians/{request.TechnicianId}");
            if(!TechnicianRes.IsSuccessStatusCode)
            {
                //return BadRequest("Failed to verify technician profile");
                throw new KeyNotFoundException($"Failed to verify technician profile. Status: {TechnicianRes.StatusCode}");
            }

            var TechnicianData = await TechnicianRes.Content.ReadFromJsonAsync<TechnicianDetailsDTO>();

            var newassign = new Schedule_Assignment
            {
                AssignmentId = $"ASGN-{Guid.NewGuid().ToString().Substring(0, 5).ToUpper()}",
                ServiceId = request.ServiceId,
                TechnicianId = TechnicianData.TechnicianId.ToString(),
                RegId = scheduleData.RegId,
                NameOfService = scheduleData.NameOfService,
                Description = scheduleData.Description,
                ScheduleDate = scheduleData.ScheduledDate,
                Kilometer = scheduleData.Kilometer,
                Status = "Inprogress",




            };

            _context.Schedule_Assignments.Add(newassign);
            await _context.SaveChangesAsync();
            return newassign;
            //return Ok(new { Message = "Technician assigned processed succesfully" });
        }*/

        // 🚀 THE FIX: Added string jwtToken parameter to handle security verification
        public async Task<Schedule_Assignment> CreateTask([FromBody] CreateAssignmentDTO request, string jwtToken)
        {
            var scheduleClient = _httpClientFactory.CreateClient("ScheduleService");
            var techClient = _httpClientFactory.CreateClient("TechnicianService");

            // 🚀 THE FIX: Attach the forwarded token to both outbound clients
            if (!string.IsNullOrEmpty(jwtToken))
            {
                scheduleClient.DefaultRequestHeaders.Add("Authorization", jwtToken);
                techClient.DefaultRequestHeaders.Add("Authorization", jwtToken);
            }

            var scheduleRes = await scheduleClient.GetAsync($"api/ServiceSchedule/{request.ServiceId}");
            
            string errorContent = string.Empty;
            if (!scheduleRes.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Failed to fetch schedule order. Status: {scheduleRes.StatusCode}. Details :{errorContent}");
            }

            var scheduleData = await scheduleRes.Content.ReadFromJsonAsync<ScheduleDetailsDTO>();

            var TechnicianRes = await techClient.GetAsync($"api/Technicians/{request.TechnicianId}");
            if (!TechnicianRes.IsSuccessStatusCode)
            {
                throw new KeyNotFoundException($"Failed to verify technician profile. Status: {TechnicianRes.StatusCode}");
            }

            var TechnicianData = await TechnicianRes.Content.ReadFromJsonAsync<TechnicianDetailsDTO>();

            var newassign = new Schedule_Assignment
            {
                AssignmentId = $"ASGN-{Guid.NewGuid().ToString().Substring(0, 5).ToUpper()}",
                ServiceId = request.ServiceId,
                TechnicianId = TechnicianData.TechnicianId.ToString(),
                RegId = scheduleData.RegId,
                NameOfService = scheduleData.NameOfService,
                Description = scheduleData.Description,
                ScheduleDate = scheduleData.ScheduleDate,
                Kilometer = scheduleData.Kilometer,
                Status = "Assigned"
            };

            _context.Schedule_Assignments.Add(newassign);
            await _context.SaveChangesAsync();
            //var status = await scheduleClient.PutAsJsonAsync($"api/ServiceSchedule/update-status/{request.ServiceId}","In-progress");
            // Update your client call to include the status:
            var status = await scheduleClient.PutAsync($"api/ServiceSchedule/update-status/{request.ServiceId}/Assigned", null);
            return newassign;
        }
        public async Task<IEnumerable<Schedule_Assignment>> GetById(string id)
        {

            //return await _context.Schedule_Assignments.Where(p => id == p.TechnicianId.ToString() && (p.Status !='Completed' ).ToListAsync();
            return await _context.Schedule_Assignments
    .Where(p => id == p.TechnicianId.ToString() && p.Status != "Completed")
    .ToListAsync();
        }

        public async Task<Schedule_Assignment?> GetByIdA(string id)
        {
            return await _context.Schedule_Assignments.FirstOrDefaultAsync(v => id == v.ServiceId);
        }
        //public async Task<Schedule_Assignment> Update(Schedule_Assignment scheduleAssignment)
        //{
        //    var existingAssignment = await _context.Schedule_Assignments.FindAsync(scheduleAssignment.AssignmentId);
        //    if (existingAssignment != null)
        //    {
        //        _context.Entry(existingAssignment).CurrentValues.SetValues(scheduleAssignment);
        //        await _context.SaveChangesAsync(); return scheduleAssignment;
        //    }
        //    return existingAssignment;
        //}
        //public async Task<bool> Delete(string id)
        //{
        //    var assignment = await _context.Schedule_Assignments.FindAsync(id);
        //    if (assignment != null)
        //    {
        //        _context.Schedule_Assignments.Remove(assignment);
        //        await _context.SaveChangesAsync();
        //        return true;
        //    }
        //    return false;
        //}
        //public async Task<string> CompleteService(string id)
        //{
        //    var assignment = await _context.Schedule_Assignments.FindAsync(id);
        //    if (assignment == null)
        //    {
        //        return "service is not found";
        //    }
        //    assignment.Status = "Completed";
        //    await _context.SaveChangesAsync();
        //    return "service is completed";
        //}
        //public int GetNextServiceStartNumber()
        //{
        //    var lastServiceId = _context.Schedule_Assignments
        //        .OrderByDescending(s => s.AssignmentId)
        //        .Select(s => s.AssignmentId)
        //        .FirstOrDefault();

        //    int startNumber = 1;

        //    if (!string.IsNullOrEmpty(lastServiceId))
        //    {
        //        if (int.TryParse(lastServiceId.Substring(1), out int lastNumber))
        //        {
        //            startNumber = lastNumber + 1;
        //        }
        //    }

        //    return startNumber;
        //}


        public async Task<Schedule_Assignment> UpdateStatus(string ServiceId, string Status)
        {
            var g = await _context.Schedule_Assignments.FirstOrDefaultAsync(s => s.ServiceId == ServiceId);
            if (g == null)
            {
                throw new KeyNotFoundException($"Service with the service id {ServiceId} is not found");
            }

            g.Status = Status;

            await _context.SaveChangesAsync();
            return g;

        }


    }
}
       

