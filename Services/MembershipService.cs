
using System.Text.Json;
using LaundryApi.Interface;
using LaundryApi.Models;
using Npgsql;
using NpgsqlTypes;

namespace LaundryApi.Services;

public class MembershipService : IMembershipService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<MembershipService> _logger;

    public MembershipService(IConfiguration configuration, ILogger<MembershipService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<List<MembershipPlan>> GetMembershipPlansAsync(bool active)
    {
        _logger.LogInformation("Start GetMembershipPlansAsync. Active: {Active}", active);

        try
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            await using var connection = new NpgsqlConnection(connectionString);

            await connection.OpenAsync();

            await using var cmd = new NpgsqlCommand(
                "SHOW search_path;",
                connection
            );

            var searchPath = await cmd.ExecuteScalarAsync();

            _logger.LogInformation("PostgreSQL Search Path: {SearchPath}", searchPath);


            await using var command = new NpgsqlCommand(
                "SELECT poslaundry.get_membershipplan(@p_actived)",
                connection
            );

            command.Parameters.Add( "p_actived", NpgsqlDbType.Boolean).Value = active;

            var result = await command.ExecuteScalarAsync();

            if (result == null || result == DBNull.Value)
            {
                return new List<MembershipPlan>();
            }

            var json = result.ToString();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var membershipPlans =
                JsonSerializer.Deserialize<List<MembershipPlan>>(
                    json!,
                    options
                ) ?? new List<MembershipPlan>();

            _logger.LogInformation("Finish GetMembershipPlansAsync. Total: {Total}", membershipPlans.Count);

            return membershipPlans;
        } catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error GetMembershipPlansAsync. Active: {Active}",
                active
            );

            throw;
        }
    }
}
