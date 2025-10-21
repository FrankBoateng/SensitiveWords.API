using SensitiveWords.API.Models;

namespace SensitiveWords.API.Repositories
{
    public interface ISensitiveWordRepository
    {
        Task<IEnumerable<SensitiveWord>> GetAllAsync();
        Task<SensitiveWord?> GetByIdAsync(int id);
        Task<SensitiveWord> CreateAsync(SensitiveWord word);
        Task<SensitiveWord?> UpdateAsync(SensitiveWord word);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<SensitiveWord>> GetActiveWordsAsync();
        Task<bool> WordExistsAsync(string word, int? excludeId = null);
    }
}
