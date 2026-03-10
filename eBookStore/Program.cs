using eBookStore.Models; // Đừng quên using thư mục Models
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- THÊM ĐOẠN NÀY ĐỂ ĐĂNG KÝ DBCONTEXT ---
builder.Services.AddDbContext<eBookStoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// ------------------------------------------

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Thêm dòng này để lát nữa ở Bước 6 mình chạy được file HTML tĩnh (Book.html)
app.UseStaticFiles();

app.UseAuthorization();
app.UseDefaultFiles(); // Giúp tự động nhận diện file index.html khi vào http://localhost:5000
app.UseStaticFiles();  // Cho phép project trả về các file tĩnh (HTML, CSS, JS)
app.MapControllers();

app.Run();