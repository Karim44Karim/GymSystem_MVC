using GymManagement.DAL.Data.DBContexts;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>,IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Membership>> GetMembershipWithPlanAndMember(CancellationToken ct, Expression<Func<Membership, bool>>? filter = null)
        {
            var query = _dbContext.Memberships
                .Include(m => m.Plan)
                .Include(m => m.Member)
                .AsNoTracking();

            if(filter != null)
            {
                query=query.Where(filter);
            }

            return await query.ToListAsync(ct);
        }
    }
}
