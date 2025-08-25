namespace Loja.Politicas;

public static class AdminPolice
{
    public static void AddAdminPolice(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("RequireAdminClaim", policy => policy.RequireClaim("Cargo", "Administrador"));
        });
    }
}
