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

            if (!database.Address.Any())
            {
                Address address = new Address("1002 Suncrest Town Centre Drive", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("301 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("350 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("236 Walnut St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("168 Willey St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("140 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("376 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("40 High St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("54 Clay St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("1 Wall St", "Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);


                database.SaveChanges();
            }
            if (!database.Business.Any())
            {
                Address address = database.Address.Where(a => a.Street == "1002 Suncrest Town Centre Drive").FirstOrDefault();

                Business business = new Business("Pies & Pints",/* "123-123-1234",*/ address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "301 High St").FirstOrDefault();

                business = new Business("Dirty Bird",address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "350 High St").FirstOrDefault();

                business = new Business("Momo Snack's", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "236 Walnut St").FirstOrDefault();

                business = new Business("Monarca Taqueria", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "168 Willey St").FirstOrDefault();

                business = new Business("The Grind", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "140 High St").FirstOrDefault();

                business = new Business("Iron Horse Tavern", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "376 High St").FirstOrDefault();

                business = new Business("Bubble Fish", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "40 High St").FirstOrDefault();

                business = new Business("Fresh Mint", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "54 Clay St").FirstOrDefault();

                business = new Business("Mountain State Brewing", address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "1 Wall St").FirstOrDefault();

                business = new Business("Von Blaze", address.AID);
                database.Business.Add(business);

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
                //fix times
            if (!database.BusinessSchedule.Any())
            {
                Business business = database.Business.Where(a => a.BusinessName == "Pies & Pints").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Dirty Bird").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Momo Snack's").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Monarca Taqueria").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "The Grind").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Bubble Fish").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Fresh Mint").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Mountain State Brewing").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                business = database.Business.Where(a => a.BusinessName == "Von Blaze").FirstOrDefault();
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(10, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                database.SaveChanges();
            }  
        }
    }
}
