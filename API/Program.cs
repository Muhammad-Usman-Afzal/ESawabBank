using API.Services;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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
builder.Services.AddScoped<ICountriesRepo, CountriesService>();
builder.Services.AddScoped<ICitiesRepo, CitiesService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region Jwt Authentication Config

// JWT Configuration
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"]
    };
});

#endregion

#region Swagger Config

var bearerTokenScheme = new OpenApiSecurityScheme
{
    Reference = new OpenApiReference
    {
        Type = ReferenceType.SecurityScheme,
        Id = "Bearer"
    },
    In = ParameterLocation.Header
};
var bearerTokenSecurity = new OpenApiSecurityRequirement
                         {
                            { bearerTokenScheme,new List<string>()}
                         };
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Trade Management System", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(bearerTokenSecurity);
});

#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}
    app.UseSwagger();
    app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
