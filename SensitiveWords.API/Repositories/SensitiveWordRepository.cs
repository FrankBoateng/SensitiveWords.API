using Microsoft.EntityFrameworkCore;
using SensitiveWords.API.Data;
using SensitiveWords.API.Models;

namespace SensitiveWords.API.Repositories
{
    public class SensitiveWordRepository : ISensitiveWordRepository
    {
        private readonly AppDbContext _db;

        public SensitiveWordRepository(AppDbContext db) 
        { 
            _db = db;
        }

        public async Task<IEnumerable<SensitiveWord>> GetAllAsync()
        {
            return await _db.SensitiveWords
                .OrderBy(w => w.Word)
                .ToListAsync();
        }

        public async Task<SensitiveWord?> GetByIdAsync(int id)
        {
            return await _db.SensitiveWords.FindAsync(id);
        }

        public async Task<SensitiveWord> CreateAsync(SensitiveWord word)
        {
            _db.SensitiveWords.Add(word);
            await _db.SaveChangesAsync();
            return word;
        }

        public async Task<SensitiveWord?> UpdateAsync(SensitiveWord word)
        {
            var existingWord = await _db.SensitiveWords.FindAsync(word.Id);
            if (existingWord == null) return null;

            existingWord.Word = word.Word;
            existingWord.IsActive = word.IsActive;
            existingWord.DateModified = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return existingWord;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var word = await _db.SensitiveWords.FindAsync(id);
            if (word == null) return false;

            _db.SensitiveWords.Remove(word);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> WordExistsAsync(string word, int? excludeId = null)
        {
            return await _db.SensitiveWords
                .AnyAsync(w => w.Word.ToLower() == word.ToLower() &&
                              (!excludeId.HasValue || w.Id != excludeId.Value));
        }

        public async Task<IEnumerable<SensitiveWord>> GetActiveWordsAsync()
        {
            return await _db.SensitiveWords.Where(w => w.IsActive).ToListAsync();
        }
    }
}
