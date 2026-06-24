using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VehicleService.Models;


namespace VehicleService.Repository
{
    public class VehicleRepository
    {
        private readonly VehicleDbContext _context;

        public VehicleRepository(VehicleDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Vehicle>> GetAllVehiclesAsync()
        {
            return await _context.Vehicles.ToListAsync();
        }

        public async Task<Vehicle?> GetVehicleByRegistrationIdAsync(string registrationId)
        {
            return await _context.Vehicles.FindAsync(registrationId);
        }

        public async Task<Vehicle?> GetVehicleByChasisNumberAsync(string chasisNumber)
        {
            return await _context.Vehicles
                .FirstOrDefaultAsync(v => v.ChasisNumber == chasisNumber);
        }

        //public async Task<Vehicle> AddVehicleAsync(Vehicle vehicle)
        //{
        //    _context.Vehicles.Add(vehicle);
        //    await _context.SaveChangesAsync();
        //    return vehicle;
        //} 


        //    public async Task<Vehicle?> AddVehicleAsync(Vehicle v)
        //    {
        //        var parameters = new[]
        //        {
        //    new SqlParameter("@RegId", v.RegId),
        //    new SqlParameter("@VType", v.VType),
        //    new SqlParameter("@Make", v.Make),
        //    new SqlParameter("@Model", v.Model),
        //    new SqlParameter("@ManufactureYear", v.ManufactureYear),
        //    new SqlParameter("@ChasisNumber", v.ChasisNumber),
        //    new SqlParameter("@Kilo", v.Kilo),
        //    new SqlParameter("@PermitEndDate", v.PermitEndDate),
        //    new SqlParameter("@PollutionCheckDate", v.PollutionCheckDate),
        //    new SqlParameter("@InsuranceEndDate", v.InsuranceEndDate),
        //    new SqlParameter("@FCRenewal", v.FCRenewal),
        //    new SqlParameter("@LastServiceDate", v.LastServiceDate),
        //    new SqlParameter("@ScheduledDate", v.ScheduledDate)
        //};

        //        // Assuming the procedure is named sp_InsertVehicle
        //        await _context.Database.ExecuteSqlRawAsync(
        //            "EXEC sp_InsertVehicle @RegId, @VType, @Make, @Model, @ManufactureYear, @ChasisNumber, @Kilo, @PermitEndDate, @PollutionCheckDate, @InsuranceEndDate, @FCRenewal, @LastServiceDate, @ScheduledDate",
        //            parameters);

        //        return v;
        //    }



        public async Task<Vehicle?> AddVehicleAsync(Vehicle v)
        {
            var parameters = new[]
            {
        new SqlParameter("@RegId", v.RegId),
        new SqlParameter("@VType", v.VType),
        new SqlParameter("@Make", v.Make),
        new SqlParameter("@Model", v.Model),
        new SqlParameter("@ManufactureYear", v.ManufactureYear),
        new SqlParameter("@ChasisNumber", v.ChasisNumber),
        new SqlParameter("@Kilo", v.Kilo),
        // Use ?? (object)DBNull.Value to convert nulls to SQL-compatible nulls
        new SqlParameter("@PermitEndDate", (object)v.PermitEndDate ?? DBNull.Value),
        new SqlParameter("@PollutionCheckDate", (object)v.PollutionCheckDate ?? DBNull.Value),
        new SqlParameter("@InsuranceEndDate", (object)v.InsuranceEndDate ?? DBNull.Value),
        new SqlParameter("@FCRenewal", (object)v.FCRenewal ?? DBNull.Value),
        new SqlParameter("@LastServiceDate", (object)v.LastServiceDate ?? DBNull.Value),
        new SqlParameter("@ScheduledDate", (object)v.ScheduledDate ?? DBNull.Value)
    };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_InsertVehicle @RegId, @VType, @Make, @Model, @ManufactureYear, @ChasisNumber, @Kilo, @PermitEndDate, @PollutionCheckDate, @InsuranceEndDate, @FCRenewal, @LastServiceDate, @ScheduledDate",
                parameters);

            return v;
        }


        public async Task<Vehicle?> UpdateVehicleAsync(string registrationId, Vehicle vehicle)
        {
            var existingVehicle = await _context.Vehicles.FindAsync(registrationId);
            if (existingVehicle == null)
            {
                return null;
            }

            existingVehicle.VType = vehicle.VType;
            existingVehicle.Make = vehicle.Make;
            existingVehicle.Model = vehicle.Model;
            existingVehicle.ManufactureYear = vehicle.ManufactureYear;
            existingVehicle.ChasisNumber = vehicle.ChasisNumber;
            existingVehicle.PermitEndDate = vehicle.PermitEndDate;
            existingVehicle.PollutionCheckDate = vehicle.PollutionCheckDate;
            existingVehicle.InsuranceEndDate = vehicle.InsuranceEndDate;

            await _context.SaveChangesAsync();
            return existingVehicle;
        }

        public async Task<bool> DeleteVehicleAsync(string registrationId)
        {
            var vehicle = await _context.Vehicles.FindAsync(registrationId);
            if (vehicle == null)
            {
                return false;
            }

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RegistrationIdExistsAsync(string registrationId)
        {
            return await _context.Vehicles.AnyAsync(v => v.RegId == registrationId);
        }

        public async Task<bool> ChasisNumberExistsAsync(string chasisNumber)
        {
            return await _context.Vehicles.AnyAsync(v => v.ChasisNumber == chasisNumber);
        }


        public async Task<Vehicle> UpdateOdometer(string RegId,int Kilometer)
        {
            var n = await _context.Vehicles.FirstOrDefaultAsync(y => y.RegId == RegId);
            if(n == null)
            {
                throw new KeyNotFoundException($"Reg Id '{RegId}' does not exists");
            }

            //if(double.TryParse(Kilometer,out double extK))
            //{
            //    n.Kilo += extK;
            //}
            n.Kilo = n.Kilo + Kilometer;

            await _context.SaveChangesAsync();
            return n;
        }
    }
}
