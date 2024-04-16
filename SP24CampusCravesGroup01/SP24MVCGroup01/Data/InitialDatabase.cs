using Microsoft.AspNetCore.Identity;
using SP24ClassGroup01;
using System.Numerics;

namespace SP24MVCGroup01.Data
{
    public class InitialDatabase
    {
        public static async Task InitializeDatabase(IServiceProvider services)
        {
            ApplicationDbContext database =
                services.GetRequiredService<ApplicationDbContext>();

            if (!database.Address.Any())
            {
                Address address = new Address("1002 Suncrest Town Centre Drive", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);
                address = new Address("")

                database.SaveChanges();
            }

            if (!database.Business.Any())
            {
                Business business = new Business("Pies & Pints");
                database.Business.Add(business);
                
                database.SaveChanges();
            }

            if (!database.BusinessSchedule.Any())
            {
                Business piesandpints = database.Business.Where(a => a.BusinessName == "Pies & Pints").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), piesandpints.BusinessID);
                database.BusinessSchedule.Add(schedule);

                

                database.SaveChanges();
            }



            if (!database.Maintenance.Any())
            {
                Maintenance maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));

                database.Maintenance.Add(maintenance);
                database.SaveChanges();
            }

            //Role Mangager and User Manager
            RoleManager<IdentityRole> roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<AppUser> userManager =
                services.GetRequiredService<UserManager<AppUser>>();

            if (!database.Roles.Any())
            {
                IdentityRole role = new IdentityRole("Administrator");
                roleManager.CreateAsync(role).Wait();

                role = new IdentityRole("BusinessAdmin");
                roleManager.CreateAsync(role).Wait();

                role = new IdentityRole("CollegeStudent");
                roleManager.CreateAsync(role).Wait();

                role = new IdentityRole("AppAdmin");
                roleManager.CreateAsync(role).Wait();


            }

            if (!database.AppUsers.Any())
            {
                AppUser user = new AppUser("Test", "Administrator", new DateOnly(2000, 01, 01), "1234567890",
                    "Test.Administrator1@test.com", "Test.Administrator1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "Administrator").Wait();
                user = new AppUser("Test", "Employee", new DateOnly(2000, 01, 01), "1234567890",
                    "Test.Employee1@test.com", "Test.Employee1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "Employee").Wait();
                user = new AppUser("Test", "Customer", new DateOnly(2000, 01, 01), "1234567890",
                    "Test.Customer1@test.com", "Test.Customer1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "Customer").Wait();
            }
        }
    }
}
