using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OriginEnergy.BusinessLogic.Models;
using OriginEnergy.BusinessLogic.Services;
using OriginEnergy.BusinessLogic.Strategies;

namespace OriginEnergy.App;

public class PosHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostApplicationLifetime _appLifetime;
    private readonly ILogger<PosHostedService> _logger;
    private readonly List<Fruit> _catalog;
    private readonly List<(string CustomerName, IOrderService Order)> _completedOrders = new();
    private readonly object _ordersLock = new();

    public PosHostedService(
        IServiceProvider serviceProvider,
        IHostApplicationLifetime appLifetime,
        ILogger<PosHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _appLifetime = appLifetime;
        _logger = logger;

        _catalog = new List<Fruit>
        {
            new("Apple", 2.00m, new PerWeightPricingStrategy()),
            new("Banana", 0.30m, new PerUnitPricingStrategy()),
            new("Cherry", 5.00m, new BulkDiscountWeightPricingStrategy(discountThresholdKg: 2.0m, discountPercentage: 0.10m))
        };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        await Task.Delay(1000, stoppingToken);

        Console.WriteLine(Environment.NewLine);
        Console.WriteLine("=============================================================");
        Console.WriteLine("=========== Fruit Shop POS Hosted Service Started ===========");
        Console.WriteLine("Type 'quit' at any prompt (or press Ctrl+C) to stop the POS.");
        Console.WriteLine("=============================================================");

        await Task.Delay(50, stoppingToken);

        int customerCounter = 1;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                Console.Write("\nStart a new customer order? (y/n or 'quit'): ");
                string? startInput = ReadInputOrQuit(stoppingToken);

                if (startInput is null || startInput is "n" or "no")
                {
                    _appLifetime.StopApplication();
                    break;
                }

                if (startInput is not ("y" or "yes"))
                {
                    _logger.LogWarning("Invalid input. Please enter 'y' for yes, 'n' for no, or 'quit' to exit.");
                    continue;
                }

                Console.Write($"Enter customer name (press Enter for 'Customer #{customerCounter}', or 'quit'): ");
                string? nameInput = ReadInputOrQuit(stoppingToken, preserveCase: true);

                if (nameInput is null)
                {
                    break;
                }

                string customerName = string.IsNullOrWhiteSpace(nameInput) ? $"Customer #{customerCounter}" : nameInput;
                customerCounter++;

                var currentOrder = _serviceProvider.GetRequiredService<IOrderService>();
                Console.WriteLine($"\n--- Serving {customerName} ---");

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        Console.WriteLine("\nAvailable Fruits:");
                        for (int i = 0; i < _catalog.Count; i++)
                        {
                            var fruit = _catalog[i];
                            string unitLabel = fruit.PricingStrategy is PerUnitPricingStrategy ? "per item" : "per kg";
                            Console.WriteLine($"{i + 1}. {fruit.Name} ({fruit.BasePrice:C} {unitLabel})");
                        }
                        Console.WriteLine("0. Checkout & print receipt (or type 'quit' to abort & close POS)");

                        Console.Write("\nSelect a fruit by number: ");
                        string? selectionInput = ReadInputOrQuit(stoppingToken);

                        if (selectionInput is null)
                        {
                            return;
                        }

                        if (!int.TryParse(selectionInput, out int selection) || selection < 0 || selection > _catalog.Count)
                        {
                            _logger.LogWarning("Invalid selection. Please enter a number from the menu.");
                            continue;
                        }

                        if (selection == 0)
                        {
                            break;
                        }

                        var selectedFruit = _catalog[selection - 1];
                        string promptUnit = selectedFruit.PricingStrategy is PerUnitPricingStrategy ? "quantity (whole items)" : "weight (in kg)";

                        Console.Write($"Enter {promptUnit} for {selectedFruit.Name}: ");
                        string? amountInput = ReadInputOrQuit(stoppingToken);

                        if (amountInput is null)
                        {
                            return;
                        }

                        if (!decimal.TryParse(amountInput, out decimal amount))
                        {
                            _logger.LogWarning("Invalid number entered for {FruitName}.", selectedFruit.Name);
                            continue;
                        }

                        try
                        {
                            currentOrder.AddItem(selectedFruit, amount);
                            Console.WriteLine($"Added {amount} of {selectedFruit.Name}. (Running Total: {currentOrder.CalculateTotal():C})");
                        }
                        catch (ArgumentException ex)
                        {
                            _logger.LogWarning("Validation error: {Message}", ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "An unexpected error occurred while processing the order.");
                        break;
                    }
                }

                if (stoppingToken.IsCancellationRequested)
                {
                    break;
                }

                Console.WriteLine($"\nReceipt for {customerName}:");
                currentOrder.PrintReceipt();

                lock (_ordersLock)
                {
                    _completedOrders.Add((customerName, currentOrder));
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while processing the order.");
                break;
            }            
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        PrintEndOfDaySummary();
        return base.StopAsync(cancellationToken);
    }

    private string? ReadInputOrQuit(CancellationToken stoppingToken, bool preserveCase = false)
    {
        if (stoppingToken.IsCancellationRequested)
            return null;

        string? raw = Console.ReadLine()?.Trim();

        if (raw is null || raw.Equals("quit", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("'quit' detected. Stopping POS Hosted Service...");
            _appLifetime.StopApplication();
            return null;
        }

        return preserveCase ? raw : raw.ToLowerInvariant();
    }

    private void PrintEndOfDaySummary()
    {
        lock (_ordersLock)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("       END OF DAY SUMMARY         ");
            Console.WriteLine("==================================");
            Console.WriteLine($"Total Customers Served: {_completedOrders.Count}");

            foreach (var (customerName, order) in _completedOrders)
            {
                Console.WriteLine($"- {customerName}: {order.CalculateTotal():C} ({order.Items.Count} line items)");
            }

            decimal grandTotal = _completedOrders.Sum(entry => entry.Order.CalculateTotal());
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Total Shop Revenue: {grandTotal:C}");
        }
    }
}
