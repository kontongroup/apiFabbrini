using backend.Classes;
using backend.Data;
using backend.Entities;
using Microsoft.AspNetCore.Identity;

namespace backend.Seeds
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context,
            RoleManager<IdentityRole> roleManager
        )
        {
            // Seed Roles
            string[] roles = { "Admin", "Patient", "Doctor", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed Specialties
            if (!context.Specialties.Any())
            {
                var specialties = new List<Specialty>
                {
                    new Specialty { Name = "Cardiology", CreatedAt = DateTime.UtcNow },
                    new Specialty { Name = "Dermatology", CreatedAt = DateTime.UtcNow },
                    new Specialty { Name = "Neurology", CreatedAt = DateTime.UtcNow },
                    new Specialty { Name = "Pediatrics", CreatedAt = DateTime.UtcNow },
                    new Specialty { Name = "General Practice", CreatedAt = DateTime.UtcNow }
                };

                context.Specialties.AddRange(specialties);
            }

            // Seed Contacts
            if (!context.Contacts.Any())
            {
                var contacts = new List<Contact>
                {
                    new Contact
                    {
                        Name = "John Doe",
                        Email = "john@example.com",
                        CellPhone = "11999998888",
                        Phone = "1133334444",
                        IsFavorite = true
                    },
                    new Contact
                    {
                        Name = "Jane Smith",
                        Email = "jane@example.com",
                        CellPhone = "11999997777",
                        Phone = "1133335555",
                        IsFavorite = false
                    }
                };

                context.Contacts.AddRange(contacts);
            }

            await context.SaveChangesAsync();
        }
    }
}
