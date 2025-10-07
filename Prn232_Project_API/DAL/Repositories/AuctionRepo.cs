namespace DAL.Repositories;

public class AuctionRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public AuctionRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
