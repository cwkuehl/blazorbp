// <copyright file="DatabaseHealthCheck.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Base;

using CSBP.Services.Repositories.Base;
using Microsoft.Extensions.Diagnostics.HealthChecks;

/// <summary>
/// Checks whether the application database can be reached.
/// </summary>
public sealed class DatabaseHealthCheck : IHealthCheck
{
  /// <inheritdoc />
  public async Task<HealthCheckResult> CheckHealthAsync(
    HealthCheckContext context,
    CancellationToken cancellationToken = default)
  {
    await using var dbContext = new CsbpContext();
    var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);
    return canConnect
      ? HealthCheckResult.Healthy()
      : HealthCheckResult.Unhealthy("Datenbank ist nicht verfügbar.");
  }
}
