using SensitiveWords.Shared.Models;
using SensitiveWords.Shared.Requests;
using SensitiveWords.Shared.Responses;

namespace SensitiveWords.API.Services
{
    public interface ISensitiveWordService
    {
        Task<IEnumerable<SensitiveWordDto>> GetAllWordsAsync();
        Task<SensitiveWordDto?> GetWordByIdAsync(int id);
        Task<SanitizeResponse> SanitizeWordAsync(SanitizeRequest request);
        Task<SensitiveWordDto> CreateWordAsync(SensitiveWordDto request);
        Task UpdateWordAsync(int id, SensitiveWordDto request); 
        Task DeleteWordAsync(int id);
        Task ReloadAsync(); // reload internal cache (if implemented)
    }
}
