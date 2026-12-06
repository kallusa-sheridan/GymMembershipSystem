using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMembershipSystemTest.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IMemberService _memberService;
        private readonly IPersonalTrainerService _trainerService;
        private readonly ILocationService _locationService;

        public AppointmentController(
            IAppointmentService appointmentService,
            IMemberService memberService,
            IPersonalTrainerService trainerService,
            ILocationService locationService)
        {
            _appointmentService = appointmentService;
            _memberService = memberService;
            _trainerService = trainerService;
            _locationService = locationService;
        }

        // GET: Appointment?status=Scheduled
        public async Task<IActionResult> Index(AppointmentStatus? status)
        {
            ViewData["StatusFilter"] = new SelectList(Enum.GetValues<AppointmentStatus>(), status);
            return View(await _appointmentService.GetAllAppointmentsAsync(status));
        }

        // GET: Appointment/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _appointmentService.GetAppointmentByIdAsync(id.Value);
            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // GET: Appointment/Create?memberId=5
        public async Task<IActionResult> Create(int? memberId)
        {
            var appointment = new Appointment
            {
                MemberId = memberId ?? 0,
                AppointmentDate = DateTime.Today.AddDays(1).AddHours(9)
            };
            await PopulateDropDownListsAsync(appointment);
            return View(appointment);
        }

        // POST: Appointment/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MemberId,PersonalTrainerId,LocationId,AppointmentDate")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _appointmentService.BookAppointmentAsync(appointment);
                    TempData["SuccessMessage"] = $"Appointment booked for {appointment.AppointmentDate:g}.";
                    return RedirectToAction(nameof(Details), new { id = appointment.Id });
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await PopulateDropDownListsAsync(appointment);
            return View(appointment);
        }

        // GET: Appointment/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _appointmentService.GetAppointmentByIdAsync(id.Value);
            if (appointment == null)
            {
                return NotFound();
            }
            await PopulateDropDownListsAsync(appointment);
            return View(appointment);
        }

        // POST: Appointment/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MemberId,PersonalTrainerId,LocationId,AppointmentDate")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var updatedAppointment = await _appointmentService.RescheduleAppointmentAsync(id, appointment);
                    if (updatedAppointment == null)
                    {
                        return NotFound();
                    }
                    TempData["SuccessMessage"] = $"Appointment moved to {updatedAppointment.AppointmentDate:g}.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await PopulateDropDownListsAsync(appointment);
            return View(appointment);
        }

        // GET: Appointment/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _appointmentService.GetAppointmentByIdAsync(id.Value);
            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // POST: Appointment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _appointmentService.DeleteAppointmentAsync(id);
                TempData["SuccessMessage"] = "Appointment deleted.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Appointment/Complete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            try
            {
                await _appointmentService.CompleteAppointmentAsync(id);
                TempData["SuccessMessage"] = "Appointment marked as completed.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Appointment/NoShow/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NoShow(int id)
        {
            try
            {
                await _appointmentService.MarkNoShowAsync(id);
                TempData["SuccessMessage"] = "Appointment marked as a no-show.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Appointment/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _appointmentService.CancelAppointmentAsync(id);
                TempData["SuccessMessage"] = "Appointment cancelled.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        //fill the dropdowns (only active members)
        private async Task PopulateDropDownListsAsync(Appointment appointment)
        {
            ViewData["MemberId"] = new SelectList(await _memberService.GetActiveMembersAsync(), "Id", "Name", appointment.MemberId);
            ViewData["PersonalTrainerId"] = new SelectList(await _trainerService.GetAllTrainersAsync(), "Id", "Name", appointment.PersonalTrainerId);
            ViewData["LocationId"] = new SelectList(await _locationService.GetAllLocationsAsync(), "Id", "DisplayName", appointment.LocationId);
        }
    }
}
