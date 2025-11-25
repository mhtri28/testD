using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using blazor_dotnet;
using BlazorDotNet.Services;
using BlazorDotNet.Services.User;
using BlazorDotNet.Services.Auth;
using BlazorDotNet.Services.Category;
using BlazorDotNet.Services.Customer;
using BlazorDotNet.Services.External;
using BlazorDotNet.Services.Logistic;
using BlazorDotNet.Services.Order;
using BlazorDotNet.Services.Product;
using BlazorDotNet.Services.Promo;
using BlazorDotNet.Services.Supplier;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("http://localhost:5141/") });

builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IExternalService, ExternalService>();
builder.Services.AddScoped<ILogisticService, LogisticService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IPromotionService, PromotionService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IUserService, UserService>();

await builder.Build().RunAsync();
