using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using API.Data;
using API.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ESawabContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ESawabContext") ?? throw new InvalidOperationException("Connection string 'ESawabContext' not found.")));

// Add services to the container.
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseService<>));
builder.Services.AddScoped<IAppUsersRepo, AppUsersService>();
builder.Services.AddScoped<ISawabRequestRepository, SawabRequetService>();
builder.Services.AddScoped<IEsawabDetailsRepository, EsawabDetailService>();
builder.Services.AddScoped<IEssaleSawabRepository, EssaleSawabService>();
builder.Services.AddScoped<IDuaRepository, DuaService>();
builder.Services.AddScoped<IUserTaskRepository, UserTaskService>();
builder.Services.AddScoped<ILawahikeenRepository, LawahikeenService>();
builder.Services.AddScoped<IEsawabCategoryRepository, EsawabCategoryService>();
builder.Services.AddScoped<IEsawabSubCategoryRepository, EsawabSubCategoryService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
