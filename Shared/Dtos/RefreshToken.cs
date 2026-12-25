using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public required string TokenHash { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
    }

    public class RefreshTokenRequest
    {
        public  string RefreshToken { get; set; }
    }
}
