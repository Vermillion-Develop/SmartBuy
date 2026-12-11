using SmartBuyBackend.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;
using SmartBuyShared.Enumerations;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


var nameTranslator = new NpgsqlNullNameTranslator();
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);

dataSourceBuilder
    .MapEnum<CommentStatusEnum>("comment_status", nameTranslator)
    .MapEnum<CommentTypeEnum>("comment_type", nameTranslator)
    .MapEnum<NunitEnum>("nunit", nameTranslator)
    .MapEnum<AccountStatusEnum>("account_status", nameTranslator)
    .MapEnum<CardStatusEnum>("card_status", nameTranslator)
    .MapEnum<CardTypeEnum>("card_type", nameTranslator)
    .MapEnum<OrderStatusEnum>("order_status", nameTranslator)
    .MapEnum<PaymentSystemEnum>("payment_status", nameTranslator)
    .MapEnum<TypePaymentEnum>("type_payment", nameTranslator)
    .MapEnum<TypeDeliveryEnum>("type_delivery", nameTranslator)
    .MapEnum<RoleEnum>("role", nameTranslator);

var dataSource = dataSourceBuilder.Build();
builder.Services.AddSingleton(dataSource);

builder.Services.AddDbContext<AppDataContext>(options =>
    options.UseNpgsql(dataSource)
           .UseSnakeCaseNamingConvention());

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.WebHost.UseUrls("http://0.0.0:5000");

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();   // Разрешаем запросы откуда угодно
        policy.AllowAnyMethod();   // Разрешаем любые методы (GET, POST...)
        policy.AllowAnyHeader();  // Разрешаем любые заголовки
    });
});

var app = builder.Build();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
