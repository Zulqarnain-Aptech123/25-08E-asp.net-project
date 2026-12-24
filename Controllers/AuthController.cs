using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Dto;
using MyWebApp.Models;

namespace MyWebApp.Controllers
{
    public class AuthController(AppDbContext _context) : Controller
    {
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(UserDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill all the details";
                return View("Register");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser == null)
            {
                var user = new User
                {
                    Email = dto.Email,
                    Username = dto.Username,
                    Password = dto.Password
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
             }
            else
            {
                ViewBag.ErrorMessage = "User with this email is already exist!"; //Controller -> view
                return View("Register");

            }
            TempData["SuccessMessage"] = "User Registered Successfully";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> LoginUser(UserDto  dto)
        {
            var isUserExist = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if(isUserExist == null)
            {
                ViewBag.ErrorMessage = "User with this email doesn't Exist";
                return View("Login");
            }
            else
            {
                if(isUserExist.Password == dto.Password)
                {
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Incorrect Password";
                    return View("Login");
                }

            }

        }


    }
}
