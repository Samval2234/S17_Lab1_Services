using Microsoft.AspNetCore.Mvc;
using ZombieParty.Models;
using ZombieParty.Services;
using ZombieParty.Utility;
using ZombieParty.ViewModels;

namespace ZombieParty.Controllers
{
    public class ZombieTypeController : Controller
    {
        private IZombieTypeService _serviceZT { get; set; }
        private IZombieService _serviceZ { get; set; }

        // Le contrôleur ne reçoit plus le DbContext : seulement les services
        public ZombieTypeController(IZombieTypeService serviceZT, IZombieService serviceZ)
        {
            _serviceZT = serviceZT;
            _serviceZ = serviceZ;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _serviceZT.GetAllAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            ZombieType? zombieType = await _serviceZT.GetByIdAsync(id);
            if (zombieType == null)
            {
                return NotFound();
            }

            var zombies = await _serviceZ.GetAllByZombieTypeAsync(id);

            ZombieTypeVM zombieTypeVM = new()
            {
                ZombieType = zombieType,
                ZombiesList = zombies,
                ZombiesCount = zombies.Count,
                // Average() plante sur une liste vide : on met 0 s'il n'y a aucun zombie
                PointsAverage = zombies.Any() ? zombies.Average(p => p.Point) : 0
            };

            return View(zombieTypeVM);
        }

        //GET CREATE
        public IActionResult Create()
        {
            return View();
        }

        //POST CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZombieType zombieType)
        {
            if (ModelState.IsValid)
            {
                // CreateAsync fait déjà le SaveChangesAsync
                await _serviceZT.CreateAsync(zombieType);
                TempData[AppConstants.Success] = $"{zombieType.TypeName} zombie type added";
                return this.RedirectToAction("Index");
            }

            return this.View(zombieType);
        }

        //GET EDIT
        public async Task<IActionResult> Edit(int id)
        {
            ZombieType? zombieType = await _serviceZT.GetByIdAsync(id);
            if (zombieType == null)
            {
                return NotFound();
            }

            return View(zombieType);
        }

        //POST EDIT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ZombieType zombieType)
        {
            if (ModelState.IsValid)
            {
                await _serviceZT.EditAsync(zombieType);
                TempData[AppConstants.Success] = $"ZombieType {zombieType.TypeName} has been modified";
                return this.RedirectToAction("Index");
            }

            return View(zombieType);
        }

        //GET DELETE
        public async Task<IActionResult> Delete(int id)
        {
            ZombieType? zombieType = await _serviceZT.GetByIdAsync(id);
            if (zombieType == null)
            {
                return NotFound();
            }

            return View(zombieType);
        }

        //POST DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            ZombieType? zombieType = await _serviceZT.GetByIdAsync(id);
            if (zombieType == null)
            {
                return NotFound();
            }

            // Appelle le DeleteAsync "override" de ZombieTypeService :
            // supprime, OU rend indisponible si des zombies l'utilisent encore
            await _serviceZT.DeleteAsync(id);
            TempData[AppConstants.Success] = $"ZombieType {zombieType.TypeName} has been removed";
            return RedirectToAction("Index");
        }
    }
}
