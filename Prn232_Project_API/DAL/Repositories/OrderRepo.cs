namespace DAL.Repositories;

public class OrderRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public OrderRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
