namespace DAL.Repositories;

public class ContractRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public ContractRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
