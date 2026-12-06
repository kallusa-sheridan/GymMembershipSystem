using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMembershipSystemTest.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // GET: Member
        public async Task<IActionResult> Index()
        {
            return View(await _memberService.GetAllMembersAsync());
        }

        // GET: Member/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _memberService.GetMemberDetailsAsync(id.Value);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        // GET: Member/Create
        public IActionResult Create()
        {
            ViewData["MembershipTypes"] = new SelectList(Enum.GetValues<MembershipType>());
            return View(new Member());
        }

        // POST: Member/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,MembershipType,JoinDate")] Member member)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _memberService.AddMemberAsync(member);
                    TempData["SuccessMessage"] = $"{member.Name} joined as a {member.MembershipType} member ({member.Fee:C}/month).";
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            ViewData["MembershipTypes"] = new SelectList(Enum.GetValues<MembershipType>(), member.MembershipType);
            return View(member);
        }

        // GET: Member/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
            {
                return NotFound();
            }
            ViewData["MembershipTypes"] = new SelectList(Enum.GetValues<MembershipType>(), member.MembershipType);
            return View(member);
        }

        // POST: Member/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,MembershipType,JoinDate")] Member member)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var updatedMember = await _memberService.UpdateMemberAsync(id, member);
                    if (updatedMember == null)
                    {
                        return NotFound();
                    }
                    TempData["SuccessMessage"] = $"{updatedMember.Name} was updated.";
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            ViewData["MembershipTypes"] = new SelectList(Enum.GetValues<MembershipType>(), member.MembershipType);
            return View(member);
        }

        // GET: Member/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _memberService.DeleteMemberAsync(id);
                TempData["SuccessMessage"] = "Member deleted.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Member/Freeze/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Freeze(int id)
        {
            try
            {
                var cancelledAppointments = await _memberService.FreezeMembershipAsync(id);
                TempData["SuccessMessage"] = $"Membership frozen. {cancelledAppointments} upcoming appointment(s) were cancelled.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Member/Reactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            try
            {
                await _memberService.ReactivateMembershipAsync(id);
                TempData["SuccessMessage"] = "Membership reactivated.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Member/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var cancelledAppointments = await _memberService.CancelMembershipAsync(id);
                TempData["SuccessMessage"] = $"Membership cancelled. {cancelledAppointments} upcoming appointment(s) were cancelled.";
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
