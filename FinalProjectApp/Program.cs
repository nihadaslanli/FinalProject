using FinalProjectApp.Data;
using FinalProjectApp.Helpers;
using FinalProjectApp.Models;
using FinalProjectApp.Services;
using FinalProjectApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System.Globalization;
using ProductService = FinalProjectApp.Services.ProductService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(typeof(Program));

// map emailconfig to emailsettings
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailConfig"));

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure both DbContexts - gradually migrate to new one
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);





// Keep old Identity configuration for gradual migration
builder.Services.AddIdentity<AppUser, IdentityRole>()
				.AddEntityFrameworkStores<AppDbContext>()
				.AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(option =>
{
	option.Password.RequireNonAlphanumeric = true;
	option.Password.RequireDigit = true;
	option.Password.RequireLowercase = true;
	option.Password.RequireUppercase = true;
	option.Password.RequiredLength = 6;

	option.User.RequireUniqueEmail = true;

	option.SignIn.RequireConfirmedEmail = true;
	//Default lockout  settings

	option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
	option.Lockout.MaxFailedAccessAttempts = 5;
	option.Lockout.AllowedForNewUsers = true;
});
builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));

// Optional: Stripe static API key setup (for server-side calls)
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];


//Existing services
builder.Services.AddScoped<ISliderService, SliderService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICollectionService, CollectionService>();
builder.Services.AddScoped<IEssenceService, EssenceService>();
builder.Services.AddScoped<ILayoutService, LayoutService>();
builder.Services.AddScoped<ISettingService, SettingService>();
builder.Services.AddScoped<IBlogService, BlogService>();
builder.Services.AddScoped<IParfumeService, ParfumeService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IBestWorkerService, BestWorkerService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISubscribeService, SubscribeService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IBasketService, BasketService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

var supportedCultures = new[] { new CultureInfo("en-US") }; // Adjust as needed
app.UseRequestLocalization(new RequestLocalizationOptions
{
	DefaultRequestCulture = new RequestCulture("en-US"),
	SupportedCultures = supportedCultures,
	SupportedUICultures = supportedCultures
});

app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();



app.MapControllerRoute(
			name: "areas",
			pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
		  );

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();