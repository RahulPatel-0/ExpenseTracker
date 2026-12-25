using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Settings
{
    public class JwtSettings
    {
        public string Issuer { get; set; } 
        public string Audience { get; set; }
        public string SecretKey { get; set; }
        public int AccessTokenExpirationMinutes { get; set; } = 15;
        public int RefreshTokenExpirationDays { get; set; } = 7;
    }
}
