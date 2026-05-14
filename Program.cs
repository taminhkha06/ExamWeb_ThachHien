var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var startup = new ExamWeb_ThachHien.Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);


var app = builder.Build();
startup.Configure(app, app.Environment);

app.Run();

