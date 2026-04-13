using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.UserRepository;
using Npgsql;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Db.PostgreSql;

public class PostgresUserRepository : IUserRepository
{
    private readonly string _connectionString;

    public PostgresUserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<User> AddAsync(string username, int pincode)
    {
        const string sql = @"
            INSERT INTO users (user_name, pincode)
            VALUES (@user_name, @pincode)
            RETURNING id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("user_name", username);
        cmd.Parameters.AddWithValue("pincode", pincode);

        object? result = await cmd.ExecuteScalarAsync();
        int id = (int)(result ?? throw new InvalidOperationException("No id returned"));

        var user = new User
        {
            Id = id,
            UserName = username,
            Pincode = pincode,
        };

        return user;
    }

    public async Task RemoveAsync(int userId)
    {
        const string sql = @"DELETE FROM users WHERE id = @id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("id", userId);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE users
            SET user_name = @user_name,
                pincode   = @pincode
            WHERE id = @id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("id", user.Id);
        cmd.Parameters.AddWithValue("user_name", user.UserName);
        cmd.Parameters.AddWithValue("pincode", user.Pincode);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        const string sql = @"
            SELECT user_name, pincode
            FROM users
            WHERE id = @id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("id", userId);

        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        string userName = reader.GetString(0);
        int pin = reader.GetInt32(1);

        var user = new User
        {
            Id = userId,
            UserName = userName,
            Pincode = pin,
        };

        return user;
    }
}