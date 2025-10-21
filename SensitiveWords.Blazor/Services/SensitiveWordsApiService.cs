using SensitiveWords.Shared;
using SensitiveWords.Shared.Models;
using SensitiveWords.Shared.Requests;
using SensitiveWords.Shared.Responses;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace SensitiveWords.Blazor.Services
{
    public class SensitiveWordsApiService : ISensitiveWordsApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SensitiveWordsApiService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public SensitiveWordsApiService(HttpClient httpClient, ILogger<SensitiveWordsApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<SensitiveWordDto>> GetWordsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("sensitivewords");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("API returned {StatusCode} when fetching words", response.StatusCode);
                    return new List<SensitiveWordDto>();
                }

                var content = await response.Content.ReadAsStringAsync();

                try
                {
                    var words = JsonSerializer.Deserialize<List<SensitiveWordDto>>(content, _jsonOptions);
                    return words ?? new List<SensitiveWordDto>();
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to deserialize words response: {Content}", content);
                    return new List<SensitiveWordDto>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching words from API");
                return new List<SensitiveWordDto>();
            }
        }

        public async Task<WordResponse?> GetWordAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"sensitivewords/{id}");

                if (!response.IsSuccessStatusCode)
                    return null;

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<WordResponse>(content, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching word with ID {WordId}", id);
                return null;
            }
        }

        public async Task<WordResponse> CreateWordAsync(CreateRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("sensitivewords", request, _jsonOptions);

                _logger.LogInformation("Create response - Status: {StatusCode}", response.StatusCode);

                if (response.IsSuccessStatusCode)
                {
                    return new WordResponse
                    {
                        Success = true,
                        Message = "Word created successfully"
                    };
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    return new WordResponse { Success = false, Message = "Word already exists" };
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    return new WordResponse { Success = false, Message = "Invalid request data" };
                }
                else
                {
                    return new WordResponse { Success = false, Message = $"Error: {response.StatusCode}" };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating word: {Word}", request.Word);
                return new WordResponse { Success = false, Message = ex.Message };
            }
        }

        public async Task<WordResponse> UpdateWordAsync(UpdateRequest request)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"sensitivewords/{request.Id}", request, _jsonOptions);

                _logger.LogInformation("Update response - Status: {StatusCode}", response.StatusCode);

                if (response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NoContent ||
                        response.Content.Headers.ContentLength == 0)
                    {
                        return new WordResponse
                        {
                            Success = true,
                            Message = "Word updated successfully"
                        };
                    }

                    // If there is content, try to parse it
                    var content = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(content))
                    {
                        try
                        {
                            var wordResponse = JsonSerializer.Deserialize<WordResponse>(content, _jsonOptions);
                            if (wordResponse != null)
                            {
                                return wordResponse;
                            }
                        }
                        catch (JsonException)
                        {
                            // If WordResponse fails, try to parse as SensitiveWordDto
                            try
                            {
                                var wordDto = JsonSerializer.Deserialize<SensitiveWordDto>(content, _jsonOptions);
                                if (wordDto != null)
                                {
                                    return new WordResponse
                                    {
                                        Success = true,
                                        Message = "Word updated successfully",
                                        Data = wordDto
                                    };
                                }
                            }
                            catch (JsonException ex)
                            {
                                _logger.LogError(ex, "Failed to deserialize update response: {Content}", content);
                            }
                        }
                    }

                    // If we get here but response is successful, return generic success
                    return new WordResponse
                    {
                        Success = true,
                        Message = "Word updated successfully"
                    };
                }
                else
                {
                    // Handle error responses
                    var errorContent = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    {
                        return new WordResponse { Success = false, Message = "Word already exists" };
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return new WordResponse { Success = false, Message = "Word not found" };
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        return new WordResponse { Success = false, Message = "Invalid request data" };
                    }
                    else
                    {
                        return new WordResponse { Success = false, Message = $"Error: {response.StatusCode}" };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating word with ID {WordId}", request.Id);
                return new WordResponse { Success = false, Message = ex.Message };
            }
        }

        public async Task<bool> DeleteWordAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"sensitivewords/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting word with ID {WordId}", id);
                return false;
            }
        }

        public async Task<SanitizeResponse> SanitizeTextAsync(SanitizeRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("sensitivewords/sanitize", request, _jsonOptions);

                _logger.LogInformation("Sanitize API called - Status: {StatusCode}", response.StatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Sanitize API returned {StatusCode}", response.StatusCode);
                    return new SanitizeResponse
                    {
                        Original = request.Message,
                        Sanitized = request.Message,
                        Matches = new List<MatchInfoDto>()
                    };
                }

                var content = await response.Content.ReadAsStringAsync();

                try
                {
                    return JsonSerializer.Deserialize<SanitizeResponse>(content, _jsonOptions)
                        ?? new SanitizeResponse { Original = request.Message, Sanitized = request.Message };
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to deserialize sanitize response: {Content}", content);
                    return new SanitizeResponse
                    {
                        Original = request.Message,
                        Sanitized = request.Message,
                        Matches = new List<MatchInfoDto>()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sanitizing text");
                return new SanitizeResponse
                {
                    Original = request.Message,
                    Sanitized = request.Message,
                    Matches = new List<MatchInfoDto>()
                };
            }
        }
    }
}
