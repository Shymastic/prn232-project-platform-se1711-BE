namespace DAL.Repositories;

public class ReviewRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public ReviewRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
