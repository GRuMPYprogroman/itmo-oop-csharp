using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountRepository;
using Npgsql;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Db.PostgreSql;

public class PostgresAccountRepository : IAccountRepository
{
    private readonly string _connectionString;

    public PostgresAccountRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<Account> AddAsync(Account account)
    {
        const string sql = @"
            INSERT INTO accounts (account_id, user_id, balance)
            VALUES (@account_id, @user_id, @balance);";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("account_id", account.AccountId);
        cmd.Parameters.AddWithValue("user_id", account.UserId);
        cmd.Parameters.AddWithValue("balance", account.Balance);

        await cmd.ExecuteNonQueryAsync();

        return account;
    }

    public async Task RemoveAsync(Guid accountId)
    {
        const string sql = @"DELETE FROM accounts WHERE account_id = @account_id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("account_id", accountId);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(Account account)
    {
        const string sql = @"
            UPDATE accounts
            SET user_id = @user_id,
                balance = @balance
            WHERE account_id = @account_id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("account_id", account.AccountId);
        cmd.Parameters.AddWithValue("user_id", account.UserId);
        cmd.Parameters.AddWithValue("balance", account.Balance);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyCollection<Account>?> GetByUserIdAsync(int userId)
    {
        const string sql = @"
            SELECT account_id, balance
            FROM accounts
            WHERE user_id = @user_id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("user_id", userId);

        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();

        var result = new List<Account>();

        while (await reader.ReadAsync())
        {
            Guid accountId = reader.GetGuid(0);
            decimal balance = reader.GetDecimal(1);

            var account = new Account(balance)
            {
                UserId = userId,
                AccountId = accountId,
            };

            result.Add(account);
        }

        return result;
    }

    public async Task<Account?> GetByIdAsync(Guid accountId)
    {
        const string sql = @"
            SELECT user_id, balance
            FROM accounts
            WHERE account_id = @account_id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("account_id", accountId);

        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        int userId = reader.GetInt32(0);
        decimal balance = reader.GetDecimal(1);

        var account = new Account(balance)
        {
            UserId = userId,
            AccountId = accountId,
        };

        return account;
    }
}