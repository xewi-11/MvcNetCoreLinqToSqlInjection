using MvcNetCoreLinqToSqlInjection.Models;
using MvcNetCoreLinqToSqlInjection.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//Nota,los repos suelen ir como Transient,
//ya que cada vez que se llama a un metodo del repo se crea una nueva instancia,por lo tanto no se guardan los datos de un metodo a otro
//builder.Services.AddTransient<IRepositoryDoctores, RepositoryDoctoresSqlServer>();
builder.Services.AddTransient<IRepositoryDoctores, RepositoryDoctoresOracle>();

Coche car = new Coche();
car.Marca = "Cochecitoo";
car.Modelo = "Normal";
car.Velocidad = 0;
car.VelocidadMaxima = 120;
car.Imagen = "descarga.jfif";
builder.Services.AddSingleton<ICoche, Coche>(x => car);

//Resolvemos el servivico coche para la inyecion

//builder.Services.AddTransient<Coche>(); ---> ADDTransient devuelve siempre un objeto nuevo,por lo tanto a la ghora de acelerar y frenar soo realiza la opcion la primera vez
//builder.Services.AddSingleton<Deportivo>();
//builder.Services.AddSingleton<ICoche, Deportivo>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
