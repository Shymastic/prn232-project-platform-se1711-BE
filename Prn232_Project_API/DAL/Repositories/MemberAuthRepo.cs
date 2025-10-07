using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class MemberAuthRepo
    {
        private readonly VehicleBatteryMarketDbContext _context;
        public MemberAuthRepo(VehicleBatteryMarketDbContext context)
        {
            _context = context;
        }
    }
}
