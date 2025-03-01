using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SP24ClassGroup01;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Models.Controllers
{
    public class BusinessScheduleController : Controller
    {
        private IBusinessScheduleRepo iBusinessScheduleRepo;

        public BusinessScheduleController(IBusinessScheduleRepo businessScheduleRepo)
        {
            this.iBusinessScheduleRepo = businessScheduleRepo;
        }
        // get edit method for old viewmodel
        //[HttpGet]
        //public IActionResult EditBusinessSchedule(int businessScheduleID)
        //{
        //    BusinessSchedule businessSchedule = this.iBusinessScheduleRepo.FindBusinessSchedule(businessScheduleID);

        //    BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel();
        //    viewModel.BusinessID = businessSchedule.BusinessID;
        //    viewModel.BSID = businessSchedule.BSID;
        //    viewModel.OpenTime = businessSchedule.OpenTime;
        //    viewModel.CloseTime = businessSchedule.CloseTime;
        //    viewModel.IsClosed = businessSchedule.IsClosed;

        //    return View(viewModel);
        //}
        // post edit method for old viewmodel
        //[HttpPost]
        //public IActionResult EditBusinessSchedule(BusinessScheduleViewModel viewModel) 
        //{
        //    if(ModelState.IsValid) 
        //    {
        //        BusinessSchedule businessSchedule = this.iBusinessScheduleRepo.FindBusinessSchedule(viewModel.BSID.Value);

        //        businessSchedule.OpenTime = viewModel.OpenTime;
        //        businessSchedule.CloseTime = viewModel.CloseTime;
        //        businessSchedule.IsClosed = viewModel.IsClosed;

        //        this.iBusinessScheduleRepo.EditBusinessSchedule(businessSchedule);
        //        //Change Redirect to BusinessDetails when BusinessDetails done
        //        return RedirectToAction("ShowBusinessDetails", "Business", new {businessID = viewModel.BusinessID});
        //    }
        //    else
        //    {
        //        return View(viewModel);
        //    }

        //}

        [HttpGet]
        public IActionResult EditBusinessDaySchedule(int businessId, int day)
        {
            //DayOfWeek is saved as an int 0-6 in db, need to convert back to enum
            DayOfWeek dayEnum = (DayOfWeek)day;  // convert int to enum
            // Retrieve all schedules for this business and day.
            // (Assume iBusinessScheduleRepo.GetSchedulesForDay is implemented.)
            List<BusinessSchedule> schedules = this.iBusinessScheduleRepo.GetSchedulesForDay(businessId, dayEnum);

            // Create the view model for this day, taking in the provided business id and day that is attempting to be edited
            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel
            {
                BusinessID = businessId,
                DayOfWeek = dayEnum
            };

            // For each schedule record, create a corresponding shift.
            foreach (BusinessSchedule sched in schedules)
            {
                ShiftViewModel shift = new ShiftViewModel { BSID = sched.BSID, OpenTime = sched.OpenTime, CloseTime = sched.CloseTime, IsClosed = sched.IsClosed };
                viewModel.Shifts.Add(shift);
            }

            // If there are no schedules, you can pre-populate with one blank shift:
            if (!viewModel.Shifts.Any())
            {
                viewModel.Shifts.Add(new ShiftViewModel());
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult EditBusinessDaySchedule(BusinessScheduleViewModel viewModel)
        {
            // Remove validation errors for shifts marked as deleted
            // This fixes bug when trying to remove shifts, when trying to save it still requiring open/close time
            for (int i = 0; i < viewModel.Shifts.Count; i++)
            {
                if (viewModel.Shifts[i].IsDeleted)
                {
                    ModelState.Remove($"Shifts[{i}].OpenTime");
                    ModelState.Remove($"Shifts[{i}].CloseTime");
                }
            }

            if (ModelState.IsValid)
            {
                // iterate through existing shifts for current business
                foreach (ShiftViewModel shift in viewModel.Shifts)
                {
                    //if dom flag is set for deleting / viewmodel IsDeleted bool is set to true 
                    if (shift.IsDeleted)
                    {
                        // If this shift exists in the database
                        if (shift.BSID.HasValue)
                        {
                            // remove it
                            this.iBusinessScheduleRepo.DeleteBusinessSchedule(shift.BSID.Value);
                        }
                        // Skip for this shift if delete flag is set
                        continue;
                    }

                    if (shift.BSID.HasValue)
                    {
                        // Update existing shift.
                        BusinessSchedule existing = this.iBusinessScheduleRepo.FindBusinessSchedule(shift.BSID.Value);
                        if (existing != null)
                        {
                            existing.OpenTime = shift.OpenTime;
                            existing.CloseTime = shift.CloseTime;
                            existing.IsClosed = shift.IsClosed;
                            this.iBusinessScheduleRepo.EditBusinessSchedule(existing);
                        }
                    }
                    else
                    {
                        // setting shift info / data
                        BusinessSchedule newSchedule = new BusinessSchedule
                        {
                            BusinessID = viewModel.BusinessID,
                            DayOfWeek = viewModel.DayOfWeek,
                            OpenTime = shift.OpenTime,
                            CloseTime = shift.CloseTime,
                            IsClosed = shift.IsClosed
                        };
                        // Add new shift / schedule for specified day 
                        this.iBusinessScheduleRepo.AddBusinessSchedule(newSchedule);
                    }
                }
                // redirect to business details page of business that was just updated / edited 
                return RedirectToAction("ShowBusinessDetails", "Business", new { businessID = viewModel.BusinessID });
            }
            // if something goes wrong
            else
            {
                return View(viewModel);
            }
        }

        [HttpPost]
        public IActionResult AddBusinessSchedule(BusinessScheduleViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // For each shift in the view model
                foreach (var shift in viewModel.Shifts)
                {
                    // setting new BusinessSchedule info / data
                    BusinessSchedule schedule = new BusinessSchedule
                    {
                        BusinessID = viewModel.BusinessID,
                        DayOfWeek = viewModel.DayOfWeek,
                        OpenTime = shift.OpenTime,
                        CloseTime = shift.CloseTime,
                        IsClosed = shift.IsClosed
                    };
                    // Add new shift / schedule for specified day 
                    iBusinessScheduleRepo.AddBusinessSchedule(schedule);
                }
                // redirect to business details page of business that was just added 
                return RedirectToAction("ShowBusinessDetails", "Business", new { businessID = viewModel.BusinessID });
            }
            // if something goes wrong
            else
            {
                return View(viewModel);
            }
        }

    }
}
