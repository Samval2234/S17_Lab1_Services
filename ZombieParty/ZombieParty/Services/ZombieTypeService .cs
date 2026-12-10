using Microsoft.AspNetCore.Mvc.Rendering;
using ZombieParty.Models;
using ZombieParty.Models.Data;

namespace ZombieParty.Services
{
    public class ZombieTypeService: ServiceBaseAsync<ZombieType>, IZombieTypeService
    {
        /* Ici, on passe le dbContext au constructeur de la classe parente ServiceBaseAsync avec base. C’est nécessaire, parce que la classe ZombieTypeService hérite de ServiceBaseAsync qui a une le context en paramètre. */
        public ZombieTypeService(ZombiePartyDbContext dbContext) : base(dbContext) { }

        // Vrai si au moins un zombie utilise ce type
        public bool HasAssociatedZombies(int id)
        {
            return _dbContext.Zombies.Any(z => z.ZombieTypeId == id);
        }

        // override : on remplace le DeleteAsync de ServiceBaseAsync (qui doit être virtual)
        public override async Task DeleteAsync(int id)
        {
            var zombieType = await this.GetByIdAsync(id);
            if (zombieType == null)
                return;

            if (HasAssociatedZombies(id)) // Si zombies associés, on le rend indisponible.
            {
                zombieType.IsDisponible = false;
                await this.EditAsync(zombieType);
            }
            else // Sinon on supprime vraiment le ZombieType
            {
                await base.DeleteAsync(id); // base = le comportement original de la classe parente
            }
        }

        // Liste déroulante des types DISPONIBLES seulement (pour Zombie Create/Edit)
        public IEnumerable<SelectListItem> ListZombieTypeDisponible()
        {
            return _dbContext.ZombieTypes.Where(zt => zt.IsDisponible == true)
                .Select(t => new SelectListItem
                {
                    Text = t.TypeName,
                    Value = t.Id.ToString()
                }).OrderBy(t => t.Text);
        }
    }
}
