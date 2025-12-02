using Blazored.LocalStorage;
using Blazored.Toast;
using Dotnet20Blazor;
using Dotnet20Blazor.Services;
using Dotnet20Blazor.State;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddBlazoredToast();

builder.Services.AddTransient<CustomHttpHandler>();

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5181/api/";

builder.Services.AddHttpClient("Dotnet20Api", client =>
    client.BaseAddress = new Uri(apiBaseUrl))
  .AddHttpMessageHandler<CustomHttpHandler>();

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Dotnet20Api"));

builder.Services.AddAuthorizationCore();


builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IExternalService, ExternalService>();
builder.Services.AddScoped<IPromotionService, PromotionService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<PosState>();
builder.Services.AddScoped<CustomerOrderState>();
builder.Services.AddScoped<ILogisticService, LogisticService>();


await builder.Build().RunAsync();