using _111316118.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace _111316118.Controllers
{
    public class PatientsController : Controller
    {
        private readonly AppDbContext _context;

        public PatientsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var patients = _context.Patients.ToList();
            return View(patients);
        }

        public IActionResult Details(string id)
        {
            var patient = _context.Patients.Include(p => p.Bloodtests).Include(p => p.Urinetests).FirstOrDefault(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // 手動設定實體狀態為 Added
                    _context.Entry(patient).State = EntityState.Added;

                    // 將模型添加到 DbContext 中
                    _context.Patients.Add(patient);

                    // 儲存變更到資料庫
                    _context.SaveChanges();

                    // 重定向到列表頁面
                    return RedirectToAction("Index");
                }

                // 如果模型驗證失敗，返回帶有錯誤的 Create 頁面
                return View(patient);
            }
            catch (Exception ex)
            {
                // 記錄異常
                Console.WriteLine(ex.Message);

                // 返回帶有錯誤的 Create 頁面
                return View(patient);
            }
        }



        public IActionResult Edit(string id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        [HttpPost]
        public IActionResult Edit(Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(patient).State = EntityState.Modified;
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(patient);
        }

        public IActionResult Delete(string id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            var patient = _context.Patients.Find(id);

            if (patient != null)
            {
                _context.Patients.Remove(patient);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult FindPatient()
        {
            return View(new PatientSearchViewModel());
        }

        [HttpPost]
        public IActionResult FindPatient(PatientSearchViewModel model)
        {
            var query = _context.Patients.AsQueryable();

            if (!string.IsNullOrEmpty(model.PatientId))
            {
                query = query.Where(p => p.PatientId.Contains(model.PatientId));
            }

            if (!string.IsNullOrEmpty(model.Name))
            {
                query = query.Where(p => p.Name.Contains(model.Name));
            }

            if (!string.IsNullOrEmpty(model.Birthday))
            {
                // Convert string to DateTime and truncate time
                DateTime searchDate = DateTime.Parse(model.Birthday);
                query = query.Where(p => p.Birthday.Date == searchDate.Date);
            }

            if (!string.IsNullOrEmpty(model.Gender))
            {
                query = query.Where(p => p.Gender.Contains(model.Gender));
            }

            if (!string.IsNullOrEmpty(model.PhoneNumber))
            {
                query = query.Where(p => p.PhoneNumber.Contains(model.PhoneNumber));
            }

            model.Patients = query.ToList();
            return View(model);
        }
    }
}
