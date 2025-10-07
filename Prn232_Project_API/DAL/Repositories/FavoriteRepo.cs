namespace DAL.Repositories;

public class FavoriteRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public FavoriteRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
