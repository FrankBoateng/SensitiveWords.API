using Microsoft.Extensions.Logging;
using SensitiveWords.API.Models;
using SensitiveWords.API.Repositories;
using SensitiveWords.Shared;
using SensitiveWords.Shared.Models;
using SensitiveWords.Shared.Requests;
using SensitiveWords.Shared.Responses;
using System.Text;
using System.Text.RegularExpressions;

namespace SensitiveWords.API.Services
{
    public class SensitiveWordService : ISensitiveWordService
    {        
        private readonly ISensitiveWordRepository _repo;
        private readonly ILogger<SensitiveWordService> _logger;
        private volatile Regex? _compiledRegex; // current compiled regex for active words
        private volatile List<string> _enabledWords = new();

        public SensitiveWordService(ISensitiveWordRepository repo, ILogger<SensitiveWordService> logger)
        {
            _repo = repo;
            _logger = logger;
            Task.Run(() => ReloadAsync()).Wait(); // load cache on startup
        }

        // Reload enabled words and recompile the regex
        public async Task ReloadAsync()
        {
            var words = await _repo.GetActiveWordsAsync();
            _enabledWords = words.Select(w => w.Word).ToList();

            if (!_enabledWords.Any())
            {
                _compiledRegex = null;
                return;
            }

            var escaped = _enabledWords
                .OrderByDescending(s => s.Length)
                .Select(s => Regex.Escape(s))
                .ToArray();

            var pattern = "\\b(?:" + string.Join("|", escaped) + ")\\b";

            _compiledRegex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        // Convert entity to dto
        private SensitiveWordDto ToDto(SensitiveWord s) => new()
        {
            Id = s.Id,
            Word = s.Word,
            IsActive = s.IsActive
        };

        public async Task<IEnumerable<SensitiveWordDto>> GetAllWordsAsync()
        {
            var words = await _repo.GetAllAsync();
            return words.Select(ToDto).ToList();
        }

        public async Task<SensitiveWordDto?> GetWordByIdAsync(int id)
        {
            var word = await _repo.GetByIdAsync(id);
            return word == null ? null : ToDto(word);
        }

        public async Task<SanitizeResponse> SanitizeWordAsync(SanitizeRequest request)
        {
            var response = new SanitizeResponse 
            { 
                Original = request.Message, 
                Sanitized = request.Message 
            };

            if (string.IsNullOrWhiteSpace(request.Message) || _compiledRegex == null)
                return response;

            var matches = _compiledRegex.Matches(request.Message)
                                      .Cast<Match>()
                                      .Select(m => new MatchInfoDto { Word = m.Value, Start = m.Index, Length = m.Length })
                                      .ToList();

            if (!matches.Any())
                return response;

            // Replace matches with stars. Replace from end to start
            var sb = new StringBuilder(request.Message);
            foreach (var m in matches.OrderByDescending(x => x.Start))
            {
                var stars = new string('*', m.Length);
                sb.Remove(m.Start, m.Length).Insert(m.Start, stars);
            }

            response.Sanitized = sb.ToString();
            response.Matches = matches;
            return response;
        }

        public async Task<SensitiveWordDto> CreateWordAsync(SensitiveWordDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Word))
                throw new ArgumentException("Word cannot be empty");

            if (await _repo.WordExistsAsync(request.Word))
                throw new InvalidOperationException($"Word '{request.Word}' already exists");

            var wordEntity = new SensitiveWord
            {
                Word = request.Word.Trim(),
                IsActive = request.IsActive,
                DateCreated = DateTime.UtcNow,
                DateModified = DateTime.UtcNow
            };
                        
            var createdWord = await _repo.CreateAsync(wordEntity);
            await ReloadAsync(); // refresh cache
            return ToDto(createdWord);
        }

        public async Task UpdateWordAsync(int id, SensitiveWordDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Word))
                throw new ArgumentException("Word cannot be empty");

            if (await _repo.WordExistsAsync(request.Word, id))
                throw new InvalidOperationException($"Word '{request.Word}' already exists");

            var existingWord = await _repo.GetByIdAsync(id);
            if (existingWord == null) throw new KeyNotFoundException("Word not found");

            existingWord.Word = request.Word.Trim();
            existingWord.IsActive = request.IsActive;
            existingWord.DateModified = DateTime.UtcNow;

            await _repo.UpdateAsync(existingWord);
            await ReloadAsync();
        }

        public async Task DeleteWordAsync(int id)
        {
            await _repo.DeleteAsync(id);
            await ReloadAsync();
        }
    }
}
