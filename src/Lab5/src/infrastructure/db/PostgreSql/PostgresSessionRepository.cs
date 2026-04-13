using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.SessionRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Db.PostgreSql;

public class PostgresSessionRepository : ISessionRepository
{
    private readonly string _connectionString;
    private readonly AuthenticationOptions _authOptions;

    public PostgresSessionRepository(string connectionString, IOptions<AuthenticationOptions> authOptions)
    {
        _connectionString = connectionString;
        _authOptions = authOptions.Value;
    }

    public async Task<MySession> AddAsync(MySession session)
    {
        const string sql = @"
            INSERT INTO sessions (user_id, type, id, created_at_utc, last_access_utc, timeout_seconds)
            VALUES (@user_id, @type, @id, @created_at_utc, @last_access_utc, @timeout_seconds)
            RETURNING id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        if (session.Type is MySession.SessionType.ADMIN)
            cmd.Parameters.AddWithValue("user_id", _authOptions.AdminId);
        else
            cmd.Parameters.AddWithValue("user_id", session.UserId);

        cmd.Parameters.AddWithValue("type", (int)session.Type);
        cmd.Parameters.AddWithValue("id", session.Id);
        cmd.Parameters.AddWithValue("created_at_utc", session.CreatedAtUtc);
        cmd.Parameters.AddWithValue("last_access_utc", session.LastAccessUtc);
        cmd.Parameters.AddWithValue("timeout_seconds", (int)session.Timeout.TotalSeconds);

        object? result = await cmd.ExecuteScalarAsync();

        if (result is not Guid g || g != session.Id)
            throw new InvalidOperationException("Failed to insert session");

        return session;
    }

    public async Task<MySession?> GetByIdAsync(Guid sessionId)
    {
        const string sql = @"
            SELECT user_id, type, id
            FROM sessions
            WHERE id = @id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("id", sessionId);

        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        int userId = reader.GetInt32(0);
        int typeInt = reader.GetInt32(1);
        sessionId = reader.GetGuid(2);

        var type = (MySession.SessionType)typeInt;

        var session = new MySession(type, userId, sessionId);

        return session;
    }

    public async Task UpdateAsync(MySession session)
    {
        const string sql = @"
            UPDATE sessions
            SET user_id = @user_id,
                type = @type,
                created_at_utc = @created,
                last_access_utc = @last_access,
                timeout_seconds = @timeout
            WHERE id = @id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("id", session.Id);

        if (session.Type is MySession.SessionType.ADMIN)
            cmd.Parameters.AddWithValue("user_id", _authOptions.AdminId);
        else
            cmd.Parameters.AddWithValue("user_id", session.UserId);

        cmd.Parameters.AddWithValue("type", (int)session.Type);
        cmd.Parameters.AddWithValue("created", session.CreatedAtUtc);
        cmd.Parameters.AddWithValue("last_access", session.LastAccessUtc);
        cmd.Parameters.AddWithValue("timeout", (int)session.Timeout.TotalSeconds);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task RemoveAsync(Guid sessionId)
    {
        const string sql = @"DELETE FROM sessions WHERE id = @id;";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", sessionId);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task RemoveExpiredAsync(DateTime nowUtc)
    {
        const string sql = @"
            DELETE FROM sessions
            WHERE last_access_utc + (timeout_seconds * INTERVAL '1 second') < @now;
        ";

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("now", nowUtc);

        await cmd.ExecuteNonQueryAsync();
    }
}