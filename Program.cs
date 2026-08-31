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

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendApp", policy =>
    {
        // أثناء التطوير يمكنك السماح لأي مصدر، أو تحديد رابط الفرونت (مثل localhost:5500 أو localhost:3000)
        policy.WithOrigins("http://127.0.0.1:5501")
            .AllowAnyHeader()
            .AllowAnyMethod()
              .AllowCredentials(); // لسمح بإرسال الـ Cookies أو الـ Auth Headers
    });
});

builder.Services.AddDbContext<HadayaDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<Customer, IdentityRole>()
    .AddEntityFrameworkStores<HadayaDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddEndpointsApiExplorer();

// إضافة خدمات Swagger
builder.Services.AddSwaggerGen();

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

// Exception handling middleware (must be early in pipeline)
app.UseExceptionHandlingMiddleware();

// app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowFrontendApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

