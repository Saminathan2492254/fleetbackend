using ServiceHistoryService.DTOs;
using ServiceHistoryService.Models;
using ServiceHistoryService.Repository;
using System.Net.NetworkInformation;

namespace ServiceHistoryService.Service
{
    public class ServiceHistoryServices
    {
        private readonly ServiceHistoryRepository _repository;
        private readonly IHttpClientFactory _httpClientFactory;
        public ServiceHistoryServices(ServiceHistoryRepository repository,IHttpClientFactory httpClientFactory)
        {
            _repository = repository;
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IEnumerable<ServiceHistory>> GetAllServiceHistories()
        {
            return await _repository.GetAllServiceHistories();
        }
        /*public async Task<ServiceHistory> AddServiceHistory(CreateServiceHistoryDTO serviceHistory)
        {
            var scheduleassign = _httpClientFactory.CreateClient("ServiceAssignmentService");
            var servsch = _httpClientFactory.CreateClient("ServiceSchedule");

            var scheduleassignRes = await scheduleassign.GetAsync($"api/ScheduleAssignment/{serviceHistory.ServiceId}");
            var servicechedule = await servsch.GetAsync($"api/ServiceSchedule/{serviceHistory.ServiceId}");
            if (!scheduleassignRes.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Failed to fetch schedule assignment. Status :{ scheduleassignRes}");
            }





            var scheduleassignData = await scheduleassignRes.Content.ReadFromJsonAsync<ServiceHisDTO>();




            int num=_repository.GetNextServiceStartNumber();
            var serviceHistoryE = new ServiceHistory
            {
                HistoryId = $"H{num:D5}",
                RegId = scheduleassignData.RegId,
                TechnicianId = scheduleassignData.TechnicianId,
                ServiceId = scheduleassignData.ServiceId,
                ServiceType = serviceHistory.ServiceType,
                TotalLabourCost = serviceHistory.TotalLabourCost,
                TotalPartsCost = serviceHistory.TotalPartsCost,
                TotalCost = serviceHistory.TotalLabourCost + serviceHistory.TotalPartsCost,
                CompletedDate = DateTime.UtcNow
            };



            var response = await scheduleassign.PutAsync(
  $"api/ScheduleAssignment/upd-status/{serviceHistory.ServiceId}?status=Completed",
  null // No request body needed since we pass data via URL route and query string
);


            var respons = await servsch.PutAsync(
    $"api/ServiceSchedule/update-status/{serviceHistory.ServiceId}?status=Completed",
    null // No request body needed since we pass data via URL route and query string
);
            return await _repository.AddServiceHistory(serviceHistoryE);
        } */

        // 🚀 THE FIX: Added string jwtToken to the method signature
        public async Task<ServiceHistory> AddServiceHistory(CreateServiceHistoryDTO serviceHistory, string jwtToken)
        {
            var scheduleassign = _httpClientFactory.CreateClient("ServiceAssignmentService");
            var servsch = _httpClientFactory.CreateClient("ServiceSchedule");

            // 🚀 THE FIX: Explicitly append the bearer token to your outbound background calls
            if (!string.IsNullOrEmpty(jwtToken))
            {
                scheduleassign.DefaultRequestHeaders.Add("Authorization", jwtToken);
                servsch.DefaultRequestHeaders.Add("Authorization", jwtToken);
            }

            var scheduleassignRes = await scheduleassign.GetAsync($"api/ScheduleAssignment/s/{serviceHistory.ServiceId}");
            var servicechedule = await servsch.GetAsync($"api/ServiceSchedule/{serviceHistory.ServiceId}");

            if (!scheduleassignRes.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Failed to fetch schedule assignment. Status: {scheduleassignRes.StatusCode}");
            }

            var scheduleassignData = await scheduleassignRes.Content.ReadFromJsonAsync<ServiceHisDTO>();

            int num = _repository.GetNextServiceStartNumber();
            var serviceHistoryE = new ServiceHistory
            {
                HistoryId = $"H{num:D5}",
                RegId = scheduleassignData.RegId,
                TechnicianId = scheduleassignData.TechnicianId,
                ServiceId = scheduleassignData.ServiceId,
                ServiceType = serviceHistory.ServiceType,
                TotalLabourCost = serviceHistory.TotalLabourCost,
                TotalPartsCost = serviceHistory.TotalPartsCost,
                TotalCost = serviceHistory.TotalLabourCost + serviceHistory.TotalPartsCost,
                CompletedDate = DateTime.UtcNow
            };

            // Requests will successfully run now using the bearer context attached above ⬆️
            var response = await scheduleassign.PutAsync(
                $"api/ScheduleAssignment/upd-stat/{serviceHistory.ServiceId}?status=Completed",
                null
            );

            var respons = await servsch.PutAsync(
                $"api/ServiceSchedule/update-stat/{serviceHistory.ServiceId}?status=Completed",
                null
            );

            return await _repository.AddServiceHistory(serviceHistoryE);
        }

        public async Task<ServiceHistory> GetServiceHistoryById(int id)
        {
            return await _repository.GetServiceHistoryById(id);
        }
        public async Task<ServiceHistory> DeleteHistory(int id) 
        {
            return await _repository.DeleteHistory(id);
         }

        public async Task<IEnumerable<ServiceHistory>> Getcompleteservice(string id)
        {
            return await _repository.Getcompleteservice(id);
        }
        public async Task<IEnumerable<ServiceHistory>> Getbyvehicle(string id)
        {
            return await _repository.Getbyvehicle(id);
        }

    }
}
