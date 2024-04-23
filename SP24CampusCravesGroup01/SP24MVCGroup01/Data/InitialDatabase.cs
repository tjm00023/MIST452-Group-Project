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

                address = new Address("301 High St","Morgantown", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address( "350 High St", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("236 Walnut St", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("168 Willey St", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("140 High St", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("376 High St", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("40 High St", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("54 Clay St", "WV", "26505", "USA");
                database.Address.Add(address);

                address = new Address("1 Wall St", "WV", "26505", "USA");
                database.Address.Add(address);


                database.SaveChanges();
              

            if (!database.Business.Any())
            {
                Business business = new Business("Pies & Pints");
                database.Business.Add(business);

                business = new Business("Dirty Bird");
                database.Business.Add(business);

                business = new Business("Momo Snack's");
                database.Business.Add(business);

                business = new Business("Monarca Taqueria");
                database.Business.Add(business);

                business = new Business("The Grind")
                database.Business.Add(business)

                business = new Business("Iron Horse Tavern")
                database.Business.Add(business)

                business = new Business("Bubble Fish")
                database.Business.Add(business)

                business = new Business("Fresh Mint")
                database.Business.Add(business)

                business = new Business("Mountain State Brewing")
                database.Business.Add(business)

                business = new Business("Von Blaze")
                database.Business.Add(business)

                database.SaveChanges();
            }
            //fix times
            if (!database.BusinessSchedule.Any())
            {
                Business piesandpints = database.Business.Where(a => a.BusinessName == "Pies & Pints").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), piesandpints.BusinessID);
                database.BusinessSchedule.Add(schedule);

                Business dirtybird = database.Business.Where(a => a.BusinessName == "Dirty Bird").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), dirtybird.BusinessID);
                database.BusinessSchedule.Add(schedule);

                Business momossnacks = database.Business.Where(a => a.BusinessName == "Momo Snack's").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), momossnacks.BusinessID);
                database.BusinessSchedule.Add(schedule);

                Business monarcataqueria = database.Business.Where(a => a.BusinessName == "Monarca Taqueria").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), monarcataqueria.BusinessID);
                database.BusinessSchedule.Add(schedule);

                Business thegrind = database.Business.Where(a => a.BusinessName == "The Grind").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), thegrind.BusinessID);
                database.BusinessSchedule.Add(schedule);

                Business ironhorsetavern = database.Business.Where(a => a.BusinessName == "Iron Horse Taven").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), ironhorsetavern.BusinessID);
                database.BusinessSchedule.Add(schedule);

                Business bubblefish = database.Business.Where(a => a.BusinessName == "Bubble Fish").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), bubblefish.BusinessID);
                database.BusinessSchedule.Add(schedule);

                Business freshmint = database.Business.Where(a => a.BusinessName == "Fresh Mint").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), freshmint.BusinessID);

                Business mountainstatebrewing = database.Business.Where(a => a.BusinessName == "Mountain State Brewing").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), mountainstatebrewing.BusinessID)

                Business vonblaze = database.Business.Where(a => a.BusinessName == "Von Blaze").FirstOrDefault();
                BusinessSchedule schedule = new BusinessSchedule(new DateTime(2024, 01, 01, 10, 00, 00), new DateTime(2024, 02, 01, 10, 00, 00), vonblaze.BusinessID)

                database.BusinessSchedule.Add(schedule);




                database.SaveChanges();
            }



            if (!database.Maintenance.Any())
            {
                Maintenance maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));
                database.Maintenance.Add(maintenance);

                maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));
                database.Maintenance.Add(maintenance);
                    maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));
                    database.Maintenance.Add(maintenance);
                    maintenance = new Maintenance(new DateTime(2024, 05, 01, 05, 00, 00), new DateTime(2024, 05, 01, 10, 00, 00));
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

                user = new AppUser("Test", "AppAdmin", "1234567890",
                    "Test.AppAdmin1@test.com", "Test.AppAdmin1");
                userManager.CreateAsync(user).Wait();
                userManager.AddToRoleAsync(user, "AppAdmin").Wait();
            }
        }
    }
}
