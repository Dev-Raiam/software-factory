using Irrigacao.Api.Infra.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Irrigacao.Api.Infra.Data;

public sealed class TenantSaveChangesInterceptor : SaveChangesInterceptor
{
    public const string NoCurrentTenantMessage =
        "Não há conta atual: dados de conta não podem ser gravados.";
    public const string OtherTenantMessage = "O registro pertence a outra conta.";

    private TenantSaveChangesInterceptor() { }

    public static TenantSaveChangesInterceptor Instance { get; } = new();

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result
    )
    {
        GuardTenantEntries(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        GuardTenantEntries(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private static void GuardTenantEntries(DbContext? context)
    {
        if (context is not IrrigacaoDbContext irrigacaoContext)
        {
            return;
        }

        var currentContaId = irrigacaoContext.CurrentContaId;
        foreach (var entry in irrigacaoContext.ChangeTracker.Entries<ITenant>().ToList())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    StampAdded(entry, currentContaId);
                    break;
                case EntityState.Modified or EntityState.Deleted:
                    GuardChanged(entry, currentContaId);
                    break;
            }
        }
    }

    private static void StampAdded(EntityEntry<ITenant> entry, Guid? currentContaId)
    {
        var contaId = ContaIdOf(entry);
        if (currentContaId is not { } current)
        {
            throw new InvalidOperationException(NoCurrentTenantMessage);
        }

        if (contaId.CurrentValue != Guid.Empty && contaId.CurrentValue != current)
        {
            throw new InvalidOperationException(OtherTenantMessage);
        }

        contaId.CurrentValue = current;
    }

    private static void GuardChanged(EntityEntry<ITenant> entry, Guid? currentContaId)
    {
        var contaId = ContaIdOf(entry);
        if (currentContaId is not { } current)
        {
            throw new InvalidOperationException(NoCurrentTenantMessage);
        }

        if (contaId.OriginalValue != current || contaId.CurrentValue != current)
        {
            throw new InvalidOperationException(OtherTenantMessage);
        }
    }

    private static PropertyEntry<ITenant, Guid> ContaIdOf(EntityEntry<ITenant> entry) =>
        entry.Property<Guid>(nameof(ITenant.ContaId));
}
