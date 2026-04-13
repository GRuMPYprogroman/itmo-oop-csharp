using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountOperations;
using Npgsql;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Db.PostgreSql;

public class PostgresAccountOperationsRepository : IAccountOperationsRepository
{
    private readonly string _connectionString;

    public PostgresAccountOperationsRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<AccountOperation> AddAsync(AccountOperation operation)
    {
        const string sql = @"
            INSERT INTO account_operations (user_id, account_id, operation_date, type, amount)
            VALUES (@user_id, @account_id, @operation_date, @type, @amount);";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("user_id", operation.UserId);
        cmd.Parameters.AddWithValue("account_id", operation.AccountId);
        cmd.Parameters.AddWithValue("operation_date", operation.OperationDate);
        cmd.Parameters.AddWithValue("type", (int)operation.Type);
        cmd.Parameters.AddWithValue("amount", operation.Amount);

        await cmd.ExecuteNonQueryAsync();

        return operation;
    }

    public async Task<IReadOnlyCollection<AccountOperation>?> GetByAccountIdAsync(Guid accountId)
    {
        const string sql = @"
            SELECT user_id, operation_date, type, amount
            FROM account_operations
            WHERE account_id = @account_id
            ORDER BY operation_date;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("account_id", accountId);

        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();

        var result = new List<AccountOperation>();

        while (await reader.ReadAsync())
        {
            int userId = reader.GetInt32(0);
            DateTime date = reader.GetDateTime(1);
            int typeInt = reader.GetInt32(2);
            decimal amount = reader.GetDecimal(3);

            var op = new AccountOperation
            {
                UserId = userId,
                AccountId = accountId,
                OperationDate = date,
                Type = (OperationType)typeInt,
                Amount = amount,
            };

            result.Add(op);
        }

        return result;
    }
}