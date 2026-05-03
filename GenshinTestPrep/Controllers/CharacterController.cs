using GenshinTestPrep.DTOs;
using Microsoft.AspNetCore.Mvc;
using GenshinTestPrep.Service;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GenshinTestPrep.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CharacterController : ControllerBase
{
    private readonly IGenshinService _service;


    public CharacterController(IGenshinService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetCharacters(string? status, string? playerName)
    {
        var characters = await _service.GetCharactersAsync(status, playerName);
        return Ok(characters);
    }

    [HttpGet("{idCharacter}")]
    public async Task<IActionResult> GetCharacterAsync(int idCharacter)
    {
        var character = await _service.GetCharacterInfoAsync(idCharacter);
        if (character == null)
        {
            return NotFound(new ErrorResponseDto());
        }
        return Ok(character);
    }

    [HttpPost]
    public async Task<IActionResult> AddCharacter(CreateCharacterRequestDto request)
    {
        var newId = await _service.AddCharacterAsync(request);
        return CreatedAtAction(nameof(GetCharacterAsync), new { idCharacter = newId }, new { Id = newId });
    }

    [HttpPut("{idCharacter}")]
    public async Task<IActionResult> UpdateCharacter(int idCharacter, UpdateCharacterRequestDto request)
    {
        var success = await _service.UpdateCharacterAsync(idCharacter, request);
        if (!success)
        {
            return NotFound(new ErrorResponseDto());
        }

        return Ok();
    }

    [HttpDelete("{idCharacter}")]
    public async Task<IActionResult> DeleteCharacter(int idCharacter)
    {
        var success = await _service.DeleteCharacterAsync(idCharacter);
        if (!success)
        {
            return NotFound(new ErrorResponseDto());
        }

        return NoContent();
    }
    
    
}