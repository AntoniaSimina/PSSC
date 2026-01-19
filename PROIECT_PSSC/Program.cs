using DTO.contexts;
using DTO.repositories;
using domain.workflows;
using events;
using events.servicebus;
using eventProcessors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using repositories;

var builder = WebApplication.CreateBuilder(args);

const string DB_CONNECTION_STRING = "Default";
const string SERVICE_BUS_CONNECTION_STRING = "ServiceBus";

builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString(DB_CONNECTION_STRING)));
builder.Services.AddTransient<IProductsRepository, ProductsRepository>();
builder.Services.AddTransient<IOrdersRepository, OrdersRepository>();
builder.Services.AddTransient<IAwbsRepository, AwbsRepository>();
builder.Services.AddTransient<IReceiptsRepository, ReceiptsRepository>();
builder.Services.AddScoped<PlaceOrderWorkflow>();
builder.Services.AddScoped<BillingWorkflow>();
builder.Services.AddScoped<ShippingWorkflow>();
builder.Services.AddSingleton<IEventSender, ServiceBusTopicEventSender>();
builder.Services.AddSingleton<IEventListener, ServiceBusTopicEventListener>();
builder.Services.AddSingleton<IEventHandler, OrderPlacedEventHandler>();
builder.Services.AddHostedService<PlacedOrderWorker>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAzureClients(client =>
{
    client.AddServiceBusClient(builder.Configuration.GetConnectionString(SERVICE_BUS_CONNECTION_STRING));
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
