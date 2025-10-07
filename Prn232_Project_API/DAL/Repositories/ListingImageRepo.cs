namespace DAL.Repositories;

public class ListingImageRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public ListingImageRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
