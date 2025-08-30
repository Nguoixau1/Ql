using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using QLDIENTHOAI.Models;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình kết nối database cho cửa hàng điện thoại
builder.Services.AddDbContext<QLDIENTHOAIContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnect")));

builder.Services.AddMvc()
    .AddSessionStateTempDataProvider();

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(60);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{

    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=DienThoai}/{action=Login}/{id?}");

app.Run();
