using Microsoft.EntityFrameworkCore;
using MasterService.Models;

namespace MasterService.Repository
{
    public class MasterRepository
    {
        private readonly MasterContext _context;

        public MasterRepository(MasterContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Master>> GetAllMastersAsync()
        {
            return await _context.Masters.ToListAsync();
        }

        //public async Task<Master?> GetMasterByTypeAsync(string type)
        //{
        //    return await _context.Masters.FindAsync(type);
        //}
        public async Task<IEnumerable<Master?>> GetMasterByTypeAsync(string type)
        {
            // ❌ OLD BROKEN LINE: return await _context.Masters.FindAsync(type);

            // 🚀 NEW FIXED LINE: Query the Type property cleanly, handling string comparisons safely
            return await _context.Masters
                .Where(m => m.Type.ToLower() == type.ToLower()).ToListAsync();
        }


        //public async Task<Master?> GetMasterByTypeAsyncB(string type, string NameOfService)
        //{
        //    return await _context.Masters.FirstOrDefaultAsync(m => m.Type.ToLower() == type.ToLower());
        //}


        public async Task<Master> GetMasterByTypeAsyncB(string type, string nameOfService)
        {
            // Use both fields to uniquely identify the record
            return await _context.Masters
                .FirstOrDefaultAsync(m =>
                    m.Type.ToLower() == type.ToLower() &&
                    m.NameOfService.ToLower() == nameOfService.ToLower());
        }

        public async Task<bool> ExistsAsync(string type)
        {
            return await _context.Masters.AnyAsync(m => m.Type.ToLower() == type.ToLower());
        }

        public void Add(Master master)
        {
            _context.Masters.Add(master);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}