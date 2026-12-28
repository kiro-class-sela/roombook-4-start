using RoomBook.Core.Services;
using RoomBook.Core.Storage;

var builder = WebApplication.CreateBuilder(args);

var dataFolder = Path.Combine(builder.Environment.ContentRootPath, "data");
builder.Services.AddSingleton<IRoomRepository>(new JsonRoomRepository(Path.Combine(dataFolder, "rooms.json")));
builder.Services.AddSingleton<IBookingRepository>(new JsonBookingRepository(Path.Combine(dataFolder, "bookings.json")));
builder.Services.AddSingleton<BookingService>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.Run();
