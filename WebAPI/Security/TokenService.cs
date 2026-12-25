using System.Security.Claims;
using System.Security.Cryptography;
using Core.Entities.Concrete;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Security
{
    public record AccessToken(string Token, DateTime Expiration);

    public class TokenService
    {
        private const int MinimumKeyLength = 32;
        private static readonly TimeSpan Lifetime = TimeSpan.FromHours(1);
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration configuration, IHostEnvironment environment)
        {
            var secret = configuration["TokenOptions:SecurityKey"];
            if (!string.IsNullOrEmpty(secret) && secret.Length < MinimumKeyLength)
                throw new InvalidOperationException($"TokenOptions:SecurityKey needs at least {MinimumKeyLength} characters.");
            if (string.IsNullOrEmpty(secret) && !environment.IsDevelopment())
                throw new InvalidOperationException("Set TokenOptions:SecurityKey before running outside Development.");

            // Geliştirme ortamında anahtar verilmediyse her açılışta yenisi üretilir
            _key = new SymmetricSecurityKey(string.IsNullOrEmpty(secret)
                ? RandomNumberGenerator.GetBytes(64)
                : System.Text.Encoding.UTF8.GetBytes(secret));
        }

        public TokenValidationParameters ValidationParameters => new()
        {
            ValidIssuer = "VoteWare",
            ValidAudience = "VoteWare",
            IssuerSigningKey = _key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        public AccessToken Create(User user, IEnumerable<OperationClaim> claims)
        {
            var expiration = DateTime.UtcNow.Add(Lifetime);
            var identity = new ClaimsIdentity(claims.Select(c => new Claim(ClaimTypes.Role, c.Name))
                .Append(new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString())));

            var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = "VoteWare",
                Audience = "VoteWare",
                Subject = identity,
                Expires = expiration,
                SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256)
            });
            return new AccessToken(token, expiration);
        }
    }
}
