namespace DAL.Repositories;

public class PaymentRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public PaymentRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
