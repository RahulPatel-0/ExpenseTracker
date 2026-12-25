using Shared.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos
{
    public class UserResponse:ErrorResponse
    {
        public long? Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }

    }
}
