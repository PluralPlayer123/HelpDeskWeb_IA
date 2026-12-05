using ComercioWeb.Datos;
using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<EndpointPermissionVerifier>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddOptions<BootstrapAdminOptions>()
    .Bind(builder.Configuration.GetSection(BootstrapAdminOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddScoped<BootstrapAdminCommand>();
builder.Services.AddSingleton<IConfigureOptions<IdentityOptions>, IdentityOptionsConfiguration>();
builder.Services.AddSingleton<IConfigureOptions<CookieAuthenticationOptions>, CookieConfiguration>();
builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();
builder.Services.AddScoped<IAuthenticationProvider, AuthenticationProvider>();
builder.Services.AddNegocio();
builder.Services.AddDatos(builder.Configuration);
builder.Services.AddIdentity<Usuario, Rol>()
    .AddEntityFrameworkStores<ComercioWebDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddPermissionAuthorization();
builder.Services.AddScoped<IdentitySeeder>();
builder.Services.AddSingleton<IConfigureOptions<SecurityStampValidatorOptions>, SecurityStampConfiguration>();
builder.Services.AddSingleton<IPostConfigureOptions<CookieAuthenticationOptions>, PermissionCookieEvents>();
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
    options.TokenLifespan = TimeSpan.FromHours(1));

var app = builder.Build();

app.Services.GetRequiredService<EndpointPermissionVerifier>().EnsureValid();

if (args.Contains("--create-bootstrap-admin", StringComparer.Ordinal))
{
    await using AsyncServiceScope commandScope = app.Services.CreateAsyncScope();
    BootstrapAdminCommand command = commandScope.ServiceProvider.GetRequiredService<BootstrapAdminCommand>();
    Environment.ExitCode = await command.ExecuteAsync();
    return;
}

await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
{
    IdentitySeeder seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
    await seeder.SeedAuthorizationDataAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
