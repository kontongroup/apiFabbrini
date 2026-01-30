using backend.Classes;
using backend.Data;
using backend.DTOs;
using backend.Enums;
using backend.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public UsersController(ApplicationDbContext context,
        UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsersAsync()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Include(u => u.Specialty)
                .Select(u => u.ToDto())
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserAsync(string id)
        {
            var user = await _context.Users
                .Include(u => u.Specialty)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound();

            return user.ToDto();
        }

        [HttpGet("doctors")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetDoctorsAsync()
        {
            var doctors = await _context.Users
                .AsNoTracking()
                .Where(u => u.UserType == UserType.Doctor)
                .Include(u => u.Specialty)
                .Select(u => u.ToDto())
                .ToListAsync();

            return Ok(doctors);
        }

        [HttpGet("patients")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetPatientsAsync()
        {
            var patients = await _context.Users
                .AsNoTracking()
                .Where(u => u.UserType == UserType.Patient)
                .Select(u => u.ToDto())
                .ToListAsync();

            return Ok(patients);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserAsync(string id, UserUpdateDto userDto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            // Update basic fields
            user.FullName = userDto.FullName ?? user.FullName;
            user.Email = userDto.Email ?? user.Email;
            user.PhoneNumber = userDto.PhoneNumber ?? user.PhoneNumber;
            user.DateOfBirth = userDto.DateOfBirth ?? user.DateOfBirth;
            user.Address = userDto.Address ?? user.Address;
            user.ProfilePicture = userDto.ProfilePicture ?? user.ProfilePicture;

            // Update doctor-specific fields if user is a doctor
            if (user.UserType == UserType.Doctor)
            {
                user.LicenseNumber = userDto.LicenseNumber ?? user.LicenseNumber;
                user.SpecialtyId = userDto.SpecialtyId ?? user.SpecialtyId;
            }

            // Update patient-specific fields if user is a patient
            if (user.UserType == UserType.Patient)
            {
                user.BloodType = userDto.BloodType ?? user.BloodType;
                user.Allergies = userDto.Allergies ?? user.Allergies;
                user.MedicalHistory = userDto.MedicalHistory ?? user.MedicalHistory;
            }

            try
            {
                var createdUser = await _userManager.UpdateAsync(user);

                if (!createdUser.Succeeded) return BadRequest(createdUser.Errors);


            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExistsAsync(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserAsync(UserDto userDto)
        {
            if (userDto == null)
                return BadRequest("User data is required.");

            var user = new Classes.AppUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = userDto.FullName,
                UserName = userDto.Email,
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                DateOfBirth = userDto.DateOfBirth,
                Address = userDto.Address,
                ProfilePicture = userDto.ProfilePicture,
                UserType = userDto.UserType,
                LicenseNumber = userDto.LicenseNumber,
                SpecialtyId = userDto.SpecialtyId,
                BloodType = userDto.BloodType,
                Allergies = userDto.Allergies,
                MedicalHistory = userDto.MedicalHistory
            };
            var createdUser = await _userManager.CreateAsync(user);

            if (!createdUser.Succeeded) return BadRequest(createdUser.Errors);

            await _userManager.AddToRoleAsync(user, "User");

            await _context.Users.AddAsync(user);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserAsync(string id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExistsAsync(string id) => _context.Users.Any(e => e.Id == id);
    }
}