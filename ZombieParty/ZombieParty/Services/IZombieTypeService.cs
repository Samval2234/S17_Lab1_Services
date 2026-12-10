using Microsoft.AspNetCore.Mvc.Rendering;
using ZombieParty.Models;

namespace ZombieParty.Services
{
    // Hérite des 5 méthodes CRUD de IServiceBaseAsync<ZombieType> + méthodes propres à ZombieType
    public interface IZombieTypeService : IServiceBaseAsync<ZombieType>
    {
        bool HasAssociatedZombies(int id);
        IEnumerable<SelectListItem> ListZombieTypeDisponible();
    }
}
