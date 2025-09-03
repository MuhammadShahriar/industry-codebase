using StoreHouseAI.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddTransient<IApiService, ApiService>();
builder.Services.AddTransient<IProductService, ProductService>();
builder.Services.AddTransient<IHttpService, HttpService>();



builder.Services.AddSession();
builder.Services.AddHttpClient("StoreHouseAPI", httpClient =>
{
    httpClient.BaseAddress = new Uri("https://localhost:7035/api/");
    httpClient.Timeout = Timeout.InfiniteTimeSpan;
}).SetHandlerLifetime(TimeSpan.FromMinutes(10));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
