/*using ScheduleService.Clients;
using ScheduleService.DTOs;
using ScheduleService.Models;
using ScheduleService.Repository; // Make sure your folder is named Repository or Repositories

namespace ScheduleService.Services
{
    public class ServiceScheduleService
    {
        private readonly ServiceScheduleRepository _repository;
        private readonly ExternalServiceClient _client;

        public ServiceScheduleService(ServiceScheduleRepository repository, ExternalServiceClient client)
        {
            _repository = repository;
            _client = client;
        }

        // 1. Get All Records (Calls your repository method)
        public async Task<IEnumerable<ServiceSchedule>> GetAllSchedulesAsync()
        {
            // Note: If your repository methods are named GetAllAsync(), change this to _repository.GetAllAsync()
            return await _repository.GetServiceSchedules();
        }

        // 2. Get Single Record by ID
        public async Task<ServiceSchedule?> GetScheduleByIdAsync(string serviceId)
        {
            // Note: If your repository methods are named GetByIdAsync(), change this to _repository.GetByIdAsync(serviceId)
            return await _repository.GetServiceScheduleById(serviceId);
        }

        // 3. Manual Create Schedule Endpoint
        public async Task<bool> CreateScheduleAsync(ServiceSchedule schedule)
        {
            if (await _repository.ExistsAsync(schedule.ServiceId))
            {
                return false;
            }

            // FIXED: If the status is empty, make it default to "Pending"
            if (string.IsNullOrEmpty(schedule.Status))
            {
                schedule.Status = "Pending";
            }

            await _repository.AddAsync(schedule);
            await _repository.SaveAsync();

            return true;
        }

        // 4. Automatic compilation from external microservices
        //public async Task<ServiceSchedule?> TriggerAndGenerateScheduleAsync(string regId, string serviceType, string nameOfService)
        //public async Task<ServiceSchedule?> TriggerAndGenerateScheduleAsync(VehicleDTO veh)
        //{
        //    // Fetch data from external microservices concurrently
        //    //var vehicleTask = _client.GetVehicleDetailsAsync(regId);
        //    List<MasterDTO> masterTask =await _client.GetMasterDescriptionAsync(veh.Type);
        //    var odometerTask = _client.GetOdometerReadAsync(veh.RegId);

        //    //await Task.WhenAll( masterTask, odometerTask);

        //    ////var vehicle = await vehicleTask;
        //    //var master = await masterTask;
        //    //var odometer = await odometerTask;

        //    if (veh == null) return null; // Safety Validation

        //    // Map and generate automatic operational details
        //    //foreach (var task in masterTask) {
        //    var newSchedule = new ServiceSchedule
        //    {
        //        ServiceId = "SRV-" + Guid.NewGuid().ToString()[..8].ToUpper(),
        //        RegId = veh.RegId,
        //        Type = veh.Type,
        //        Model = veh.Model,
        //        //NameOfService = task.nameOfService,
        //        //Description = ?.Description ?? "No description available",
        //        //ScheduleDate = DateTime.UtcNow, // Automated time stamp
        //        //Kilometer = odometer?.CurrentKilometer ?? 0,
        //        Status = "Pending"
        //    };

        //    // FIXED: Changed from _repo to _repository
        //    await _repository.AddAsync(newSchedule);
        //    await _repository.SaveAsync();

        //    return newSchedule;
        //}

        // 5. Fleet Manager interaction workflow mapping
        public async Task<bool> AssignTechnicianAsync(string serviceId, string technicianId)
        {
            // FIXED: Changed from _repo to _repository and aligned with your method name
            var schedule = await _repository.GetServiceScheduleById(serviceId);
            if (schedule == null) return false;

            // Compile the exact payload needed for the Technician service table
            var assignmentPayload = new 
            {
                ServiceId = schedule.ServiceId,
                TechnicianId = technicianId,
                RegId = schedule.RegId,
                NameOfService = schedule.NameOfService,
                Description = schedule.Description,
                ScheduleDate = schedule.ScheduleDate,
                Km = schedule.Kilometer,
                Status = "Assigned",
                Model = schedule.Model
            };

            // Forward to Technician microservice
            var isPosted = await _client.PostScheduleAssignmentAsync(assignmentPayload);

            if (isPosted)
            {
                // Update local status to Assigned
                schedule.Status = "Assigned";
                await _repository.SaveAsync();
                return true;
            }

            return false;
        }

        // 6. Gets available technicians for dropdown mapping selection 
        public async Task<IEnumerable<TechnicianDTO>> GetTechniciansForDropdownAsync()
        {
            return await _client.GetAvailableTechniciansAsync();
        }


        public async Task<ServiceSchedule> UpdateStatus(string ServiceId,string Status)
        {
            var k =await _repository.UpdateStatus(ServiceId,Status);
            return k;

        }
    }
}

*/
using Microsoft.Data.SqlClient;
using ScheduleService.Clients;
using ScheduleService.DTOs;
using ScheduleService.Models;
using ScheduleService.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScheduleService.Services
{
    public class ServiceScheduleService
    {
        private readonly ServiceScheduleRepository _repository;
        private readonly ExternalServiceClient _client;

        public ServiceScheduleService(ServiceScheduleRepository repository, ExternalServiceClient client)
        {
            _repository = repository;
            _client = client;
        }

        public async Task<IEnumerable<ServiceSchedule>> GetAllSchedulesAsync()
        {
            return await _repository.GetServiceSchedules();
        }

        public async Task<ServiceSchedule?> GetScheduleByIdAsync(string serviceId)
        {
            return await _repository.GetServiceScheduleById(serviceId);
        }

        //public async Task<bool> CreateScheduleAsync(ServiceSchedule schedule)
        //{
        //    if (await _repository.ExistsAsync(schedule.ServiceId))
        //    {
        //        return false;
        //    }

        //    if (string.IsNullOrEmpty(schedule.Status))
        //    {
        //        schedule.Status = "Pending";
        //    }

        //    await _repository.AddAsync(schedule);
        //    await _repository.SaveAsync();

        //    return true;
        //}

        public async Task<bool> CreateScheduleAsync(ServiceSchedule schedule)
        {
            try
            {
                // 1. Validate data before hitting the DB
                if (string.IsNullOrWhiteSpace(schedule.RegId)) return false;

                // 2. Call your procedure-backed repository method
                await _repository.AddAsync(schedule);

                return true; // Success
            }
            catch (SqlException sqlEx)
            {
                // Capture specific database errors (e.g., constraint violations, connection loss)
                Console.WriteLine($"---> SQL DATABASE ERROR: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                // Capture unexpected logic errors
                Console.WriteLine($"---> UNEXPECTED SERVICE ERROR: {ex.Message}");
                return false;
            }
        }

        // 🚀 THE FIX: Added jwtToken parameter to handle cascading security authorizations
        /* public async Task<bool> AssignTechnicianAsync(string serviceId, string technicianId, string jwtToken)
         {
             var schedule = await _repository.GetServiceScheduleById(serviceId);
             if (schedule == null) return false;

             var assignmentPayload = new
             {
                 ServiceId = schedule.ServiceId,
                 TechnicianId = technicianId,
                 RegId = schedule.RegId,
                 NameOfService = schedule.NameOfService,
                 Description = schedule.Description,
                 ScheduleDate = schedule.ScheduleDate,
                 Km = schedule.Kilometer,
                 Status = "Assigned",
                 Model = schedule.Model
             };

             // 🚀 THE FIX: Forward the token string down to your Refit/HttpClient implementation
             var isPosted = await _client.PostScheduleAssignmentAsync(assignmentPayload, jwtToken);

             if (isPosted)
             {
                 schedule.Status = "Assigned";
                 await _repository.SaveAsync();
                 return true;
             }

             return false;
         }*/

        // 🚀 THE FIX: Added jwtToken here too, since looking up staff might be restricted
        //public async Task<IEnumerable<TechnicianDTO>> GetTechniciansForDropdownAsync(string jwtToken)
        //{
        //    return await _client.GetAvailableTechniciansAsync(jwtToken);
        //}

        public async Task<ServiceSchedule> UpdateStatus(string ServiceId, string Status)
        {
            var k = await _repository.UpdateStatus(ServiceId, Status);
            return k;
        }

        public async Task<IEnumerable<ServiceSchedule>> GetScheduleByStausAsync(string status)

        {

            return await _repository.GetServiceScheduleBystatus(status);

        }



        public async Task<string> UpdateOdometer(string RegId, int Kilometer)
        {
            var k = await _repository.UpdateOdometer(RegId, Kilometer);
            return "ok";
        }
    }
}