using Microsoft.AspNetCore.Mvc;
using Core.Entities;
using Application.Services;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Infrastructure;
using Microsoft.AspNetCore.Http;

namespace OVS.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userRepository;
        private readonly IElectionService _electionRepository;
        private readonly IAuthService _authService;
        private readonly AppDbContext _context;
        public UserController(IUserService userRepository, IAuthService authService, AppDbContext context, IElectionService electionRepository)
        {
            _userRepository = userRepository;
            _electionRepository = electionRepository;
            _authService = authService;
            _context = context;
        }
        public IActionResult UserLogInInterface()
        {
            return View();
        }
        public IActionResult UserPannel()
        {
            if (HttpContext.Request.Cookies.ContainsKey("UserDetails"))
            {
                ViewBag.Name = JsonSerializer.Deserialize<User>(HttpContext.Request.Cookies["UserDetails"])?.FirstName;
                ViewBag.ClosestElection = _electionRepository.GetClosestElection();
                return View();
            }

            TempData["Message"] = "You must log in first.";
            return RedirectToAction("SignIn");
        }
        public IActionResult SignIn()
        {
            if (HttpContext.Request.Cookies.ContainsKey("UserDetails"))
            {
                return RedirectToAction("UserPannel");
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignIn(string Email, string Password)
        {
            if (await _authService.SignInAsync(Email, Password))
            {
                return RedirectToAction("UserPannel");
            }
            TempData["Message"] = "Invalid credentials.";
            return View();
        }
        public IActionResult SignOut()
        {
            if (HttpContext.Request.Cookies.ContainsKey("UserDetails"))
                return View();

            TempData["Message"] = "You must log in first.";
            return View("SignIn");
        }
        public async Task<IActionResult> ConfirmedSignOutAsync()
        {
            await _authService.SignOutAsync();
            return RedirectToAction("UserLogInInterface", "Home");
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(User user, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                TempData["Message"] = "Passwords do not match.";
                return View(user);
            }

            if (await _authService.RegisterUserAsync(user, Password))
            {
                return RedirectToAction("SignIn");
            }

            TempData["Message"] = "Registration failed.";
            return View(user);
        }
        public async Task<IActionResult> Profile()
        {
            if (HttpContext.Request.Cookies.ContainsKey("UserDetails"))
            {
                var userDetails = JsonSerializer.Deserialize<User>(HttpContext.Request.Cookies["UserDetails"]);
                return View(userDetails);
            }

            TempData["Message"] = "You must log in first.";
            return View("SignIn");
        }

        public async Task<IActionResult> EditProfile(string id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(User updatedUser, IFormFile ProfilePicture)
        {
            var user = await _userRepository.GetUserByIdAsync(updatedUser.Id.ToString());
            if (user == null)
                return NotFound();

            // Update user properties
            user.FirstName = updatedUser.FirstName;
            user.LastName = updatedUser.LastName;
            user.DateOfBirth = updatedUser.DateOfBirth;
            user.Gender = updatedUser.Gender;
            user.PhoneNumber = updatedUser.PhoneNumber;
            user.Street = updatedUser.Street;
            user.City = updatedUser.City;
            user.State = updatedUser.State;
            user.ZipCode = updatedUser.ZipCode;
            user.Country = updatedUser.Country;

            // Handle Profile Picture upload
            if (ProfilePicture != null && ProfilePicture.Length > 0)
            {
                var imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfilePicture.FileName);
                var filePath = Path.Combine(imagesFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ProfilePicture.CopyTo(stream);
                }

                user.ProfilePicture = fileName;
            }
            if (await _userRepository.UpdateUserAsync(user))
            {
                HttpContext.Response.Cookies.Append("UserDetails", JsonSerializer.Serialize(user));
                return RedirectToAction("Profile");
            }

            TempData["Message"] = "Profile update failed.";
            return View(updatedUser);
        }
    }
}
