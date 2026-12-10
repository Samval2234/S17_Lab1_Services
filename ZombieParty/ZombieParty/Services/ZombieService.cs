using Microsoft.EntityFrameworkCore;
using ZombieParty.Models;
using ZombieParty.Models.Data;

namespace ZombieParty.Services
{
    public class ZombieService : ServiceBaseAsync<Zombie>, IZombieService
    {
        public ZombieService(ZombiePartyDbContext dbContext) : base(dbContext) { }

        // Tous les zombies d'un type (pour ZombieType/Details)
        public async Task<IReadOnlyList<Zombie>> GetAllByZombieTypeAsync(int zombieTypeId)
        {
            return await _dbContext.Zombies.Where(z => z.ZombieTypeId == zombieTypeId).ToListAsync();
        }

        // Zombies triés par nom, avec leur ZombieType (pour afficher TypeName)
        public async Task<IReadOnlyList<Zombie>> GetAllIndexAsync()
        {
            return await _dbContext.Set<Zombie>().OrderBy(z => z.Name).Include(z => z.ZombieType).ToListAsync();
        }

        // Vrai si un zombie porte déjà ce nom
        public bool ZombieNameExist(string name)
        {
            return _dbContext.Zombies.Any(z => z.Name == name);
        }
    }
}
