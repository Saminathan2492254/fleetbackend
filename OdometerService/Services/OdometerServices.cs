using OdometerService.DTO;
using OdometerService.Models;
using OdometerService.Repository;

namespace OdometerService.Services
{
    public class OdometerServices
    {
        private readonly OdometerRepository _repository;
        private readonly IHttpClientFactory _httpClient;
        public OdometerServices(OdometerRepository repository,IHttpClientFactory httpClient)
        {
            _repository = repository;
            _httpClient = httpClient;   
        }
            public async Task<IEnumerable<Odometer>> GetAllReadings()
            {
                return await _repository.GetAllReadings();
            }
        /* public async Task<Odometer> AddReadings(OdometerDTO odometer)
         {

         var odometerClient = _httpClient.CreateClient("VehicleService");
         int num=_repository.GetNextServiceStartNumber();
         var odometerEntity = new Odometer()
         {
             ReadingId = $"R{num:D5}",
             RegId = odometer.RegId,
             Current_Kilometer = odometer.Current_Kilometer,
             TimeStamp = DateTime.Now,

         };

         var odoResponse = await odometerClient.PutAsync(
 $"api/Vehicles/update-odometer/{odometerEntity.RegId}?kilometer={odometerEntity.Current_Kilometer}",
 null
);


         return await _repository.AddReadings(odometerEntity);
         }

     */

      
        public async Task<Odometer> AddReadings(OdometerDTO odometer, string jwtToken)
        {
            var odometerClient = _httpClient.CreateClient("VehicleService");
            var scheduleClient = _httpClient.CreateClient("ScheduleService");

            //  Attach the bearer validation header to your vehicle background sync call
            if (!string.IsNullOrEmpty(jwtToken))
            {
                string cleanToken = jwtToken.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();
                var authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cleanToken);

                odometerClient.DefaultRequestHeaders.Authorization = authHeader; //("Authorization", jwtToken);
            }

            int num = _repository.GetNextServiceStartNumber();
            var odometerEntity = new Odometer()
            {
                ReadingId = $"R{num:D5}",
                RegId = odometer.RegId,
                Current_Kilometer = odometer.Current_Kilometer,
                TimeStamp = DateTime.Now,
            };

            // This outbound call will now pass through the security perimeter cleanly ⬇️
            var odoResponse = await odometerClient.PutAsync(
                $"api/Vehicles/update-odometer/{odometerEntity.RegId}?kilometer={odometerEntity.Current_Kilometer}",
                null
            );

            var odoesponse = await scheduleClient.PutAsync(
                $"api/ServiceSchedule/update-odometer/{odometerEntity.RegId}?kilometer={odometerEntity.Current_Kilometer}",
                null
            );



            return await _repository.AddReadings(odometerEntity);
        }
        public async Task<IEnumerable<Odometer>> GetReadingsbyID(string id)
        {
            var readings = await _repository.GetAllReadings();
            return readings;
        }
            
    }
}
