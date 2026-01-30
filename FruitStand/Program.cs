using Application.Services;
using Domain.Interfaces;
using Domain.Pricing;
using Domain.Services;
using Infrastructure.Catalogue;
using Infrastructure.Provider;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IFruitCatalogue, InMemoryFruitCatalogue>();
builder.Services.AddSingleton<IFruitDiscountRuleProvider,
                     ConfigFruitDiscountRuleProvider>();

builder.Services.AddScoped<IPriceCalculator>(sp =>
{
    var ruleProvider = sp.GetRequiredService<IFruitDiscountRuleProvider>();

    IPriceCalculator calculator = new BasePriceCalculator();
    calculator = new FruitBulkDiscountDecorator(
        calculator,
        ruleProvider);

    return calculator;
});
builder.Services.AddScoped<ILineItemCalculator, LineItemCalculator>();
builder.Services.AddScoped<CartPricingService>();

builder.Services.AddScoped<CalculateCartPriceService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
