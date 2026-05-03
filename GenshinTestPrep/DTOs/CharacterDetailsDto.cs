namespace GenshinTestPrep.DTOs;

public class CharacterDetailsDto
{
    public string PlayerEmail { get; set; } = string.Empty;
    public string PlayerUid { get; set; } = string.Empty;
    public int IdCharacter  { get; set; }
    public int IdWeapon { get; set; }
    public string WeaponName { get; set; } = string.Empty;
    public int WeaponBaseAtk  { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime AcquiredAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string BuildingNotes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}