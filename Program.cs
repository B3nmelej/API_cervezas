
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Regular_Api.AutoMappers;
using Regular_Api.Dto;
using Regular_Api.Models;
using Regular_Api.Repository;
using Regular_Api.Services;
using Regular_Api.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
/* builder.Services.AddSingleton<IPeopleService, PeopleService>(); */
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddKeyedScoped<IDBCommonService<BeerDto, BeerInsertDto, BeerUpdateDto>, DBBeerService>("KeyBeerService");
//Inyectando El repositorio
builder.Services.AddScoped<IRepository<Beer>, BeerRepository>();
/* builder.Services.AddKeyedSingleton<IRandom, DarRandom>("keySingleton");
builder.Services.AddKeyedScoped<IRandom, DarRandom>("keyScoped");
builder.Services.AddKeyedTransient<IRandom, DarRandom>("keyTransient"); */

//creando un Objeto Http
builder.Services.AddHttpClient<IPostService, PostService>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["BaseUrlPosts"]);
});

//Inyectando coneccion DB
builder.Services.AddDbContext<StoreContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("StoreConnection"));
});
// Agregando Validadores
builder.Services.AddScoped<IValidator<BeerInsertDto>, InsertValidator >();
builder.Services.AddScoped<IValidator<BeerUpdateDto>, UpdateBeerValidator>();

//Mappers
builder.Services.AddAutoMapper(typeof(MappingProfile));
//Agregando controlador
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
