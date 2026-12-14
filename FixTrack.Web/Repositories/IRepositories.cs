using FixTrack.Web.Models;

namespace FixTrack.Web.Repositories;

public interface IRepairOrderRepository
{
    Task<RepairOrder?> GetByIdAsync(int id);
    Task<RepairOrder?> GetByTrackingCodeAsync(string trackingCode);
    Task<List<RepairOrder>> GetAllAsync(RepairOrderStatus? status = null, string? search = null);
    Task<int> CountActiveByTechnicianAsync(int technicianId);
    Task<int> CountCompletedByCustomerAsync(int customerId);
    Task<int> GetNextSequenceNumberAsync();
    Task AddAsync(RepairOrder order);
    Task UpdateAsync(RepairOrder order);
    Task SaveChangesAsync();
}

public interface ITechnicianRepository
{
    Task<Technician?> GetByIdAsync(int id);
    Task<List<Technician>> GetAllAsync();
    Task AddAsync(Technician technician);
    Task UpdateAsync(Technician technician);
    Task DeleteAsync(Technician technician);
    Task SaveChangesAsync();
}

public interface ISparePartRepository
{
    Task<SparePart?> GetByIdAsync(int id);
    Task<SparePart?> GetBySkuAsync(string sku);
    Task<List<SparePart>> GetAllAsync();
    Task<List<SparePart>> GetCriticalStockAsync();
    Task AddAsync(SparePart part);
    Task UpdateAsync(SparePart part);
    Task DeleteAsync(SparePart part);
    Task SaveChangesAsync();
}

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer?> GetByPhoneAsync(string phone);
    Task<List<Customer>> GetAllWithOrdersAsync();
    Task AddAsync(Customer customer);
    Task SaveChangesAsync();
}

public interface IDeviceRepository
{
    Task<Device?> GetBySerialAndCustomerAsync(string serialNumber, int customerId);
    Task AddAsync(Device device);
    Task SaveChangesAsync();
}
