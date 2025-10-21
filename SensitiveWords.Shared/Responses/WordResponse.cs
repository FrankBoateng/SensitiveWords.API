using SensitiveWords.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SensitiveWords.Shared.Responses
{
    public class WordResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public SensitiveWordDto? Data { get; set; }
    }
}
