
using LaundryApi.Interface;
using LaundryApi.Models;
using LaundryAPI.Models;
using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;
using System.Data;

namespace LaundryApi.Services;

public class CustomerService : ICustomerService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(
        IConfiguration configuration,
        ILogger<CustomerService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<List<Customer>> GetCustomersAsync(
        string? customerName,
        string? phone,
        string? email,
        int limit,
        int offset)
    {
        var customers = new List<Customer>();

        try
        {
            _logger.LogInformation(
                "Start GetCustomersAsync");

            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            await using var connection =
                new NpgsqlConnection(connectionString);

            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(
                """
                SELECT * FROM poslaundry.get_customer(
                    @p_customer_name,
                    @p_phone,
                    @p_email,
                    @p_city,
                    @p_limit,
                    @p_offset
                )
                """,
                connection
            );

            command.Parameters.Add(
                 "p_customer_name",
                 NpgsqlDbType.Text
             ).Value = (object?)customerName ?? DBNull.Value;

            command.Parameters.Add(
                "p_phone",
                NpgsqlDbType.Text
            ).Value = (object?)phone ?? DBNull.Value;

            command.Parameters.Add(
                "p_email",
                NpgsqlDbType.Text
            ).Value = (object?)email ?? DBNull.Value;

            command.Parameters.Add(
                "p_city",
                NpgsqlDbType.Text
            ).Value = DBNull.Value;

            command.Parameters.Add(
                "p_limit",
                NpgsqlDbType.Integer
            ).Value = limit;

            command.Parameters.Add(
                "p_offset",
                NpgsqlDbType.Integer
            ).Value = offset;

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var customer = new Customer
                {
                    CustomerId = reader.GetGuid(
                        reader.GetOrdinal("customer_id")),

                    FullName = reader.IsDBNull(
                        reader.GetOrdinal("full_name"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("full_name")),

                    Phone = reader.IsDBNull(
                        reader.GetOrdinal("phone"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("phone")),

                    Email = reader.IsDBNull(
                        reader.GetOrdinal("email"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("email")),

                    CreatedAt = reader.GetDateTime(
                        reader.GetOrdinal("created_at")),

                    PrimaryAddress = reader.IsDBNull(
                        reader.GetOrdinal("primary_address"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("primary_address")),

                    ActiveMembership = reader.IsDBNull(
                        reader.GetOrdinal("active_membership"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("active_membership")),

                    TotalCount = reader.GetInt64(
                        reader.GetOrdinal("total_count"))
                };

                customers.Add(customer);
            }

            _logger.LogInformation(
                "Finish GetCustomersAsync. Total records: {Count}",
                customers.Count);

            return customers;
        } catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error GetCustomersAsync");

            throw;
        }
    }
}
