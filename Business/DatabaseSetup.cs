using Business.Abstract;
using DataAccess.Concrete.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Business
{
    /// <summary>WebAPI ve MvcUI açılırken aynı hazırlığı yapar.</summary>
    public static class DatabaseSetup
    {
        private const int MinimumPasswordLength = 10;

        public static void Prepare(IServiceProvider services, IConfiguration configuration, ILogger logger, bool isDevelopment)
        {
            using var scope = services.CreateScope();

            // Geliştirme ortamında veritabanını kurar ve örnek kayıtları ekler
            if (isDevelopment)
            {
                var context = scope.ServiceProvider.GetRequiredService<VoteWareContext>();
                context.Database.Migrate();
                SampleData.Seed(context);
            }

            // Yönetici hesabı koddan değil, ayarlardan (user secrets veya ortam değişkeni) gelir
            var email = configuration["AdminAccount:Email"];
            var password = configuration["AdminAccount:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

            if (password.Length < MinimumPasswordLength)
                logger.LogWarning("The admin account was not created: the password needs at least {Length} characters.", MinimumPasswordLength);
            else if (scope.ServiceProvider.GetRequiredService<IAuthService>().EnsureAdmin(email, password))
                logger.LogInformation("The admin account has been created.");
        }
    }
}
