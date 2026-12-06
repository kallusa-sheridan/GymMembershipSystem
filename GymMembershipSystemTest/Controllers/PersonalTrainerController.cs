using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymMembershipSystemTest.Controllers
{
    public class PersonalTrainerController : Controller
    {
        private readonly IPersonalTrainerService _trainerService;

        public PersonalTrainerController(IPersonalTrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        // GET: PersonalTrainer
        public async Task<IActionResult> Index()
        {
            return View(await _trainerService.GetAllTrainersAsync());
        }

        // GET: PersonalTrainer/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personalTrainer = await _trainerService.GetTrainerDetailsAsync(id.Value);
            if (personalTrainer == null)
            {
                return NotFound();
            }

            return View(personalTrainer);
        }

        // GET: PersonalTrainer/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PersonalTrainer/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,SessionFee")] PersonalTrainer personalTrainer)
        {
            if (ModelState.IsValid)
            {
                await _trainerService.AddTrainerAsync(personalTrainer);
                TempData["SuccessMessage"] = $"{personalTrainer.Name} was added.";
                return RedirectToAction(nameof(Index));
            }
            return View(personalTrainer);
        }

        // GET: PersonalTrainer/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personalTrainer = await _trainerService.GetTrainerByIdAsync(id.Value);
            if (personalTrainer == null)
            {
                return NotFound();
            }
            return View(personalTrainer);
        }

        // POST: PersonalTrainer/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,SessionFee")] PersonalTrainer personalTrainer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var updatedTrainer = await _trainerService.UpdateTrainerAsync(id, personalTrainer);
                    if (updatedTrainer == null)
                    {
                        return NotFound();
                    }
                    TempData["SuccessMessage"] = $"{updatedTrainer.Name} was updated.";
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(personalTrainer);
        }

        // GET: PersonalTrainer/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personalTrainer = await _trainerService.GetTrainerByIdAsync(id.Value);
            if (personalTrainer == null)
            {
                return NotFound();
            }

            return View(personalTrainer);
        }

        // POST: PersonalTrainer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _trainerService.DeleteTrainerAsync(id);
                TempData["SuccessMessage"] = "Trainer deleted.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
