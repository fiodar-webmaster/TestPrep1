namespace GenshinTestPrep.DTOs;

public class UpdateCharacterRequestDto
{
    public int IdPlayer { get; set; }
    public int IdWeapon { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime AcquiredDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string BuildNotes { get; set; } = string.Empty;
}