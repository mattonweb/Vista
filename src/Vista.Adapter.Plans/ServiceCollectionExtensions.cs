namespace Vista.Adapter.Plans;

using System;
using System.IO.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vista.Adapter.Plans.Contracts;
using Vista.Adapter.Plans.Services;

/// <summary>
/// Registers the plans adapter with dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IBudgetCalculator"/>, <see cref="IStarterBudgets"/> and <see cref="IPlanFiles"/> as
    /// singletons. The adapter uses the registered <c>System.IO.Abstractions.IFileSystem</c>, and registers the real
    /// file system when there is none.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <returns>The same service collection, so registrations can continue.</returns>
    public static IServiceCollection AddPlansAdapter(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<IFileSystem, FileSystem>();
        services.AddSingleton<IBudgetCalculator, BudgetCalculator>();
        services.AddSingleton<IStarterBudgets, StarterBudgets>();
        services.AddSingleton<IPlanFiles, PlanFiles>();
        return services;
    }
}
