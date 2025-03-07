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

                Business business = new Business("Pies & Pints", "123-123-1234", BusinessType.Restaurant, CuisineType.Italian, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "301 High St").FirstOrDefault();

                business = new Business("Dirty Bird", "123-123-1234", BusinessType.Restaurant, CuisineType.American, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "350 High St").FirstOrDefault();

                business = new Business("Momo Snack's", "123-123-1234", BusinessType.Restaurant, CuisineType.MiddleEastern, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "236 Walnut St").FirstOrDefault();

                business = new Business("Monarca Taqueria", "123-123-1234", BusinessType.Restaurant, CuisineType.Mexican, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "168 Willey St").FirstOrDefault();

                business = new Business("The Grind", "123-123-1234", BusinessType.Restaurant, CuisineType.American, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "140 High St").FirstOrDefault();

                business = new Business("Iron Horse Tavern", "123-123-1234", BusinessType.Restaurant, CuisineType.American, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "376 High St").FirstOrDefault();

                business = new Business("Bubble Fish", "123-123-1234", BusinessType.Restaurant, CuisineType.Taiwanese, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "40 High St").FirstOrDefault();

                business = new Business("Fresh Mint", "123-123-1234", BusinessType.Restaurant, CuisineType.Indian, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "54 Clay St").FirstOrDefault();

                business = new Business("Mountain State Brewing", "123-123-1234", BusinessType.Restaurant, CuisineType.American, address.AID);
                database.Business.Add(business);

                address = database.Address.Where(a => a.Street == "1 Wall St").FirstOrDefault();

                business = new Business("Von Blaze", "123-123-1234", BusinessType.Restaurant, CuisineType.American, address.AID);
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

            if (!database.Schedule.Any())
            {
                // PIES & PINTS
                Business business = database.Business.Where(a => a.BusinessName == "Pies & Pints").FirstOrDefault();
                // Sunday: 11 AM - 9 PM
                Schedule schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11 AM - 10 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11 AM - 10 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();
                
                // DIRTY BIRD
                business = database.Business.Where(a => a.BusinessName == "Dirty Bird").FirstOrDefault();
                // Sunday: Closed
                schedule = new Schedule(DayOfWeek.Sunday, TimeSpan.Zero, TimeSpan.Zero, Schedule.ScheduleType.Business)
                {
                    IsClosed = true
                };
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: Closed
                schedule = new Schedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, Schedule.ScheduleType.Business)
                {
                    IsClosed = true
                };
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 11 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();
                
                // MOMO SNACK'S / MOUNTAIN HALAL RESTAURANT
                business = database.Business.Where(a => a.BusinessName == "Momo Snack's").FirstOrDefault();
                // Sunday: 2 PM - 11 PM
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(14, 00, 00), new TimeSpan(23, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: Closed
                schedule = new Schedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, Schedule.ScheduleType.Business)
                {
                    IsClosed = true
                };
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 5 PM - 12 AM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(17, 00, 00), new TimeSpan(00, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 5 PM - 12 AM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(17, 00, 00), new TimeSpan(00, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 5 PM - 3 AM (next day)
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(17, 00, 00), new TimeSpan(3, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 5 PM - 3 AM (next day)
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(17, 00, 00), new TimeSpan(3, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 5 PM - 3 AM (next day)
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(17, 00, 00), new TimeSpan(3, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();

                // MONARCA TAQUERIA
                business = database.Business.Where(a => a.BusinessName == "Monarca Taqueria").FirstOrDefault();
                // Sunday: Closed
                schedule = new Schedule(DayOfWeek.Sunday, TimeSpan.Zero, TimeSpan.Zero, Schedule.ScheduleType.Business)
                {
                    IsClosed = true
                };
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: 11 AM to 9 PM
                schedule = new Schedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                database.Schedule.Add(schedule);
                // Tuesday: 11 AM to 9 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11 AM to 9 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11 AM to 9 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11 AM to 2 AM (next day)
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(2, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11 AM to 2 AM (next day)
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(2, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();

                // THE GRIND
                business = database.Business.Where(a => a.BusinessName == "The Grind").FirstOrDefault();
                // Sunday: 8 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(8, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: 7 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Monday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 7 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 7 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 7 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 7 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(7, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 8 AM - 4 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(8, 00, 00), new TimeSpan(16, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();

                // IRON HORSE TAVERN
                business = database.Business.Where(a => a.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                // Sunday: 10 AM - 8 PM
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: 11 AM - 8:30 PM
                schedule = new Schedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(20, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11 AM - 10 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11 AM - 10 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();

                // BUBBLE FISH
                business = database.Business.Where(a => a.BusinessName == "Bubble Fish").FirstOrDefault();
                // Sunday: 11:30 AM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: 11:30 AM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Monday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 11:30 AM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11:30 AM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11:30 AM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11:30 AM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11:30 AM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();

                // FRESH MINT (a little silly since they reopen after lunch time)
                // in logic / display will need to aggregate or list both records for each day
                business = database.Business.Where(a => a.BusinessName == "Fresh Mint").FirstOrDefault();
                // Monday: Closed
                schedule = new Schedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, Schedule.ScheduleType.Business)
                {
                    IsClosed = true
                };
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Sunday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11:30 AM - 2:30 PM and 4:30 PM - 9:00 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(16, 30, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11:30 AM - 2:30 PM and 4:30 PM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(16, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11:30 AM - 2:30 PM and 4:30 PM - 9:30 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 30, 00), new TimeSpan(14, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(16, 30, 00), new TimeSpan(21, 30, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();

                // MOUNTAIN STATE BREWING
                business = database.Business.Where(a => a.BusinessName == "Mountain State Brewing").FirstOrDefault();
                // Sunday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Monday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11 AM - 9 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11 AM - 10 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11 AM - 10 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(22, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                database.SaveChanges();

                // VON BLAZE
                // similar to FRESH MINT closing and reopening ...
                // in logic / display will need to aggregate or list both records for each day
                business = database.Business.Where(a => a.BusinessName == "Von Blaze").FirstOrDefault();

                // Sunday: 10 AM - 2 PM
                schedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(10, 00, 00), new TimeSpan(14, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Monday: Closed
                schedule = new Schedule(DayOfWeek.Monday, TimeSpan.Zero, TimeSpan.Zero, Schedule.ScheduleType.Business)
                {
                    IsClosed = true
                };
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Tuesday: 11 AM - 2 PM and 5 PM - 8 PM
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Tuesday, new TimeSpan(17, 00, 00), new TimeSpan(20, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Wednesday: 11 AM - 2 PM and 5 PM - 8 PM
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Wednesday, new TimeSpan(17, 00, 00), new TimeSpan(20, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Thursday: 11 AM - 2 PM and 5 PM - 9 PM
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Thursday, new TimeSpan(17, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Friday: 11 AM - 2 PM and 5 PM - 9 PM
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Friday, new TimeSpan(17, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                // Saturday: 11 AM - 2 PM and 5 PM - 9 PM
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(11, 00, 00), new TimeSpan(14, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);
                schedule = new Schedule(DayOfWeek.Saturday, new TimeSpan(17, 00, 00), new TimeSpan(21, 00, 00), Schedule.ScheduleType.Business);
                schedule.BusinessID = business.BusinessID;
                schedule.Business = business;
                database.Schedule.Add(schedule);

                database.SaveChanges();
            }

            if (!database.College.Any())
            {
                Address address = database.Address.Where(a => a.Street == "1 Campus Dr").FirstOrDefault();
                College college = new College("West Virginia University", "#F6A800", "#003F87", address.AID);  // Gold and Blue hex codes
                college.Address = address;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "123 College Way").FirstOrDefault();
                college = new College("Mountaineer Community College", "#000000", "#FF0000", address.AID); // Black and Red hex codes
                college.Address = address;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "1 John Marshall Dr").FirstOrDefault();
                college = new College("Marshall University", "#007847", "#FFFFFF", address.AID); // Green and White hex codes
                college.Address = address;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "301 N King St").FirstOrDefault();
                college = new College("Shepherd University", "#003B5C", "#FDBB30", address.AID); // Blue and Gold hex codes
                college.Address = address;
                database.College.Add(college);

                address = database.Address.Where(a => a.Street == "100 Vermillion St").FirstOrDefault();
                college = new College("Concord University", "#9E2A2F", "#D1D3D4", address.AID); // Maroon and Gray hex codes
                college.Address = address;
                database.College.Add(college);

                database.SaveChanges();
            }

            // Seed Some Events (linked to Colleges; possibly link to multiple Businesses)
            if (!database.Event.Any())
            {
                // Retrieve Colleges
                College wvu = database.College.Where(c => c.CollegeName == "West Virginia University").FirstOrDefault();
                // College mcc = database.College.Where(c => c.CollegeName == "Mountaineer Community College").FirstOrDefault();
                // College mu = database.College.Where(c => c.CollegeName == "Marshall University").FirstOrDefault(); 

                // Retrieve some Businesses
                // Business piesAndPints = database.Business.Where(b => b.BusinessName == "Pies & Pints").FirstOrDefault();
                Business ironHorse = database.Business.Where(b => b.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                Business bubbleFish = database.Business.Where(b => b.BusinessName == "Bubble Fish").FirstOrDefault();

                // Create a few Events for WVU
                Event e1 = new Event("WVU Homecoming Celebration", "This is the details for WVU Homecoming.");
                e1.CollegeID = wvu.CollegeID;
                e1.Address = wvu.Address;
                database.Event.Add(e1);

                Event e2 = new Event("Spring Fling", "This is the details.");
                e2.BusinessID = ironHorse.BusinessID;
                e2.Address = ironHorse.Address;
                database.Event.Add(e2);

                // One Event for MCC
                Event e3 = new Event("MCC Summer Fest", "This is the details.");
                e3.BusinessID = bubbleFish.BusinessID;
                e3.Address = bubbleFish.Address;
                database.Event.Add(e3);

                database.SaveChanges();
            }

            // Seed a CollegeStudent and use it for PromoRedemption
            if (!database.CollegeStudent.Any())
            {
                Address firstAddress = database.Address.FirstOrDefault();
                College college = database.College.FirstOrDefault();

                CollegeStudent student = new CollegeStudent(new DateOnly(2001, 5, 5), firstAddress.AID, "John", "Smith", "304-555-1234", "jsmith@email.com", "password", college.CollegeID);
                database.CollegeStudent.Add(student);
                college.CollegeID = student.CollegeID;
                database.SaveChanges();
            }

            // each Review references an existing Event
            if (!database.Review.Any())
            {
                Event homecoming = database.Event.Where(ev => ev.EventName == "WVU Homecoming Celebration").FirstOrDefault();
                CollegeStudent student = database.CollegeStudent.Where(c => c.LastName == "Smith").FirstOrDefault();
                Review review = new Review(ReviewRating.Four, "Amazing event! Had a blast!", DateTime.Now, student.Id);
                review.EventID = homecoming.EventID;
                review.Id = student.Id;
                database.Review.Add(review);

                review = new Review(ReviewRating.Five, "Very fun, but a bit crowded.", DateTime.Now.AddHours(-2),student.Id);
                review.EventID = homecoming.EventID;
                database.Review.Add(review);

                Event springFling = database.Event.Where(ev => ev.EventName == "Spring Fling").FirstOrDefault();
                review = new Review(ReviewRating.Five, "It was okay, needed more vendors.", DateTime.Now.AddDays(-1), student.Id);
                review.EventID = springFling.EventID;
                review.BusinessID = review.BusinessID;
                database.Review.Add(review);

                database.SaveChanges();
            }

            // Seed Menus for some Businesses
            if (!database.MenuItem.Any())
            {
                Business piesAndPints = database.Business.Where(b => b.BusinessName == "Pies & Pints").FirstOrDefault();
                MenuItem m1 = new MenuItem(MenuItemType.Lunch, "Pizza", "This is pizza.", 12.99, piesAndPints.BusinessID);
                database.MenuItem.Add(m1);
                MenuItem m2 = new MenuItem(MenuItemType.Alcoholic, "Beer", "This is beer. 21+", 2.99, piesAndPints.BusinessID);
                database.MenuItem.Add(m2);

                Business bubbleFish = database.Business.Where(b => b.BusinessName == "Bubble Fish").FirstOrDefault();
                MenuItem m3 = new MenuItem(MenuItemType.Dessert, "Bubble Tea Menu", "This is bubble tea.", 5.99, bubbleFish.BusinessID);
                database.MenuItem.Add(m3);
                MenuItem m4 = new MenuItem(MenuItemType.Dessert, "Late Night Snacks", "Tasty late night snacks.", 7.99, bubbleFish.BusinessID);
                database.MenuItem.Add(m4);

                Business momoSnacks = database.Business.Where(b => b.BusinessName == "Momo Snack's").FirstOrDefault();
                MenuItem m5 = new MenuItem(MenuItemType.Appetizer, "House Special Dumplings", "Signature dumplings.", 8.99, momoSnacks.BusinessID);
                database.MenuItem.Add(m5);
                MenuItem m6 = new MenuItem(MenuItemType.Dessert, "Late Night Munchies", "Snacks for the late hours.", 6.99, momoSnacks.BusinessID);
                database.MenuItem.Add(m6);

                Business monarcaTaqueria = database.Business.Where(b => b.BusinessName == "Monarca Taqueria").FirstOrDefault();
                MenuItem m7 = new MenuItem(MenuItemType.Lunch, "Taco Menu", "Authentic tacos.", 10.99, monarcaTaqueria.BusinessID);
                database.MenuItem.Add(m7);
                MenuItem m8 = new MenuItem(MenuItemType.Lunch, "Breakfast Burritos", "Hearty breakfast burritos.", 9.99, monarcaTaqueria.BusinessID);
                database.MenuItem.Add(m8);

                Business theGrind = database.Business.Where(b => b.BusinessName == "The Grind").FirstOrDefault();
                MenuItem m9 = new MenuItem(MenuItemType.Breakfast, "Coffee & Pastries", "Freshly brewed coffee and pastries.", 4.99, theGrind.BusinessID);
                database.MenuItem.Add(m9);
                MenuItem m10 = new MenuItem(MenuItemType.Lunch, "Lunch Paninis", "Paninis for lunch.", 7.99, theGrind.BusinessID);
                database.MenuItem.Add(m10);

                Business ironHorseTavern = database.Business.Where(b => b.BusinessName == "Iron Horse Tavern").FirstOrDefault();
                MenuItem m11 = new MenuItem(MenuItemType.Alcoholic, "Bar Menu", "Menu for the bar.", 11.99, ironHorseTavern.BusinessID);
                database.MenuItem.Add(m11);
                MenuItem m12 = new MenuItem(MenuItemType.Breakfast, "Weekend Brunch", "Brunch for weekends.", 12.99, ironHorseTavern.BusinessID);
                database.MenuItem.Add(m12);

                Business dirtyBird = database.Business.Where(b => b.BusinessName == "Dirty Bird").FirstOrDefault();
                MenuItem m13 = new MenuItem(MenuItemType.Lunch, "Chicken Wing Menu", "Delicious chicken wings.", 9.99, dirtyBird.BusinessID);
                database.MenuItem.Add(m13);
                MenuItem m14 = new MenuItem(MenuItemType.Dessert, "Late Night Bites", "Bites for the late night.", 5.99, dirtyBird.BusinessID);
                database.MenuItem.Add(m14);

                Business freshMint = database.Business.Where(b => b.BusinessName == "Fresh Mint").FirstOrDefault();
                MenuItem m15 = new MenuItem(MenuItemType.Vegan, "Vegan & Healthy Foods", "Fresh vegan options.", 10.99, freshMint.BusinessID);
                database.MenuItem.Add(m15);
                MenuItem m16 = new MenuItem(MenuItemType.Lunch, "Smoothies & Salads", "Healthy smoothies and salads.", 6.99, freshMint.BusinessID);
                database.MenuItem.Add(m16);

                Business mountainStateBrewing = database.Business.Where(b => b.BusinessName == "Mountain State Brewing").FirstOrDefault();
                MenuItem m17 = new MenuItem(MenuItemType.Alcoholic, "Beer & Brews", "Beer and brews.", 8.99, mountainStateBrewing.BusinessID);
                database.MenuItem.Add(m17);
                MenuItem m18 = new MenuItem(MenuItemType.Lunch, "Pizza & Pretzels", "Pizza and pretzels combo.", 9.99, mountainStateBrewing.BusinessID);
                database.MenuItem.Add(m18);

                Business vonBlaze = database.Business.Where(b => b.BusinessName == "Von Blaze").FirstOrDefault();
                MenuItem m19 = new MenuItem(MenuItemType.Lunch, "Sandwich Menu", "Fresh sandwiches.", 7.99, vonBlaze.BusinessID);
                database.MenuItem.Add(m19);
                MenuItem m20 = new MenuItem(MenuItemType.Alcoholic, "Craft Cocktails", "Handcrafted cocktails.", 6.99, vonBlaze.BusinessID);
                database.MenuItem.Add(m20);

                database.SaveChanges();
            }

            if (!database.Promotion.Any())
            {
                Business piesAndPints = database.Business.Where(b => b.BusinessName == "Pies & Pints").FirstOrDefault();

                Promotion promo = new Promotion("BOGO Pizza", "Buy one pizza, get one 50% off", 50, 25, new DateTime(2025, 3, 1, 12, 00, 00), new DateTime(2025, 4, 1, 12, 00, 00), piesAndPints.BusinessID);
                database.Promotion.Add(promo);

                promo = new Promotion("Free Drink", "Get a free drink with any large pizza", 100, 25, new DateTime(2025, 3, 1, 12, 00, 00), new DateTime(2025, 4, 1, 12, 00, 00), piesAndPints.BusinessID);
                database.Promotion.Add(promo);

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
                PromoRedemption redemption = new PromoRedemption(DateTime.Now.AddDays(30) ,student.Id, promo.PromoID);
                database.PromoRedemption.Add(redemption);

                database.SaveChanges();
            }
        }
    }
}
