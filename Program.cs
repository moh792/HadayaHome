using Data;
using HadayaModels;
using Interfaces;
using Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowFrontendApp", policy =>
//     {
//         policy.WithOrigins("http://127.0.0.1:5501")
//             .AllowAnyHeader()
//             .AllowAnyMethod()
//             .AllowCredentials();
//     });
// });

builder.Services.AddDbContext<HadayaDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<Customer, IdentityRole>()
    .AddEntityFrameworkStores<HadayaDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddScoped<IWorkFlow, WorkFlow>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, productService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICartItemService, CartItemService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseExceptionHandlingMiddleware();

// app.UseHttpsRedirection();
app.UseRouting();
// app.UseCors("AllowFrontendApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

