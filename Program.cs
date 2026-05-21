using MedicalSupplies.Mvc.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Bắt buộc: Thêm dịch vụ MVC bao gồm cả bộ Render View
builder.Services.AddControllersWithViews();

// 2. Đăng ký Service xử lý dữ liệu ở dạng Singleton (In-Memory)
builder.Services.AddSingleton<SupplyService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
// 3. Bắt buộc: Cho phép ứng dụng đọc các file CSS/JS trong wwwroot (Tránh lỗi mất định dạng)
app.UseStaticFiles(); 

app.UseRouting();
app.UseAuthorization();

// 4. Định tuyến mặc định trỏ về trang chủ giới thiệu bài toán
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();