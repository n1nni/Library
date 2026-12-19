using System.Text.Encodings.Web;
using System.Text.Unicode;
using Library.Api.ErrorHandling;
using Library.Application;
using Library.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ---- სერვისები (DI) ----

// ქართული ტექსტი JSON-ში წასაკითხად (და არა "\u10E5..." სახით).
// ორი ადგილი: კონტროლერების JSON და ProblemDetails-ის JSON.
var encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Encoder = encoder);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Encoder = encoder);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// შეცდომები → ProblemDetails (RFC 9457)
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();

// ფენები: ბიზნეს-ლოგიკა და მონაცემების საცავი
builder.Services.AddApplication();
builder.Services.AddInMemoryInfrastructure();   // დავალება 5: → AddEfCoreInfrastructure(...)

var app = builder.Build();

// ---- Middleware pipeline ----

app.UseExceptionHandler();   // AppException → 404/409/400, დანარჩენი → 500 (ორივე ProblemDetails)
app.UseStatusCodePages();    // ცარიელ 404/405-ს ProblemDetails-ის ტანი ემატება

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();      // https://localhost:7001/swagger
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// საჭიროა ინტეგრაციული ტესტებისთვის (WebApplicationFactory<Program>)
public partial class Program { }
