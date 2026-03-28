using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyRecipeBook.Application.Services.Criptografia;
using MyRecipeBook.Application.UseCases.User.Registrar;

namespace MyRecipeBook.Application
{
    public static class DependenceInjectionExtention
    {
        public static void AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            AddUseCases(services);
            AddPasswordEncripter(services, configuration);
        }

        public static void AddUseCases(IServiceCollection services)
        {
            services.AddScoped<IRegisterUseCase, RegisterUserUseCase>();
        }

        public static void AddPasswordEncripter(IServiceCollection services, IConfiguration configuration)
        {
            var additionalKey = configuration.GetSection("Settings:AdditionalKey").Value;

            services.AddScoped(optoins => new PasswordEncripter(additionalKey!));
        }
    }
}
