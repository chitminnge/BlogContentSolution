using BlogContent.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//IdentityDbContext<IdentityUser> that is AppDbContext.cs ka
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 1;

}).AddEntityFrameworkStores<AppDbContext>();

//that is AuthController ka Register.cshtml
builder.Services.ConfigureApplicationCookie(options =>
{
    //this is postcontroller for [Authorize]

    options.LoginPath = "/Auth/login";//this code is I insert postController for Detail.cshtml that is no come login if you don't read Detail.cshtml
                                      //end

    //this is AccessDenied.cshtml 
    options.AccessDeniedPath = "/Auth/AccessDenied";
    //end
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});




var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var _userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var _roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string adminEmail = "admin@gmail.com";
    string adminPassword = "123456";

    // Create Role if not exist
    var existingAdminRole = await _roleManager.FindByNameAsync("Admin");
    if (existingAdminRole == null)
    {
        await _roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Create Admin User if not exist
    var existingAdminUser = await _userManager.FindByEmailAsync(adminEmail);
    if (existingAdminUser == null)
    {
        var adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail };
        await _userManager.CreateAsync(adminUser, adminPassword);

        // Add to Admin Role (Correct)
        await _userManager.AddToRoleAsync(adminUser, "Admin");
    }
}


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
    pattern: "{controller=post}/{action=index}/{id?}");

app.Run();
