using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ScheduleService.Models;
using ScheduleService.DTOs;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace ScheduleService.BackgroundService
{
    public class ScheduleMonitoringWorker : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _clientFactory;

        // 🚀 FIX: Inject IServiceScopeFactory instead of ScheduleContext
        public ScheduleMonitoringWorker(IServiceScopeFactory scopeFactory, IHttpClientFactory clientFactory)
        {
            _scopeFactory = scopeFactory;
            _clientFactory = clientFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("--=--> Daily Schedule Monitoring Worker Active.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndUpdateSchedulesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"---> [Worker Error]: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }

        private async Task CheckAndUpdateSchedulesAsync()
        {
            // 🚀 FIX: Create a new scope for every iteration
            using (var scope = _scopeFactory.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ScheduleContext>();
                var clientB = _clientFactory.CreateClient("ServiceB");

                // Fetch only schedules that are "Upcoming"
                var activeSchedules = await dbContext.ServiceSchedules
                    .Where(s => s.Status == "Upcoming")
                    .ToListAsync();




                bool hasChanges = false;

                foreach (var schedule in activeSchedules)
                {
                    string encodedType = Uri.EscapeDataString(schedule.Type);
                    string encodedName = Uri.EscapeDataString(schedule.NameOfService);

                    var res = await clientB.GetAsync($"api/Master/b/{encodedType}/{encodedName}");
                    //var res = await clientB.GetAsync($"api/Master/b/{schedule.Type}/{schedule.NameOfService}");
                    if (!res.IsSuccessStatusCode) continue;

                    var rawJson = await res.Content.ReadAsStringAsync();

                    var response = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<MasterDataResponse>>(rawJson, new System.Text.Json.JsonSerializerOptions {
                        PropertyNameCaseInsensitive = true

                    });

                    //var d = new { Value = new MasterDataResponse() };
                    //var r = System.Text.Json.JsonSerializer.DeserializeAnonymousType(rawJson, d, new System.Text.Json.JsonSerializerOptions {
                    //});

                    Console.WriteLine(rawJson);
                    var masterRule = response?.Value;
                    Console.WriteLine(masterRule);

                    //var masterRule = await res.Content.ReadFromJsonAsync<MasterDataResponse>();
                    if (masterRule == null) continue;

                    double elapsedDays = (DateTime.UtcNow - schedule.LastServiceDate).TotalDays;

                    Console.WriteLine(masterRule.NameOfService);
                    Console.WriteLine(elapsedDays);
                    Console.WriteLine(masterRule.FreqKm);
                    Console.WriteLine(schedule.Kilometer);
                    //Console.WriteLine(mas);

                    Console.WriteLine();

                    // Update logic
                    if (schedule.Kilometer >= masterRule.FreqKm)
                    {
                        schedule.Status = "Due";
                        hasChanges = true;
                        Console.WriteLine($"---> [ALERT AUTORUN] Schedule {schedule.ServiceId} for Vehicle {schedule.RegId} changed to DUE!");
                    }
                }

                // 🚀 FIX: Only save if we actually modified records
                if (hasChanges)
                {
                    await dbContext.SaveChangesAsync();
                    Console.WriteLine("---> [WORKER] Database successfully updated.");
                }
            }
        }
    }

   
}






//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.DependencyInjection;
//using System.Net.Http.Json;
//using Microsoft.EntityFrameworkCore;
////using ScheduleService.Data; // 🚀 Use your actual Schedule DbContext namespace
//using ScheduleService.Models;
//using Microsoft.Identity.Client; // 🚀 Use your actual Schedule Model namespace

//namespace ScheduleService.BackgroundService
//{
//    public class ScheduleMonitoringWorker : Microsoft.Extensions.Hosting.BackgroundService
//    {
//        private readonly IServiceProvider _serviceProvider;
//        private readonly IHttpClientFactory _clientFactory;
//        private readonly ScheduleContext _context;

//        public ScheduleMonitoringWorker(IServiceProvider serviceProvider, IHttpClientFactory clientFactory, ScheduleContext context)
//        {
//            _serviceProvider = serviceProvider;
//            _clientFactory = clientFactory;
//          //  _context = context;
//            _context = context ?? throw new ArgumentNullException(nameof(context));
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            Console.WriteLine("--=--> Daily Schedule Monitoring Worker Active.");

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    await CheckAndUpdateSchedulesAsync();
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"---> [Worker Error]: {ex.Message}");
//                }

//                // 🚀 TESTING TIME: Wakes up every 15 seconds so you don't have to wait a day!
//                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
//            }
//        }

//        private async Task CheckAndUpdateSchedulesAsync()
//        {
//            using (var scope = _serviceProvider.CreateScope())
//            {
//                // Pull context dependencies natively 
//                var dbContext = scope.ServiceProvider.GetRequiredService<ScheduleContext>(); // Replace with your Context name







//                var clientB = _clientFactory.CreateClient("ServiceB"); // Ensure HttpClient "ServiceB" is configured in Program.cs

//                // Fetch only schedules that aren't already overdue
//                var activeSchedules = await _context.ServiceSchedules.Where(s => s.Status == "Upcoming").ToListAsync();
//                bool c = false;

//                foreach (var schedule in activeSchedules)
//                {
//                    // Call MasterService to find out how many days this vehicle type allows
//                    var res = await clientB.GetAsync($"api/Master/b/{schedule.Type}");
//                    if (!res.IsSuccessStatusCode) continue;

//                    var masterRule = await res.Content.ReadFromJsonAsync<MasterDataResponse>(); // Create a simple local matching class or matching structure
//                    if (masterRule == null) continue;

//                    // Calculate days passed since its last real-world physical service checkup
//                    double elapsedDays = (DateTime.UtcNow - schedule.LastServiceDate).TotalDays;

//                    if (elapsedDays >= masterRule.FreqDays)
//                    {
//                        schedule.Status = "Due";
//                        c = true;
//                        Console.WriteLine($"---> [ALERT AUTORUN] Schedule {schedule.ServiceId} for Vehicle {schedule.RegId} changed to DUE! ({Math.Round(elapsedDays)} days elapsed)");
//                    }

//                    else if(schedule.Kilometer >= masterRule.FreqKm)
//                    {
//                        schedule.Status = "Due";
//                        c = true;
//                        Console.WriteLine($"--->  [Alert AutoRun] Schedule {schedule.Kilometer} for Vehicle {schedule.RegId} changes to DUE! ({schedule.Kilometer} kilometer crossed)");

//                    }
//                    else
//                    {
//                        schedule.Status = "Upcoming";
//                    }
//                }

//                if (c)
//                {
//                    await dbContext.SaveChangesAsync();

//                }

//            }
//        }
//    }

//    // Small local wrapper template to read incoming Master data properties
//    public class MasterDataResponse
//    {
//        public string Type { get; set; }
//        public int FreqDays { get; set; }
//        public int FreqKm { get; set; }
//    }
//}