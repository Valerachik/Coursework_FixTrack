using FixTrack.Web.Data;
using FixTrack.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FixTrack.Web.Repositories;

public class EfRepairOrderRepository : IRepairOrderRepository
{
    private readonly FixTrackDbContext _context;

    public EfRepairOrderRepository(FixTrackDbContext context) => _context = context;

    public Task<RepairOrder?> GetByIdAsync(int id) =>
        _context.RepairOrders
            .Include(r => r.Customer)
            .Include(r => r.Device)
            .Include(r => r.Technician)
            .Include(r => r.SparePart)
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task<RepairOrder?> GetByTrackingCodeAsync(string trackingCode) =>
        _context.RepairOrders
            .Include(r => r.Customer)
            .Include(r => r.Device)
            .Include(r => r.Technician)
            .Include(r => r.SparePart)
            .FirstOrDefaultAsync(r => r.TrackingCode.ToUpper() == trackingCode.Trim().ToUpper());

    public async Task<List<RepairOrder>> GetAllAsync(RepairOrderStatus? status = null, string? search = null)
    {
        var query = _context.RepairOrders
            .Include(r => r.Customer)
            .Include(r => r.Device)
            .Include(r => r.Technician)
            .Include(r => r.SparePart)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(r =>
                r.TrackingCode.ToLower().Contains(term) ||
                (r.Customer != null && (r.Customer.FullName.ToLower().Contains(term) || r.Customer.Phone.ToLower().Contains(term))) ||
                (r.Device != null && (r.Device.Brand.ToLower().Contains(term) || r.Device.Model.ToLower().Contains(term) || r.Device.SerialNumber.ToLower().Contains(term))));
        }

        return await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public Task<int> CountActiveByTechnicianAsync(int technicianId) =>
        _context.RepairOrders.CountAsync(r =>
            r.TechnicianId == technicianId &&
            (r.Status == RepairOrderStatus.Received ||
             r.Status == RepairOrderStatus.Diagnosing ||
             r.Status == RepairOrderStatus.InProgress ||
             r.Status == RepairOrderStatus.Ready));

    public Task<int> CountCompletedByCustomerAsync(int customerId) =>
        _context.RepairOrders.CountAsync(r =>
            r.CustomerId == customerId &&
            r.Status == RepairOrderStatus.Issued);

    public async Task<int> GetNextSequenceNumberAsync()
    {
        var count = await _context.RepairOrders.CountAsync();
        return 3000 + count + 1;
    }

    public async Task AddAsync(RepairOrder order) => await _context.RepairOrders.AddAsync(order);

    public Task UpdateAsync(RepairOrder order)
    {
        _context.RepairOrders.Update(order);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}

public class EfTechnicianRepository : ITechnicianRepository
{
    private readonly FixTrackDbContext _context;

    public EfTechnicianRepository(FixTrackDbContext context) => _context = context;

    public Task<Technician?> GetByIdAsync(int id) =>
        _context.Technicians.Include(t => t.RepairOrders).FirstOrDefaultAsync(t => t.Id == id);

    public Task<List<Technician>> GetAllAsync() =>
        _context.Technicians.Include(t => t.RepairOrders).OrderBy(t => t.FullName).ToListAsync();

    public async Task AddAsync(Technician technician) => await _context.Technicians.AddAsync(technician);

    public Task UpdateAsync(Technician technician)
    {
        _context.Technicians.Update(technician);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Technician technician)
    {
        _context.Technicians.Remove(technician);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}

public class EfSparePartRepository : ISparePartRepository
{
    private readonly FixTrackDbContext _context;

    public EfSparePartRepository(FixTrackDbContext context) => _context = context;

    public Task<SparePart?> GetByIdAsync(int id) =>
        _context.SpareParts.FirstOrDefaultAsync(s => s.Id == id);

    public Task<SparePart?> GetBySkuAsync(string sku) =>
        _context.SpareParts.FirstOrDefaultAsync(s => s.Sku.ToUpper() == sku.Trim().ToUpper());

    public Task<List<SparePart>> GetAllAsync() =>
        _context.SpareParts.OrderBy(s => s.Name).ToListAsync();

    public Task<List<SparePart>> GetCriticalStockAsync() =>
        _context.SpareParts
            .Where(s => s.StockQuantity <= SparePart.CriticalStockThreshold)
            .OrderBy(s => s.StockQuantity)
            .ToListAsync();

    public async Task AddAsync(SparePart part) => await _context.SpareParts.AddAsync(part);

    public Task UpdateAsync(SparePart part)
    {
        _context.SpareParts.Update(part);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(SparePart part)
    {
        _context.SpareParts.Remove(part);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}

public class EfCustomerRepository : ICustomerRepository
{
    private readonly FixTrackDbContext _context;

    public EfCustomerRepository(FixTrackDbContext context) => _context = context;

    public Task<Customer?> GetByIdAsync(int id) =>
        _context.Customers.Include(c => c.Devices).Include(c => c.RepairOrders).FirstOrDefaultAsync(c => c.Id == id);

    public Task<Customer?> GetByPhoneAsync(string phone)
    {
        var normalized = phone.Trim();
        return _context.Customers
            .Include(c => c.Devices)
            .Include(c => c.RepairOrders)
            .FirstOrDefaultAsync(c => c.Phone == normalized);
    }

    public Task<List<Customer>> GetAllWithOrdersAsync() =>
        _context.Customers
            .Include(c => c.Devices)
            .Include(c => c.RepairOrders)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Customer customer) => await _context.Customers.AddAsync(customer);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}

public class EfDeviceRepository : IDeviceRepository
{
    private readonly FixTrackDbContext _context;

    public EfDeviceRepository(FixTrackDbContext context) => _context = context;

    public Task<Device?> GetBySerialAndCustomerAsync(string serialNumber, int customerId) =>
        _context.Devices.FirstOrDefaultAsync(d =>
            d.CustomerId == customerId &&
            d.SerialNumber.ToUpper() == serialNumber.Trim().ToUpper());

    public async Task AddAsync(Device device) => await _context.Devices.AddAsync(device);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
