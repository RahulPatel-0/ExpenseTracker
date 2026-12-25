using Shared.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos
{
    public class LoginResponse 
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime AccessTokenExpiration { get; set; }
        public UserResponse User { get; set; }
    }
}
