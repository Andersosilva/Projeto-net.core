using Projetoc_net.core.Models;

namespace Projetoc_net.core.Services
{
    public interface IvideogamecharactersServices
    {
        Task<List<Character>> GetAllCharactersAsyc();

        Task<Character?> GetCharacterByIdAsync(int id);

        Task<Character> AddCharacterAsync(Character character);

        Task <bool> UpdateCharacterAsync(int id , Character character);
        Task<bool> DeleteCharacterAsync(int id);

    }
}
