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
                Address address = new Address(1,"1002 Suncrest Town Centre Drive", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(2,"301 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(3, "350 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(4, "236 Walnut St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(5, "168 Willey St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(6, "140 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(7, "376 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(8, "40 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(9, "54 Clay St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address(10, "1 Wall St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);


                database.SaveChanges();
            }
            if (!database.Business.Any())
                {
                Address address = database.Address.Where(a => a.Street == "1002 Suncrest Town Centre Drive").FirstOrDefault();

                Business business = new Business(1,"Pies & Pints", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "301 High St").FirstOrDefault();

                business = new Business(2, "Dirty Bird", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "350 High St").FirstOrDefault();

                business = new Business(3, "Momo Snack's", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "236 Walnut St").FirstOrDefault();

                business = new Business(4, "Monarca Taqueria", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "168 Willey St").FirstOrDefault();

                business = new Business(5, "The Grind", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "140 High St").FirstOrDefault();

                business = new Business(6, "Iron Horse Tavern", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "376 High St").FirstOrDefault();

                business = new Business(7, "Bubble Fish", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "40 High St").FirstOrDefault();

                business = new Business(8, "Fresh Mint", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "54 Clay St").FirstOrDefault();

                business = new Business(9,"Mountain State Brewing", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "1 Wall St").FirstOrDefault();

                business = new Business(10, "Von Blaze", address.AID);
                database.Business.Add(business);

                database.SaveChanges();
            }
                //fix times
            if (!database.BusinessSchedule.Any())
            {
                Business business = database.Business.Where(a => a.BusinessName == "Pies & Pints").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Dirty Bird").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Momo Snack's").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Monarca Taqueria").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "The Grind").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Bubble Fish").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Fresh Mint").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Mountain State Brewing").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Von Blaze").FirstOrDefault();
                schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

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

                database.SaveChanges();
            }

            if (!database.AppUser.Any())
            {
                AppUser user = new AppUser("Test", "Administrator", "1234567890",
                    "Test.Administrator1@test.com", "Test.Administrator1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "Administrator").Wait();

                user = new AppUser("Test", "BusinessAdmin", "1234567890",
                    "Test.BusinessAdmin1@test.com", "Test.BusinessAdmin1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "BusinessAdmin").Wait();

                user = new AppUser("Test", "Customer", "1234567890",
                    "Test.CollegeStudent1@test.com", "Test.CollegeStudent1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "CollegeStudent").Wait();

                user = new AppAdmin("Test", "AppAdmin", "1234567890",
                    "Test.AppAdmin1@test.com", "Test.AppAdmin1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "AppAdmin").Wait();

                database.SaveChanges();
            }


            if (!database.Maintenance.Any())
            {
                AppUser appUser = database.AppUser.Where(a => a.LastName == "AppAdmin").FirstOrDefault();

                Maintenance maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 06, 01, 05, 00, 00), new DateTime(2024, 06, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 07, 01, 05, 00, 00), new DateTime(2024, 07, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 08, 01, 05, 00, 00), new DateTime(2024, 08, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 09, 01, 05, 00, 00), new DateTime(2024, 09, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 10, 01, 05, 00, 00), new DateTime(2024, 10, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 11, 01, 05, 00, 00), new DateTime(2024, 11, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 12, 01, 05, 00, 00), new DateTime(2024, 12, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 01, 01, 05, 00, 00), new DateTime(2024, 01, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 02, 01, 05, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), appUser.Id);
                database.Maintenance.Add(maintenance);

                database.SaveChanges();
            }   
        }
    }
}
