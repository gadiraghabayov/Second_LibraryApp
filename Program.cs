using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);


/////////////////////////////////////////////////////////////////////////////

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

//////////////////////////////////////////////////////////////////////////////////
///

builder.Services.AddControllers(); 

///////////////////////////////////////////////////////////////////////////////

builder.Services.AddScoped<IBookRepository, BookRepository>();  // This DI 
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
builder.Services.AddScoped<IBookCopyRepository, BookCopyRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IFineRepository, FineRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

////////////////////////

builder.Services.AddScoped<ITokenService, TokenService>(); // JWT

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
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]))
        };
    });


///////////////////////////////////////////////////////////////////////////

// Auto-Mapper DI

builder.Services.AddAutoMapper(typeof(MappingProfiles));

//////////////////////////////////////////////////////////////////////////////////

// Только эти два — убираем AddOpenApi()
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Убираем app.MapOpenApi() — оставляем только Swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

///////////////////////////////////////////

app.UseAuthentication(); // сначала аутентификация    // JWT
app.UseAuthorization();  // затем авторизация         // JWT

//////////////////////////////////////////
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();



