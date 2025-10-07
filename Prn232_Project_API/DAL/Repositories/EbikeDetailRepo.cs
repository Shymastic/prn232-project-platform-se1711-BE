namespace DAL.Repositories;

public class EbikeDetailRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public EbikeDetailRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
