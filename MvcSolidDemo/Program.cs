using MvcSolidDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- ĐĂNG KÝ DI CONTAINER TẠI ĐÂY ---
builder.Services.AddTransient<IDiscountStrategy, ClearanceDiscount>();

builder.Services.AddScoped<IProductService, ProductService>();
// ------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Product/Error"); // Đổi hướng báo lỗi về Product nếu cần
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();