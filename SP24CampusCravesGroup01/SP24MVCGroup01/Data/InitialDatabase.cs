using Microsoft.AspNetCore.Identity;
using SP24ClassGroup01;
using System.Linq;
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

                //Need to add role for CollegeAdmin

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

                //Need to add test user for College Admin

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

                // Address for Colleges 
                //WVU
                address = new Address("1 Campus Dr", "Morgantown", "WV", "26506", "USA");
                database.Address.Add(address);
                //MCC
                address = new Address("123 College Way", "Morgantown", "WV", "26507", "USA");
                database.Address.Add(address);
                //Marshall
                address = new Address("1 John Marshall Dr", "Huntington", "WV", "25755", "USA");
                database.Address.Add(address);
                //Shepherd
                address = new Address("301 N King St", "Shepherdstown", "WV", "25443", "USA");
                database.Address.Add(address);
                //Concord
                address = new Address("100 Vermillion St", "Athens", "WV", "24712", "USA");
                database.Address.Add(address);

                database.SaveChanges();
            }
            if (!database.Business.Any())
            {
                Address address = database.Address.Where(a => a.Street == "1002 Suncrest Town Centre Drive").FirstOrDefault();

                Business business = new Business("Pies & Pints",/* "123-123-1234",*/ address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "301 High St").FirstOrDefault();

                business = new Business("Dirty Bird", address.AID);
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

            if (!database.BusinessSchedule.Any())
            {
                // PIES & PINTS
                Business business = database.Business.Where(a => a.BusinessName == "Pies & Pints").FirstOrDefault();
                // Sunday: 11 AM - 9 PM
                BusinessSchedule schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Monday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11 AM - 10 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11 AM - 10 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();
                
                // DIRTY BIRD
                business = database.Business.Where(a => a.BusinessName == "Dirty Bird").FirstOrDefault();
                // Sunday: Closed
                schedule = new BusinessSchedule(DayOfWeek.Sunday, TimeSpan.Zero, TimeSpan.Zero, business.BusinessID)
                {
                    IsClosed = true
                };
                database.BusinessSchedule.Add(schedule);
                // Monday: Closed
                schedule = new BusinessSchedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, business.BusinessID)
                {
                    IsClosed = true
                };
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();
                
                // MOMO SNACK'S / MOUNTAIN HALAL RESTAURANT
                business = database.Business.Where(a => a.BusinessName == "Momo Snack's").FirstOrDefault();
                // Sunday: 2 PM - 11 PM
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(14, 00, 00), new TimeSpan(23, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Monday: Closed
                schedule = new BusinessSchedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, business.BusinessID)
                {
                    IsClosed = true
                };
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 5 PM - 12 AM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(17, 00, 00), new TimeSpan(00, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 5 PM - 12 AM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(17, 00, 00), new TimeSpan(00, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();
                // Thursday: 5 PM - 3 AM (next day)
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(17, 00, 00), new TimeSpan(3, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 5 PM - 3 AM (next day)
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(17, 00, 00), new TimeSpan(3, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 5 PM - 3 AM (next day)
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(17, 00, 00), new TimeSpan(3, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();

                // MONARCA TAQUERIA
                business = database.Business.Where(a => a.BusinessName == "Monarca Taqueria").FirstOrDefault();
                // Sunday: Closed
                schedule = new BusinessSchedule(DayOfWeek.Sunday, TimeSpan.Zero, TimeSpan.Zero, business.BusinessID)
                {
                    IsClosed = true
                };
                database.BusinessSchedule.Add(schedule);
                // Monday: 11 AM to 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11 AM to 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11 AM to 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11 AM to 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11 AM to 2 AM (next day)
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(2, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11 AM to 2 AM (next day)
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(2, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();

                // THE GRIND
                business = database.Business.Where(a => a.BusinessName == "The Grind").FirstOrDefault();
                // Sunday: 8 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(8, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Monday: 7 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 7 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 7 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 7 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 7 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 8 AM - 4 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(8, 00, 00), new TimeSpan(16, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();

                // IRON HORSE TAVERN
                business = database.Business.Where(a => a.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                // Sunday: 10 AM - 8 PM
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Monday: 11 AM - 8:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(20, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11 AM - 10 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11 AM - 10 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();

                // BUBBLE FISH
                business = database.Business.Where(a => a.BusinessName == "Bubble Fish").FirstOrDefault();
                // Sunday: 11:30 AM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Monday: 11:30 AM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11:30 AM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11:30 AM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11:30 AM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11:30 AM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11:30 AM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();

                // FRESH MINT (a little silly since they reopen after lunch time)
                // in logic / display will need to aggregate or list both records for each day
                business = database.Business.Where(a => a.BusinessName == "Fresh Mint").FirstOrDefault();
                // Monday: Closed
                schedule = new BusinessSchedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, business.BusinessID)
                {
                    IsClosed = true
                };
                database.BusinessSchedule.Add(schedule);
                // Sunday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11:30 AM - 2:30 PM and 4:30 PM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(16, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11:30 AM - 2:30 PM and 4:30 PM - 9:30 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(16, 30, 00), new TimeSpan(21, 30, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();

                // MOUNTAIN STATE BREWING
                business = database.Business.Where(a => a.BusinessName == "Mountain State Brewing").FirstOrDefault();
                // Sunday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Monday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11 AM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11 AM - 10 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11 AM - 10 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                database.SaveChanges();

                // VON BLAZE
                // similar to FRESH MINT closing and reopening ...
                // in logic / display will need to aggregate or list both records for each day
                business = database.Business.Where(a => a.BusinessName == "Von Blaze").FirstOrDefault();

                // Sunday: 10 AM - 2 PM
                schedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(14, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Monday: Closed
                schedule = new BusinessSchedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, business.BusinessID)
                {
                    IsClosed = true
                };
                database.BusinessSchedule.Add(schedule);
                // Tuesday: 11 AM - 2 PM and 5 PM - 8 PM
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Tuesday, new TimeSpan(17, 00, 00), new TimeSpan(20, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Wednesday: 11 AM - 2 PM and 5 PM - 8 PM
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Wednesday, new TimeSpan(17, 00, 00), new TimeSpan(20, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Thursday: 11 AM - 2 PM and 5 PM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Thursday, new TimeSpan(17, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Friday: 11 AM - 2 PM and 5 PM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Friday, new TimeSpan(17, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                // Saturday: 11 AM - 2 PM and 5 PM - 9 PM
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);
                schedule = new BusinessSchedule(DayOfWeek.Saturday, new TimeSpan(17, 00, 00), new TimeSpan(21, 00, 00), business.BusinessID);
                database.BusinessSchedule.Add(schedule);

                database.SaveChanges();
            }

            if (!database.College.Any())
            {
                Address address = database.Address.Where(a => a.Street == "1 Campus Dr").FirstOrDefault();
                College college = new College("West Virginia University", "Gold and Blue");
                college.AID = address.AID;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "123 College Way").FirstOrDefault();
                college = new College("Mountaineer Community College", "Black and Red");
                college.AID = address.AID;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "1 John Marshall Dr").FirstOrDefault();
                college = new College("Marshall University", "Green and White");
                college.AID = address.AID;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "301 N King St").FirstOrDefault();
                college = new College("Shepherd University", "Blue and Gold");
                college.AID = address.AID;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "100 Vermillion St").FirstOrDefault();
                college = new College("Concord University", "Maroon and Gray");
                college.AID = address.AID;
                database.College.Add(college);

                database.SaveChanges();
            }

            // Seed Some Events (linked to Colleges; possibly link to multiple Businesses)
            if (!database.Event.Any())
            {
                // Retrieve Colleges
                College wvu = database.College.Where(c => c.CollegeName == "West Virginia University").FirstOrDefault();
                College mcc = database.College.Where(c => c.CollegeName == "Mountaineer Community College").FirstOrDefault();
                College mu = database.College.Where(c => c.CollegeName == "Marshall University").FirstOrDefault(); 

                // Retrieve some Businesses
                Business piesAndPints = database.Business.Where(b => b.BusinessName == "Pies & Pints").FirstOrDefault();
                Business ironHorse = database.Business.Where(b => b.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                Business bubbleFish = database.Business.Where(b => b.BusinessName == "Bubble Fish").FirstOrDefault();

                // Create a few Events for WVU
                Event e1 = new Event("WVU Homecoming Celebration", new DateTime(2025, 09, 20), new DateTime(2025, 09, 27), wvu.CollegeID);
                e1.Businesses.Add(piesAndPints);
                database.Event.Add(e1);

                Event e2 = new Event("Spring Fling", new DateTime(2025, 04, 10), new DateTime(2025, 04, 12), wvu.CollegeID);
                e2.Businesses.Add(ironHorse);
                database.Event.Add(e2);

                // One Event for MCC
                Event e3 = new Event("MCC Summer Fest", new DateTime(2025, 06, 01), new DateTime(2025, 06, 02), mcc.CollegeID);
                e3.Businesses.Add(bubbleFish);
                database.Event.Add(e3);

                database.SaveChanges();
            }
            // each Review references an existing Event
            if (!database.Review.Any())
            {
                Event homecoming = database.Event.Where(ev => ev.EventName == "WVU Homecoming Celebration").FirstOrDefault();
                CollegeStudent student = database.CollegeStudent.Where(c => c.LastName == "Customer").FirstOrDefault();
                Review review = new Review("Amazing event! Had a blast!", DateTime.Now, student.Id);
                review.EventID = homecoming.EventID;
                database.Review.Add(review);

                review = new Review("Very fun, but a bit crowded.", DateTime.Now.AddHours(-2),student.Id);
                review.EventID = homecoming.EventID;
                database.Review.Add(review);

                Event springFling = database.Event.Where(ev => ev.EventName == "Spring Fling").FirstOrDefault();
                review = new Review("It was okay, needed more vendors.", DateTime.Now.AddDays(-1), student.Id);
                review.EventID = springFling.EventID;
                database.Review.Add(review);

                database.SaveChanges();
            }

            // Seed Menus for some Businesses
            if (!database.Menu.Any())
            {
                Business piesAndPints = database.Business.Where(b => b.BusinessName == "Pies & Pints").FirstOrDefault();
                Menu m1 = new Menu("Main Pizza Menu", piesAndPints.BusinessID);
                database.Menu.Add(m1);
                Menu m2 = new Menu("Happy Hour Specials", piesAndPints.BusinessID);
                database.Menu.Add(m2);

                Business bubbleFish = database.Business.Where(b => b.BusinessName == "Bubble Fish").FirstOrDefault();
                Menu m3 = new Menu("Bubble Tea Menu", bubbleFish.BusinessID);
                database.Menu.Add(m3);
                Menu m4 = new Menu("Late Night Snacks", bubbleFish.BusinessID);
                database.Menu.Add(m4);

                Business momoSnacks = database.Business.Where(b => b.BusinessName == "Momo Snack's").FirstOrDefault();
                Menu m5 = new Menu("House Special Dumplings", momoSnacks.BusinessID);
                database.Menu.Add(m5);
                Menu m6 = new Menu("Late Night Munchies", momoSnacks.BusinessID);
                database.Menu.Add(m6);

                Business monarcaTaqueria = database.Business.Where(b => b.BusinessName == "Monarca Taqueria").FirstOrDefault();
                Menu m7 = new Menu("Taco Menu", monarcaTaqueria.BusinessID);
                database.Menu.Add(m7);
                Menu m8 = new Menu("Breakfast Burritos", monarcaTaqueria.BusinessID);
                database.Menu.Add(m8);

                Business theGrind = database.Business.Where(b => b.BusinessName == "The Grind").FirstOrDefault();
                Menu m9 = new Menu("Coffee & Pastries", theGrind.BusinessID);
                database.Menu.Add(m9);
                Menu m10 = new Menu("Lunch Paninis", theGrind.BusinessID);
                database.Menu.Add(m10);

                Business ironHorseTavern = database.Business.Where(b => b.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                Menu m11 = new Menu("Bar Menu", ironHorseTavern.BusinessID);
                database.Menu.Add(m11);
                Menu m12 = new Menu("Weekend Brunch", ironHorseTavern.BusinessID);
                database.Menu.Add(m12);

                Business dirtyBird = database.Business.Where(b => b.BusinessName == "Dirty Bird").FirstOrDefault();
                Menu m13 = new Menu("Chicken Wing Menu", dirtyBird.BusinessID);
                database.Menu.Add(m13);
                Menu m14 = new Menu("Late Night Bites", dirtyBird.BusinessID);
                database.Menu.Add(m14);

                Business freshMint = database.Business.Where(b => b.BusinessName == "Fresh Mint").FirstOrDefault();
                Menu m15 = new Menu("Vegan & Healthy Foods", freshMint.BusinessID);
                database.Menu.Add(m15);
                Menu m16 = new Menu("Smoothies & Salads", freshMint.BusinessID);
                database.Menu.Add(m16);

                Business mountainStateBrewing = database.Business.Where(b => b.BusinessName == "Mountain State Brewing").FirstOrDefault();
                Menu m17 = new Menu("Beer & Brews", mountainStateBrewing.BusinessID);
                database.Menu.Add(m17);
                Menu m18 = new Menu("Pizza & Pretzels", mountainStateBrewing.BusinessID);
                database.Menu.Add(m18);

                Business vonBlaze = database.Business.Where(b => b.BusinessName == "Von Blaze").FirstOrDefault();
                Menu m19 = new Menu("Sandwich Menu", vonBlaze.BusinessID);
                database.Menu.Add(m19);
                Menu m20 = new Menu("Craft Cocktails", vonBlaze.BusinessID);
                database.Menu.Add(m20);

                database.SaveChanges();
            }

            if (!database.Promotion.Any())
            {
                Business piesAndPints = database.Business.Where(b => b.BusinessName == "Pies & Pints").FirstOrDefault();

                Promotion promo = new Promotion("BOGO Pizza", "Buy one pizza, get one 50% off", piesAndPints.BusinessID);
                database.Promotion.Add(promo);

                promo = new Promotion("Free Drink", "Get a free drink with any large pizza", piesAndPints.BusinessID);
                database.Promotion.Add(promo);

                database.SaveChanges();
            }

            // Seed a CollegeStudent and use it for PromoRedemption
            if (!database.CollegeStudent.Any())
            {
                Address firstAddress = database.Address.FirstOrDefault();
                College college = database.College.FirstOrDefault();

                CollegeStudent student = new CollegeStudent(new DateOnly(2001, 5, 5), firstAddress.AID, "John", "Smith", "304-555-1234", "jsmith@email.com", "password", college.CollegeID);
                database.CollegeStudent.Add(student);
                database.SaveChanges();
            }

            // HERE 
            if (!database.PromoRedemption.Any())
            {
                CollegeStudent student = database.CollegeStudent.FirstOrDefault();
                Promotion promo = database.Promotion.FirstOrDefault();

                // PromoRedemption requires:
                //   - GUID (string) => student.Id
                //   - PromoID => promo.PromoID
                PromoRedemption redemption = new PromoRedemption(student.Id, promo.PromoID);
                database.PromoRedemption.Add(redemption);

                database.SaveChanges();
            }

        }
    }
}
