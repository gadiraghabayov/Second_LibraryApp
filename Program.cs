using LibraryApp.Domain;
using LibraryApp.Application;
using LibraryApp.Infrastructure;
using LibraryApp.Api.Hubs;
using LibraryApp.Api.Services;
using LibraryApp.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Primitives;
    
var builder = WebApplication.CreateBuilder(args);

// Слои
builder.Services.AddDomain(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// Caching (Redis)
builder.Services.AddStackExchangeRedisCache(options => {
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

builder.Services.AddControllers();

builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddSingleton<ICacheService, CacheService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                StringValues accessToken = context.Request.Query["access_token"];
                PathString path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                    context.Token = accessToken;

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfiles)));


builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("SignalRPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5059")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter 'Bearer' [space] and your token.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("SignalRPolicy");
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();










//using LibraryApp.Api.Hubs;
//using LibraryApp.Api.Services;
//using LibraryApp.Api.Services.Interfaces;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.Extensions.Primitives;
//using Microsoft.OpenApi;
//using Microsoft.OpenApi.Models;


//var builder = WebApplication.CreateBuilder(args);


///////////////////////////////////////////////////////////////////////////////

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("DefaultConnection")));

////////////////////////////////////////////////////////////////////////////////////

//// Caching ( Redis )  

//builder.Services.AddStackExchangeRedisCache(options => {
//    options.Configuration = builder.Configuration.GetConnectionString("Redis");
//});


//////////////////////////////////////////////////////////////////////////////////////////////////

//builder.Services.AddControllers(); 

/////////////////////////////////////////////////////////////////////////////////

//builder.Services.AddScoped<IBookRepository, BookRepository>();  // This DI 
//builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
//builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
//builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
//builder.Services.AddScoped<IBookCopyRepository, BookCopyRepository>();
//builder.Services.AddScoped<IUserRepository, UserRepository>();
//builder.Services.AddScoped<ILoanRepository, LoanRepository>();
//builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
//builder.Services.AddScoped<IFineRepository, FineRepository>();
//builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

//builder.Services.AddScoped<ILoanService, LoanService>();


//// DI for IDistributedCache  
//builder.Services.AddSingleton<ICacheService, CacheService>();

//////////////////////////

//builder.Services.AddScoped<ITokenService, TokenService>(); // JWT 

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,  
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
//            ValidAudience = builder.Configuration["JwtSettings:Audience"],
//            IssuerSigningKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))
//        };

//        // For OnCOnnected and OnDisconnected methods 
//        options.Events = new JwtBearerEvents
//        {
//            OnMessageReceived = context =>
//            {
//                StringValues accessToken = context.Request.Query["access_token"];
//                PathString path = context.HttpContext.Request.Path;

//                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
//                    context.Token = accessToken;

//                return Task.CompletedTask;
//            }
//        };
//    });


/////////////////////////////////////////////////////////////////////////////

//// Auto-Mapper DI

//builder.Services.AddAutoMapper(typeof(MappingProfiles));

////////////////////////////////////////////////////////////////////////////////////

//// WebSOcket -> SignalR ( settings )
//builder.Services.AddSignalR();

//// CORS для SignalR
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("SignalRPolicy", policy =>
//    {
//        policy.WithOrigins("http://localhost:5059")
//              .AllowAnyHeader()
//              .AllowAnyMethod()
//              .AllowCredentials();
//    });
//});

////////////////////////////////////////////////////////////////////////////////////////


//// Только эти два — убираем AddOpenApi()
//builder.Services.AddEndpointsApiExplorer();
////builder.Services.AddSwaggerGen();
//builder.Services.AddSwaggerGen(options =>
//{
//    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Name = "Authorization",
//        Description = "Enter 'Bearer' [space] and your token.",
//        In = ParameterLocation.Header,
//        Type = SecuritySchemeType.Http,
//        Scheme = "Bearer",
//        BearerFormat = "JWT"
//    });

//    options.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            Array.Empty<string>()
//        }
//    });
//});

//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    // Убираем app.MapOpenApi() — оставляем только Swagger
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

/////////////////////////////////////////////

//// WebSockets
//app.UseCors("SignalRPolicy"); // разрешение для SignalR подключения в Program.cs.
//app.UseStaticFiles(); // для нашей HTML страницы 

//app.UseHttpsRedirection();
//app.UseAuthentication(); // сначала аутентификация    // JWT
//app.UseAuthorization();  // затем авторизация         // JWT

////////////////////////////////////////////
//app.MapControllers();


//// SignalR endpoint
//app.MapHub<NotificationHub>("/hubs/notifications");


//app.Run(); 
