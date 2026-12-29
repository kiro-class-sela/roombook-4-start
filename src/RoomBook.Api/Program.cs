using RoomBook.Api.Middleware;
using RoomBook.Api.Options;
using RoomBook.Core.Services;
using RoomBook.Core.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RoomBookOptions>(builder.Configuration.GetSection(RoomBookOptions.Section));
var options = builder.Configuration.GetSection(RoomBookOptions.Section).Get<RoomBookOptions>() ?? new RoomBookOptions();
var dataFolder = Path.Combine(builder.Environment.ContentRootPath, options.DataFolder);
string Data(string file) => Path.Combine(dataFolder, file);

// Storage: every repository keeps its data in one JSON file.
builder.Services.AddSingleton<IRoomRepository>(new JsonRoomRepository(Data("rooms.json")));
builder.Services.AddSingleton<IBookingRepository>(new JsonBookingRepository(Data("bookings.json")));
builder.Services.AddSingleton<IEmployeeRepository>(new JsonEmployeeRepository(Data("employees.json")));
builder.Services.AddSingleton<IDepartmentRepository>(new JsonDepartmentRepository(Data("departments.json")));
builder.Services.AddSingleton<IEquipmentRepository>(new JsonEquipmentRepository(Data("equipment.json"), Data("room-equipment.json")));
builder.Services.AddSingleton<IRecurringSeriesRepository>(new JsonRecurringSeriesRepository(Data("series.json")));
builder.Services.AddSingleton<IAuditLog>(new JsonAuditLog(Data("audit.json")));

// Services
builder.Services.AddSingleton<BookingService>();
builder.Services.AddSingleton<RecurringBookingService>();
builder.Services.AddSingleton<EquipmentService>();
builder.Services.AddSingleton<EmployeeDirectory>();
builder.Services.AddSingleton<UsageReportService>();
builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.MapControllers();
app.Run();
