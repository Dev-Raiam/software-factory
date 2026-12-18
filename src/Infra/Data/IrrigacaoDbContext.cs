using System.Reflection;
using Irrigacao.Api.Infra.Data.Mappings;
using Irrigacao.Api.Infra.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Irrigacao.Api.Infra.Data;

public class IrrigacaoDbContext(DbContextOptions options, ICurrentTenant currentTenant)
    : DbContext(options)
{
    private static readonly MethodInfo ApplyTenantFilterMethod =
        typeof(IrrigacaoDbContext).GetMethod(
            nameof(ApplyTenantFilter),
            BindingFlags.NonPublic | BindingFlags.Instance
        )!;

    public Guid? CurrentContaId => currentTenant.ContaId;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder
            .AddInterceptors(TenantSaveChangesInterceptor.Instance)
            .ConfigureWarnings(warnings =>
                warnings.Ignore(CoreEventId.SaveChangesFailed, RelationalEventId.CommandError)
            );

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ApplyMappings(modelBuilder);
        ApplyTenantFilters(modelBuilder);
    }

    protected virtual void ApplyMappings(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(IrrigacaoDbContext).Assembly,
            type => type.Namespace == typeof(OutboxMessageMapping).Namespace
        );

    private void ApplyTenantFilters(ModelBuilder modelBuilder)
    {
        var tenantTypes = modelBuilder
            .Model.GetEntityTypes()
            .Where(entityType =>
                entityType.BaseType is null && entityType.ClrType.IsAssignableTo(typeof(ITenant))
            )
            .Select(entityType => entityType.ClrType)
            .ToList();

        foreach (var tenantType in tenantTypes)
        {
            ApplyTenantFilterMethod.MakeGenericMethod(tenantType).Invoke(this, [modelBuilder]);
        }
    }

    private void ApplyTenantFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenant
    {
        var entity = modelBuilder.Entity<TEntity>();
        entity.HasQueryFilter(tenant => tenant.ContaId == CurrentContaId);
        entity.Property(nameof(ITenant.ContaId)).IsConcurrencyToken();
    }
}
