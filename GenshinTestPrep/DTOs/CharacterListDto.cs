namespace GenshinTestPrep.DTOs;

public class CharacterListDto
{
    public int IdCharacter { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime AcquiredDate { get; set; }
    public string Status { get; set; } = string.Empty;
    
    public string PlayerUsername { get; set; } = string.Empty;
    public string PlayerUID { get; set; } = string.Empty;
}