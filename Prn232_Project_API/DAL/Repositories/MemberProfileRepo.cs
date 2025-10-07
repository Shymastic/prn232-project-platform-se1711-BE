namespace DAL.Repositories;

public class MemberProfileRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public MemberProfileRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
