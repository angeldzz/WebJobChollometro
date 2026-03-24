// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebJobChollometro.Data;
using WebJobChollometro.Repositories;

//Console.WriteLine("Hello, World!");
string connectionString = "Data Source=sqlangel.database.windows.net;Initial Catalog=AZURETAJAMAR;Persist Security Info=True;User ID=*****;Password=********; Trust Server Certificate=True";
//Console.WriteLine("Bienvenido a nuestros Chollos");
//Necesitamos la inyeccion de dependencias
var provider = new ServiceCollection()
    .AddTransient<RepositoryChollometro>()
    .AddDbContext<ChollometroContext>(options => options.UseSqlServer(connectionString))
    .BuildServiceProvider();
//Recuperamos el repositoriy para la inyeccion
RepositoryChollometro repo = provider.GetService<RepositoryChollometro>();

//Console.WriteLine("Pulse Enter para comenzar...");
//Console.ReadLine();
await repo.PopulateChollosAzureAsync();
//Console.WriteLine("Proceso Completado correctamente");