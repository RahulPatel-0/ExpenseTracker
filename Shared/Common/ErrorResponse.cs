using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Common
{
    public class ErrorResponse
    {
        public int? StatusCode { get; set; }
        public string? Message { get; set; }
        public string? UserMessage { get; set; }
    }
}
