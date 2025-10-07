namespace DAL.Repositories;

public class ListingRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public ListingRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
