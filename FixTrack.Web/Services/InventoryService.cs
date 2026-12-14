using FixTrack.Web.Models;
using FixTrack.Web.Repositories;

namespace FixTrack.Web.Services;

public interface IInventoryService
{
    bool IsCriticalStock(int quantity);
    Task<SparePart> ConsumePartAsync(int sparePartId, int quantity);
    Task<SparePart> RestockPartAsync(int sparePartId, int amount);
    Task<List<SparePart>> GetCriticalStockPartsAsync();
}

/// <summary>
/// Фіча 3: Складський облік запчастин, списання при ремонті та контроль критичного залишку.
/// </summary>
public class InventoryService : IInventoryService
{
    private readonly ISparePartRepository _sparePartRepository;

    public InventoryService(ISparePartRepository sparePartRepository)
    {
        _sparePartRepository = sparePartRepository;
    }

    public bool IsCriticalStock(int quantity) => quantity <= SparePart.CriticalStockThreshold;

    public async Task<SparePart> ConsumePartAsync(int sparePartId, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість для списання має бути більшою за 0.");
        }

        var part = await _sparePartRepository.GetByIdAsync(sparePartId)
            ?? throw new KeyNotFoundException($"Запчастину з ID {sparePartId} не знайдено.");

        if (part.StockQuantity < quantity)
        {
            throw new InvalidOperationException(
                $"Недостатньо запчастини «{part.Name}» на складі. Доступно: {part.StockQuantity} шт., потрібно: {quantity} шт.");
        }

        part.StockQuantity -= quantity;
        await _sparePartRepository.UpdateAsync(part);
        await _sparePartRepository.SaveChangesAsync();
        return part;
    }

    public async Task<SparePart> RestockPartAsync(int sparePartId, int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Кількість для поповнення має бути більшою за 0.");
        }

        var part = await _sparePartRepository.GetByIdAsync(sparePartId)
            ?? throw new KeyNotFoundException($"Запчастину з ID {sparePartId} не знайдено.");

        part.StockQuantity += amount;
        await _sparePartRepository.UpdateAsync(part);
        await _sparePartRepository.SaveChangesAsync();
        return part;
    }

    public Task<List<SparePart>> GetCriticalStockPartsAsync() =>
        _sparePartRepository.GetCriticalStockAsync();
}
