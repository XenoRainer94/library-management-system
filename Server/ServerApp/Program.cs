using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServerApp.Models;
var builder=WebApplication.CreateBuilder(args);
var secret=builder.Configuration["Jwt:Key"] ?? "DevelopmentOnly-ChangeThisSecretKey-AtLeast32Characters!";
builder.Services.AddDbContext<LibraryDb>(o=>o.UseSqlite("Data Source=library.db"));
builder.Services.AddControllersWithViews(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{o.TokenValidationParameters=new TokenValidationParameters { ValidateIssuer=false, ValidateAudience=false, ValidateIssuerSigningKey=true, IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)), ClockSkew=TimeSpan.Zero }; o.Events=new JwtBearerEvents { OnMessageReceived=c=>{if(c.Request.Cookies.TryGetValue("admin_token",out var token)) c.Token=token; return Task.CompletedTask;}, OnChallenge=c=>{if(!c.Request.Path.StartsWithSegments("/api")){c.HandleResponse(); c.Response.Redirect("/Admin/Login");} return Task.CompletedTask;} };});
builder.Services.AddAuthorization();
var app=builder.Build();
using(var scope=app.Services.CreateScope()) { var db=scope.ServiceProvider.GetRequiredService<LibraryDb>(); db.Database.EnsureCreated(); if(!db.Librarians.Any()) {var l=new Librarian{Name="Олена Іваненко",Email="librarian@example.com"}; l.PasswordHash=new PasswordHasher<Librarian>().HashPassword(l,"Library123!"); db.Librarians.Add(l); db.Books.AddRange(new Book{Title="Кобзар",Author="Тарас Шевченко"},new Book{Title="Тигролови",Author="Іван Багряний"}); db.SaveChanges();} }
app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization(); app.UseSwagger(); app.UseSwaggerUI(); app.MapControllerRoute("default","{controller=Admin}/{action=Index}/{id?}"); app.MapControllers(); app.Run();

