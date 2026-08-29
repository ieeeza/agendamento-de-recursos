using Hangfire.Dashboard;

namespace authAPI.Hangfire.Services
{
    public class HangfireAuthService
    {
        public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
        {
            public bool Authorize(DashboardContext context)
            {
                var httpContext = context.GetHttpContext();
                // Em desenvolvimento, permite acesso livre ao dashboard
                // Em produção, este filtro deve ser restrito (ex: via claims/roles)
                return httpContext.RequestServices
                    .GetRequiredService<IWebHostEnvironment>()
                    .IsDevelopment();
            }
        }
    }
}
