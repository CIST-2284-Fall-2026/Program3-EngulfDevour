using EngulfDevour.Data;
using Microsoft.EntityFrameworkCore;

namespace EngulfDevour.Services;

public sealed class AccountingDataService(IDbContextFactory<AppDbContext> factory)
{
    public async Task<List<BalanceSheetItem>> LoadBalanceSheetAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.BalanceSheetItems.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
    }

    public async Task<int> SaveBalanceItemAsync(BalanceSheetItem item)
    {
        await using var db = await factory.CreateDbContextAsync();

        if (item.Id == 0)
        {
            db.BalanceSheetItems.Add(item);
        }
        else
        {
            var existing = await db.BalanceSheetItems.FindAsync(item.Id)
                ?? throw new InvalidOperationException("This balance sheet entry no longer exists.");

            existing.Category = item.Category;
            existing.Name = item.Name;
            existing.Amount = item.Amount;
        }

        await db.SaveChangesAsync();
        return item.Id;
    }

    public async Task DeleteBalanceItemAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.BalanceSheetItems.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task<List<ReserveItem>> LoadReserveItemsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.ReserveItems.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
    }

    public async Task<int> SaveReserveItemAsync(ReserveItem item)
    {
        await using var db = await factory.CreateDbContextAsync();

        if (item.Id == 0)
        {
            db.ReserveItems.Add(item);
        }
        else
        {
            var existing = await db.ReserveItems.FindAsync(item.Id)
                ?? throw new InvalidOperationException("This reserve item no longer exists.");

            existing.Name = item.Name;
            existing.Amount = item.Amount;
            existing.UsefulLife = item.UsefulLife;
        }

        await db.SaveChangesAsync();
        return item.Id;
    }

    public async Task DeleteReserveItemAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.ReserveItems.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task ReplaceReserveItemsAsync(IEnumerable<ReserveItem> items)
    {
        await using var db = await factory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        await db.ReserveItems.ExecuteDeleteAsync();
        db.ReserveItems.AddRange(items);
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
    }
}