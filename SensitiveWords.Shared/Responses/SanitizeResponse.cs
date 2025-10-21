using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SensitiveWords.Shared.Responses
{
    public class SanitizeResponse
    {
        public string Original { get; set; } = string.Empty;
        public string Sanitized { get; set; } = string.Empty;
        public List<MatchInfoDto> Matches { get; set; } = new();
        
    }
    public class MatchInfoDto
    {
        public string Word { get; set; } = string.Empty;
        public int Start { get; set; }
        public int Length { get; set; }
    }
}
