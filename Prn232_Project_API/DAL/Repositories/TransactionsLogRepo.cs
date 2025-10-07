namespace DAL.Repositories;

public class TransactionsLogRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public TransactionsLogRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
