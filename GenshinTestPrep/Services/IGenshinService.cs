using GenshinTestPrep.DTOs;

namespace GenshinTestPrep.Service;

public interface IGenshinService
{
    Task<IEnumerable<CharacterListDto>> GetCharactersAsync(string? status, string? playerName);

    Task<CharacterDetailsDto?> GetCharacterInfoAsync(int idCharacter);
    
    Task<int> AddCharacterAsync(CreateCharacterRequestDto request);
    
    Task<bool>  UpdateCharacterAsync(int idCharacter, UpdateCharacterRequestDto request);
    
    Task<bool> DeleteCharacterAsync(int idCharacter);
    
}