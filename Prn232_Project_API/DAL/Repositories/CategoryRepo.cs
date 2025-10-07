namespace DAL.Repositories;

public class CategoryRepo
{
    private readonly VehicleBatteryMarketDbContext _context;
    public CategoryRepo(VehicleBatteryMarketDbContext context)
    {
        _context = context;
    }
}
