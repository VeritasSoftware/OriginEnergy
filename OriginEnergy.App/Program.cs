using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OriginEnergy.App;
using OriginEnergy.BusinessLogic.Services;

var builder = Host.CreateApplicationBuilder(args);

// 2. Register your services and hosted background workers
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddHostedService<PosHostedService>();

// 3. Build and run the host asynchronously
using IHost host = builder.Build();
await host.RunAsync();