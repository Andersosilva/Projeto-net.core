using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projetoc_net.core.Models;
using Projetoc_net.core.Services;

namespace Projetoc_net.core.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGamecharactersController(IvideogamecharactersServices services) : ControllerBase
    {



        [HttpGet]
        public async Task<ActionResult<List<Character>>> GetCharacters()
             => Ok(await services.GetAllCharactersAsyc());

        [HttpGet("{id}")]
        public async Task<ActionResult<Character>> GetCharacters(int id)
        {
            var character = await services.GetCharacterByIdAsync(id);
            return character is null ? NotFound("Caracter with the given Id was not found") : Ok(character);
           
        }

    }
}
