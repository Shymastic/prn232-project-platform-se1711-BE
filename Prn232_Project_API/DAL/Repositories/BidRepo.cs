namespace DAL.Repositories;

public class BidRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public BidRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
