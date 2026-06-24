using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ScheduleService.Models;
using ScheduleService.Services;
//using ScheduleService.Data;
namespace ScheduleService.Repository
{
    public class ServiceScheduleRepository
    {
        private readonly ScheduleContext _context;
        public ServiceScheduleRepository(ScheduleContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceSchedule>> GetServiceSchedules()
        {
            return await _context.ServiceSchedules.ToListAsync();
        }

        public async Task<ServiceSchedule?> GetServiceScheduleById(string ServiceId)
        {
            return await _context.ServiceSchedules.FindAsync(ServiceId);
        }

        public async Task<bool> ExistsAsync(string ServiceId)
        {
            return await _context.ServiceSchedules.AnyAsync(s=>s.ServiceId == ServiceId);
        }

        public async Task<ServiceSchedule> AddAsync(ServiceSchedule serviceSchedule)
        {
            await _context.ServiceSchedules.AddAsync(serviceSchedule);
            await _context.SaveChangesAsync();
            return serviceSchedule;
        }

        //    public async Task AddAsync(ServiceSchedule schedule)
        //    {
        //        var parameters = new[]
        //        {
        //    new SqlParameter("@RegId", (object)schedule.RegId ?? DBNull.Value),
        //    new SqlParameter("@Type", (object)schedule.Type ?? DBNull.Value),
        //    new SqlParameter("@Model", (object)schedule.Model ?? DBNull.Value),
        //    new SqlParameter("@NameOfService", (object)schedule.NameOfService ?? DBNull.Value),
        //    new SqlParameter("@Description", (object)schedule.Description ?? DBNull.Value),
        //    new SqlParameter("@Kilometer", schedule.Kilometer),
        //    new SqlParameter("@LastServiceDate", schedule.LastServiceDate),
        //    new SqlParameter("@ScheduleDate", schedule.ScheduleDate),
        //    new SqlParameter("@Status", (object)schedule.Status ?? DBNull.Value)
        //};

        //        await _context.Database.ExecuteSqlRawAsync(
        //            "EXEC sp_InsertServiceSchedule @RegId, @Type, @Model, @NameOfService, @Description, @Kilometer, @LastServiceDate, @ScheduleDate, @Status",
        //            parameters);
        //    }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<ServiceSchedule> UpdateStatus(string ServiceId,string Status)
        {
            var g = await _context.ServiceSchedules.FirstOrDefaultAsync(s => s.ServiceId == ServiceId);
            if(g == null)
            {
                throw new KeyNotFoundException($"Service with the service id {ServiceId} is not found");
            }

            g.Status = Status;

            await _context.SaveChangesAsync();
            return g;

        }


        public async Task<IEnumerable<ServiceSchedule>> GetServiceScheduleBystatus(string Status)

        {

            return await _context.ServiceSchedules.Where(s => s.Status == Status).ToListAsync();

        }


        public async Task<string> UpdateOdometer(string RegId, int Kilometer)
        {
            var n = await _context.ServiceSchedules.Where(y => y.RegId == RegId).ToListAsync();
            if (n == null)
            {
                throw new KeyNotFoundException($"Reg Id '{RegId}' does not exists");
            }


            foreach(var nn in n)
            {
                nn.Kilometer = nn.Kilometer + Kilometer;

            }

            //if(double.TryParse(Kilometer,out double extK))
            //{
            //    n.Kilo += extK;
            //}

            await _context.SaveChangesAsync();
            return "Ok";
        }

    }
}
