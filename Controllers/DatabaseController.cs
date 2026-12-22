
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using NpgsqlTypes;
using System.Data;

namespace LaundryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatabaseController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public DatabaseController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("customer-schema")]
    public async Task<IActionResult> GetCustomerSchema()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            """
            SELECT * FROM poslaundry.get_customer(
                @p_customer_name,
                @p_phone,
                @p_email,
                @p_limit,
                @p_offset
            )
            """,
            connection
        );

        command.Parameters.AddWithValue("p_customer_name", DBNull.Value);

        command.Parameters.AddWithValue("p_phone", DBNull.Value);

        command.Parameters.AddWithValue("p_email", DBNull.Value);

        command.Parameters.AddWithValue("p_limit", 1);

        command.Parameters.AddWithValue("p_offset", 0);

        await using var reader = await command.ExecuteReaderAsync();

        var columns = new List<object>();

        for (int i = 0; i < reader.FieldCount; i++)
        {
            columns.Add(new
            {
                name = reader.GetName(i),
                dataType = reader.GetDataTypeName(i),
                clrType = reader.GetFieldType(i).Name
            });
        }

        object? sampleData = null;

        if (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] =
                    await reader.IsDBNullAsync(i)
                        ? null
                        : reader.GetValue(i);
            }

            sampleData = row;
        }

        return Ok(new
        {
            success = true,
            message = "Customer response schema retrieved",
            columns,
            sampleData
        });
    }


    [HttpGet("membership-schema")]
    public async Task<IActionResult> GetMembershipSchema(
        [FromQuery] bool active = true)
    {
        try
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            await using var connection = new NpgsqlConnection(connectionString);

            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(
                """
                SELECT * FROM poslaundry.get_membershipplan(@p_actived)
                """,
                connection
            );

            command.Parameters.Add(
                "p_actived",
                NpgsqlDbType.Boolean
            ).Value = active;

            await using var reader = await command.ExecuteReaderAsync();

            var columns = new List<object>();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                columns.Add(new
                {
                    name = reader.GetName(i),
                    dataType = reader.GetDataTypeName(i),
                    clrType = reader.GetFieldType(i).Name
                });
            }

            var sampleData = new List<Dictionary<string, object?>>();

            int rowCount = 0;

            while (await reader.ReadAsync() && rowCount < 3)
            {
                var row = new Dictionary<string, object?>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] =
                        await reader.IsDBNullAsync(i)
                            ? null
                            : reader.GetValue(i);
                }

                sampleData.Add(row);
                rowCount++;
            }

            return Ok(new
            {
                success = true,
                message = "Membership response schema retrieved",
                columns,
                sampleData
            });
        } catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = ex.Message,
                innerError = ex.InnerException?.Message
            });
        }
    }


}
