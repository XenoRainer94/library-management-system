using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServerApp.Models;
namespace ServerApp.Controllers;
[ApiController, Route("api")]
public class LibraryApiController(LibraryDb db, IConfiguration config) : ControllerBase {
 public record LoginInput(string Email,string Password);
 public record RequestInput(int BookId);
 [HttpPost("auth/login")] public async Task<IActionResult> Login(LoginInput input) { var u=await db.Librarians.SingleOrDefaultAsync(x=>x.Email==input.Email); if(u==null || new PasswordHasher<Librarian>().VerifyHashedPassword(u,u.PasswordHash,input.Password)==PasswordVerificationResult.Failed) return Unauthorized(); return Ok(new {token=Tokens.Create(config,u.Id.ToString(),"librarian")}); }
 [Authorize(Roles="librarian"),HttpGet("books")] public async Task<IActionResult> Books()=>Ok(await db.Books.AsNoTracking().Select(x=>new {x.Id,x.Title,x.Author,x.Status}).ToListAsync());
 [Authorize(Roles="librarian"),HttpPost("borrowrequests")] public async Task<IActionResult> Create(RequestInput input) { var book=await db.Books.FindAsync(input.BookId); if(book==null || book.Status!="Available") return BadRequest("Book unavailable"); var id=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); var req=new BorrowRequest{BookId=book.Id,LibrarianId=id}; db.BorrowRequests.Add(req); await db.SaveChangesAsync(); return Ok(new {req.Id,req.BookId,req.Status}); }
}
public static class Tokens { public static string Create(IConfiguration c,string id,string role) {var secret=c["Jwt:Key"]??"DevelopmentOnly-ChangeThisSecretKey-AtLeast32Characters!"; var token=new JwtSecurityToken(claims:new[]{new Claim(ClaimTypes.NameIdentifier,id),new Claim(ClaimTypes.Role,role)},expires:DateTime.UtcNow.AddHours(4),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),SecurityAlgorithms.HmacSha256));return new JwtSecurityTokenHandler().WriteToken(token);} }
