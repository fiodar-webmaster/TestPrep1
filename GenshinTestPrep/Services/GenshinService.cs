using GenshinTestPrep.DTOs;
using Microsoft.Data.SqlClient;

namespace GenshinTestPrep.Service;

public class GenshinService: IGenshinService
{
    public readonly string _connectionString;
    
    public GenshinService (IConfiguration configuration)
    {
        _connectionString =  configuration.GetConnectionString("DefaultConnection") ??
                             throw new InvalidOperationException("Connection string not found.");
    }
    
    
    public async Task<IEnumerable<CharacterListDto>> GetCharactersAsync(string? status, string? playerName)
    {
        var result = new List<CharacterListDto>();
        const string sql = @"
            SELECT c.IdCharacter, c.Name, c.AcquiredDate, c.Status, p.Username, p.UID
            FROM Characters c
            JOIN Players p on p.IdPlayer = c.IdPlayer
            WHERE ( @status IS NULL OR c.Status = @status )
            AND ( @playerName IS NULL OR p.Username = @playerName );
";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        
        command.Parameters.AddWithValue("@status", status ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@playerName", playerName ?? (object)DBNull.Value);

        await connection.OpenAsync();
        await using var reader =  await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new CharacterListDto
            {
                IdCharacter = reader.GetInt32(reader.GetOrdinal("IdCharacter")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                AcquiredDate = reader.GetDateTime(reader.GetOrdinal("AcquiredDate")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                PlayerUsername =  reader.GetString(reader.GetOrdinal("Username")),
                PlayerUID = reader.GetString(reader.GetOrdinal("UID"))
            });
        }
        
        return result;
        
    }

    public async Task<CharacterDetailsDto?> GetCharacterInfoAsync(int idCharacter)
    {
        const string sql = @"
            SELECT 
                p.Email, 
                p.UID,
                c.Name,
                c.IdCharacter, 
                w.IdWeapon, 
                w.Name as WeaponName, 
                w.BaseAtk, 
                w.Name, 
                c.AcquiredDate, 
                c.Status, 
                c.BuildNotes, 
                c.CreatedAt
            FROM Characters c
            JOIN Players p ON c.IdPlayer = p.IdPlayer
            JOIN Weapons w ON c.IdWeapon = w.IdWeapon
            WHERE c.IdCharacter = @idCharacter;
";
        
        await using var connection = new SqlConnection(_connectionString);
        await using var command =  new SqlCommand(sql, connection);
        
        command.Parameters.AddWithValue("@idCharacter", idCharacter);
        
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        
         CharacterDetailsDto result = null;
        
        if (await reader.ReadAsync())
        {
            result = new CharacterDetailsDto()
            {
                PlayerEmail = reader.GetString(reader.GetOrdinal("Email")),
                PlayerUid = reader.GetString(reader.GetOrdinal("UID")),
                IdCharacter = reader.GetInt32(reader.GetOrdinal("IdCharacter")),
                IdWeapon = reader.GetInt32(reader.GetOrdinal("IdWeapon")),
                WeaponName = reader.GetString(reader.GetOrdinal("WeaponName")),
                WeaponBaseAtk = reader.GetInt32(reader.GetOrdinal("BaseAtk")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                AcquiredAt = reader.GetDateTime(reader.GetOrdinal("AcquiredDate")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                BuildingNotes = !reader.IsDBNull(reader.GetOrdinal("BuildNotes")) ?
                    reader.GetString(reader.GetOrdinal("BuildNotes")) : string.Empty,
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            };
        }
        return result;
    }

    public async Task<int> AddCharacterAsync(CreateCharacterRequestDto request)
    {
        const string updateSql = @"
            INSERT  INTO Characters (IdPlayer, IdWeapon, Name, AcquiredDate, Status, BuildNotes, CreatedAt) 
            OUTPUT  INSERTED.IdCharacter
            VALUES(@IdPlayer, @IdWeapon, @Name, @AcquiredDate, @Status, @BuildNotes, @CreatedAt);
           
";
        
        
        await using var connection = new SqlConnection(_connectionString);
        await using  var command = new SqlCommand(updateSql, connection);
        
        command.Parameters.AddWithValue("@IdPlayer", request.IdPlayer);
        command.Parameters.AddWithValue("@IdWeapon", request.IdWeapon);
        command.Parameters.AddWithValue("@Name", request.Name ?? string.Empty);
        command.Parameters.AddWithValue("@AcquiredDate", request.AcquiredDate);
        command.Parameters.AddWithValue("@Status", request.Status);
        command.Parameters.AddWithValue("@BuildNotes", request.BuildNotes ?? string.Empty);
        command.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
    
        await connection.OpenAsync();
        var newId = await command.ExecuteScalarAsync();

        return Convert.ToInt32(newId);
        
    }

    public async Task<bool> UpdateCharacterAsync(int idCharacter, UpdateCharacterRequestDto request)
    {
        const string updateSql = @"
            UPDATE  Characters
            SET IdPlayer = @IdPlayer,
                IdWeapon = @IdWeapon,
                Name = @Name,
                AcquiredDate = @AcquiredDate,
                Status = @Status,
                BuildNotes = @BuildNotes
            WHERE IdCharacter = @IdCharacter;
";
        
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(updateSql, connection);
        
        command.Parameters.AddWithValue("@IdCharacter", idCharacter);
        command.Parameters.AddWithValue("@IdPlayer", request.IdPlayer);
        command.Parameters.AddWithValue("@IdWeapon", request.IdWeapon);
        command.Parameters.AddWithValue("@Name", request.Name ?? string.Empty);
        command.Parameters.AddWithValue("@AcquiredDate", request.AcquiredDate);
        command.Parameters.AddWithValue("@Status", request.Status ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@BuildNotes", request.BuildNotes ?? string.Empty);
        
        await connection.OpenAsync();
        var result = await command.ExecuteNonQueryAsync();
        return result == 1;

    }

    public async Task<bool> DeleteCharacterAsync(int idCharacter)
    {
        const string deleteSql = @"
            DELETE FROM Characters WHERE IdCharacter = @IdCharacter; 
";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(deleteSql, connection);

        command.Parameters.AddWithValue("@IdCharacter", idCharacter);

        await connection.OpenAsync();
        
        var result = await command.ExecuteNonQueryAsync();
        return result == 1;
        
    }
}