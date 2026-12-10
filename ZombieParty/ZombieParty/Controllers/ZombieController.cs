using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZombieParty.Models;
using ZombieParty.Models.Data;
using ZombieParty.Services;
using ZombieParty.Utility;
using ZombieParty.ViewModels;

namespace ZombieParty.Controllers
{
    public class ZombieController : Controller
    {
        private ZombiePartyDbContext _baseDonnees { get; set; }
        private readonly IWebHostEnvironment _webHostEnvironment;
        private IZombieService _serviceZ { get; set; }
        private IZombieTypeService _serviceZT { get; set; }

        // Les services sont injectés EN PLUS du DbContext (encore utilisé par StrongestZombies et Delete)
        public ZombieController(ZombiePartyDbContext baseDonnees, IWebHostEnvironment webHostEnvironment,
                                IZombieService serviceZ, IZombieTypeService serviceZT)
        {
            _baseDonnees = baseDonnees;
            _webHostEnvironment = webHostEnvironment;
            _serviceZ = serviceZ;
            _serviceZT = serviceZT;
        }

        public async Task<IActionResult> Index()
        {
            IReadOnlyList<Zombie> zombiesList = await _serviceZ.GetAllIndexAsync();
            return View(zombiesList);
        }

        public async Task<IActionResult> StrongestZombies()
        {
            List<Zombie> zombiesList = await _baseDonnees.Zombies.Where(z => z.Point >= 8).OrderBy(z => z.Name).Include(z => z.ZombieType).ToListAsync();

            return View(zombiesList);
        }

        public async Task<IActionResult> Delete(int id)
        {
            Zombie? zombie = await _baseDonnees.Zombies.Include(z => z.ZombieType).FirstOrDefaultAsync(z => z.Id == id);
            if (zombie == null)
            {
                return NotFound();
            }

            return View(zombie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            Zombie? zombie = await _serviceZ.GetByIdAsync(id);
            if (zombie == null)
            {
                return NotFound();
            }

            await _serviceZ.DeleteAsync(id);
            TempData[AppConstants.Success] = $"Zombie {zombie.Name} terminated";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            ZombieVM zombieVM = new ZombieVM();
            zombieVM.Zombie = await _serviceZ.GetByIdAsync(id);
            if (zombieVM.Zombie == null)
            {
                return NotFound();
            }
            zombieVM.ZombieTypeSelectList = _serviceZT.ListZombieTypeDisponible();

            return View(zombieVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ZombieVM zombieVM)
        {
            //Si le modèle est valide le zombie est modifié et nous sommes redirigé vers index.
            if (ModelState.IsValid)
            {
                string? newImage = SaveUploadedImage();
                // Pas de nouveau fichier : on garde l'ancienne image (champ caché OldImage)
                zombieVM.Zombie.Image = newImage ?? zombieVM.OldImage ?? "";

                await _serviceZ.EditAsync(zombieVM.Zombie);
                TempData[AppConstants.Success] = $"Zombie {zombieVM.Zombie.Name} has been modified";
                return this.RedirectToAction("Index");
            }
            zombieVM.ZombieTypeSelectList = _serviceZT.ListZombieTypeDisponible();

            return View(zombieVM);
        }

        public IActionResult Create()
        {
            ZombieVM zombieVM = new ZombieVM();
            zombieVM.ZombieTypeSelectList = _serviceZT.ListZombieTypeDisponible();

            return View(zombieVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZombieVM zombieVM)
        {
            // Nom unique : on refuse un nom déjà présent dans la BD
            if (_serviceZ.ZombieNameExist(zombieVM.Zombie.Name))
            {
                TempData[AppConstants.Error] = $"Zombie {zombieVM.Zombie.Name} already exists.";
                zombieVM.ZombieTypeSelectList = _serviceZT.ListZombieTypeDisponible();
                return View(zombieVM);
            }

            //Si le modèle est valide le zombie est ajouté et nous sommes redirigé vers index.
            if (ModelState.IsValid)
            {
                zombieVM.Zombie.Image = SaveUploadedImage() ?? "";

                // CreateAsync fait déjà le SaveChangesAsync
                await _serviceZ.CreateAsync(zombieVM.Zombie);
                TempData[AppConstants.Success] = $"Zombie {zombieVM.Zombie.Name} added";
                return this.RedirectToAction("Index");
            }
            zombieVM.ZombieTypeSelectList = _serviceZT.ListZombieTypeDisponible();

            return View(zombieVM);
        }

        // Code d'upload (identique à avant, regroupé pour éviter la duplication).
        // Retourne le nom du fichier enregistré, ou null s'il n'y a pas de fichier.
        // NOTE de l'énoncé : idéalement ce code irait dans un service (fait au lab S16).
        private string? SaveUploadedImage()
        {
            var files = HttpContext.Request.Form.Files; //nouvelle image récupérée
            if (files.Count == 0)
            {
                return null;
            }

            string webRootPath = _webHostEnvironment.WebRootPath; //Chemin des images de zombies
            string fileName = Guid.NewGuid().ToString(); // Nom fichier généré, unique
            var uploads = Path.Combine(webRootPath, AppConstants.ImagePathZombies);
            var extension = Path.GetExtension(files[0].FileName);

            using (var filesStreams = new FileStream(Path.Combine(uploads, fileName + extension), FileMode.Create))
            {
                files[0].CopyTo(filesStreams);
            }

            return fileName + extension;
        }
    }
}
