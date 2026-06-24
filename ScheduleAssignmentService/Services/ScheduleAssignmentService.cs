using ScheduleAssignmentService.Models;
using ScheduleAssignmentService.DTO;
using ScheduleAssignmentService.Repository;

namespace ScheduleAssignmentService.Services
{
    public class Schedule_Assignment_Service
    {
        private readonly Schedule_Assignment_Repository _repository;

        public Schedule_Assignment_Service(Schedule_Assignment_Repository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Schedule_Assignment>> GetAllAssignmentsAsync()
        {
            return await _repository.GetAll();
        }

        public async Task<IEnumerable<Schedule_Assignment>> GetAssignmentByIdAsync(string id)
        {
            return await _repository.GetById(id);
        }

        public async Task<Schedule_Assignment> GetAssignmentBySId(string id)
        {
            return await _repository.GetByIdA(id);
        }

        /*public async Task<Schedule_Assignment> CreateAssignmentAsync(CreateAssignmentDTO request)
        {
            // Business Rule Validation can go here
            if (string.IsNullOrEmpty(request.ServiceId) || string.IsNullOrEmpty(request.TechnicianId))
            {
                throw new ArgumentException("Valid Service ID and Technician ID must be provided.");
            }

            return await _repository.CreateTask(request);
        }*/
        public async Task<Schedule_Assignment> CreateAssignmentAsync(CreateAssignmentDTO request, string jwtToken)
        {
            // Pass the token along to the repo layer
            return await _repository.CreateTask(request, jwtToken);
        }

        //public async Task<Schedule_Assignment> UpdateAssignmentAsync(Schedule_Assignment scheduleAssignment)
        //{
        //    return await _repository.Update(scheduleAssignment);
        //}

        //public async Task<bool> DeleteAssignmentAsync(string id)
        //{
        //    return await _repository.Delete(id);
        //}

        //public async Task<string> CompleteAssignmentServiceAsync(string id)
        //{
        //    return await _repository.CompleteService(id);
        //}

        public async Task<Schedule_Assignment> UpdateStatus(string ServiceId, string Status)
        {
            var k = await _repository.UpdateStatus(ServiceId, Status);
            return k;

        }
    }
}