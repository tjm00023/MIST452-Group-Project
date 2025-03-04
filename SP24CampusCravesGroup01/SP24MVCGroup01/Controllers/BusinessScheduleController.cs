using Microsoft.AspNetCore.Mvc;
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

        [HttpGet]
        public IActionResult EditBusinessSchedule(int businessId, int day)
        {
            //DayOfWeek is saved as an int 0-6 in db, need to convert back to enum
            DayOfWeek dayEnum = (DayOfWeek)day;  // convert int to enum
            // Retrieve all schedules for this business and day.
            List<BusinessSchedule> schedules = this.iBusinessScheduleRepo.GetSchedulesForDay(businessId, dayEnum);

            // Create the view model for this day, taking in the provided business id and day that is attempting to be edited
            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel();
            viewModel.BusinessID = businessId;
            viewModel.DayOfWeek = dayEnum;

            // For each schedule record, create a corresponding shift.
            foreach (BusinessSchedule schedule in schedules)
            {
                ShiftViewModel shift = new ShiftViewModel();
                shift.BSID = schedule.BSID;
                shift.OpenTime = schedule.OpenTime;
                shift.CloseTime = schedule.CloseTime;
                shift.IsClosed = schedule.IsClosed;
                viewModel.Shifts.Add(shift);
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult EditBusinessSchedule(BusinessScheduleViewModel viewModel)
        {
            // This fixes bug when trying to remove shifts, trying to save it the form still asking for an open/close time
            for (int i = 0; i < viewModel.Shifts.Count; i++)
            {
                if (viewModel.Shifts[i].IsDeleted)
                {
                    ModelState.Remove($"Shifts[{i}].OpenTime");
                    ModelState.Remove($"Shifts[{i}].CloseTime");
                }
            }

            if (viewModel.Shifts.All(s => s.IsDeleted))
            {
                // display error if user tries to delete the last shift of a day without any other shifts
                // or else that day would be removed from the ShowBusinessDetails page
                ModelState.AddModelError("Shifts[0].OpenTime", "You cannot delete the only shift for a day. Please leave at least one shift or modify the existing shift.");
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
                        // Update existing shift if shift already exists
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
                        // setting shift info / data if shift did not exist previously 
                        BusinessSchedule newSchedule = new BusinessSchedule();
                        newSchedule.BusinessID = viewModel.BusinessID;
                        newSchedule.DayOfWeek = viewModel.DayOfWeek;
                        newSchedule.OpenTime = shift.OpenTime;
                        newSchedule.CloseTime = shift.CloseTime;
                        newSchedule.IsClosed = shift.IsClosed;
                        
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

        //[HttpPost]
        //public IActionResult AddBusinessSchedule(BusinessScheduleViewModel viewModel)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // For each shift in the view model
        //        foreach (var shift in viewModel.Shifts)
        //        {
        //            // setting new BusinessSchedule info / data
        //            BusinessSchedule schedule = new BusinessSchedule();
        //            viewModel.BusinessID = schedule.BusinessID;
        //            viewModel.DayOfWeek = schedule.DayOfWeek;
        //            shift.OpenTime = schedule.OpenTime;
        //            shift.CloseTime = schedule.CloseTime;
        //            shift.IsClosed = schedule.IsClosed;

        //            // Add new shift / schedule for specified day 
        //            iBusinessScheduleRepo.AddBusinessSchedule(schedule);
        //        }
        //        // redirect to business details page of business that was just added 
        //        return RedirectToAction("ShowBusinessDetails", "Business", new { businessID = viewModel.BusinessID });
        //    }
        //    // if something goes wrong
        //    else
        //    {
        //        return View(viewModel);
        //    }
        //}
    }
}
