namespace DAL.Repositories;

public class MemberRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public MemberRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
