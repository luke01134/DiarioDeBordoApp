using System;
using System.Collections.Generic;
using System.Text;
using DiarioDeBordoApp.Cadastros;
using DiarioDeBordoDomain;
using DiarioDeBordoRepository.Base;
using DiarioDeBordoRepository.Context;
using DiarioDeBordoService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DiarioDeBordoApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection? Services;
        public static ServiceProvider? ServiceProvider;

        public static void ConfigureServices()
        {
            Services = new ServiceCollection();

            var connectionString = "Host=localhost;Port=5432;Database=diario_bordo_ef;Username=postgres;Password=ifsp";

            Services.AddDbContext<MyDBContext>(options =>
            {
                options.UseNpgsql(connectionString);
            });

            // Repositorios
            Services.AddScoped<IBaseRepository<Motocicleta>, BaseRepository<Motocicleta>>();
            Services.AddScoped<IBaseRepository<Fornecedor>, BaseRepository<Fornecedor>>();
            Services.AddScoped<IBaseRepository<Manutencao>, BaseRepository<Manutencao>>();
            Services.AddScoped<IBaseRepository<Customizacao>, BaseRepository<Customizacao>>();

            // Serviços
            Services.AddScoped<IBaseService<Motocicleta>, BaseService<Motocicleta>>();
            Services.AddScoped<IBaseService<Fornecedor>, BaseService<Fornecedor>>();
            Services.AddScoped<IBaseService<Manutencao>, BaseService<Manutencao>>();
            Services.AddScoped<IBaseService<Customizacao>, BaseService<Customizacao>>();

            // Formularios
            Services.AddTransient<FormPrincipal>();
            Services.AddTransient<CadastroMotocicleta>();
            Services.AddTransient<CadastroFornecedor>();
            Services.AddTransient<CadastroManutencao>();
            Services.AddTransient<CadastroCustomizacao>();//instancia nova toda vez que uma janela for aberta
            ServiceProvider = Services.BuildServiceProvider();//junta as configuracoes e cria o provedor de servicos
        }
    }
}