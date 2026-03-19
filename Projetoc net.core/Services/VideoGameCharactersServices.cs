using Projetoc_net.core.Models;

namespace Projetoc_net.core.Services
{
    public class VideoGameCharactersServices : IvideogamecharactersServices
    {

        static List<Character> Characters = new List<Character>
        {
            new Character { Id = 1, Name = "Mario", Game = "Super Mario Bros", Role = "Hero" },
            new Character { Id = 2, Name = "Link", Game = "The legends of Zelda", Role = "Hero" },
            new Character { Id = 3, Name = "Bowser", Game = "Super Mario Bros", Role = "Villan" },
            new Character { Id = 4, Name = "Zelda", Game = "The legends of Zelda", Role = "Hero" },
            new Character { Id = 5, Name = "Ganondorf", Game = "The legends of Zelda", Role = "Villan" },
            new Character { Id = 6, Name = "Samus Aran", Game = "Metroid", Role = "Hero" },
            new Character { Id = 7, Name = "Ridley", Game = "Metroid", Role = "Villan" },
            new Character { Id = 8, Name = "Pikachu", Game = "Pokemon", Role = "Hero" },
            new Character { Id = 9, Name = "Mewtwo", Game = "Pokemon", Role = "Villan" },
            new Character { Id = 10, Name = "Sonic the Hedgehog", Game = "Sonic the Hedgehog", Role = "Hero" },
            new Character { Id = 11, Name = "Dr. Eggman", Game = "Sonic the Hedgehog", Role = "Villan" }

        };
        public Task<Character> AddCharacterAsync(Character character)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteCharacterAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Character>> GetAllCharactersAsyc()
       => await Task.FromResult(Characters);

        public async Task<Character?> GetCharacterByIdAsync(int id)
        {
            var result = Characters.FirstOrDefault(c => c.Id == id);
            return await Task.FromResult (result);
        }

        public Task<bool> UpdateCharacterAsync(int id, Character character)
        {
            throw new NotImplementedException();
        }
    }
}
