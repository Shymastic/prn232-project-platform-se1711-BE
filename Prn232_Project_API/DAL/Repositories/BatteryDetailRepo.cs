namespace DAL.Repositories;

public class BatteryDetailRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public BatteryDetailRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
