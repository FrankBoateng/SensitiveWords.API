

using SensitiveWords.Shared.Models;
using SensitiveWords.Shared.Requests;
using SensitiveWords.Shared.Responses;

namespace SensitiveWords.Blazor.Services
{
    public interface ISensitiveWordsApiService
    {
        Task<List<SensitiveWordDto>> GetWordsAsync();
        Task<WordResponse?> GetWordAsync(int id);
        Task<WordResponse> CreateWordAsync(CreateRequest request);
        Task<WordResponse> UpdateWordAsync(UpdateRequest request);
        Task<bool> DeleteWordAsync(int id);

        // Business Logic
        Task<SanitizeResponse> SanitizeTextAsync(SanitizeRequest request);
    }
}
