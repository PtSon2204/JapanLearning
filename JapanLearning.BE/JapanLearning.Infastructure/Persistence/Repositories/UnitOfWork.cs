using JapanLearning.Domain.Interfaces;
using JapanLearning.Infastructure.Persistence;

namespace JapanLearning.Infastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        //private readonly AppDbContext _context;

        //public UnitOfWork(AppDbContext context)
        //{
        //    _context = context;
        //}

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            //  return await _context.SaveChangesAsync(ct);
            return 1;
        }

        public void Dispose()
        {
           // _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
