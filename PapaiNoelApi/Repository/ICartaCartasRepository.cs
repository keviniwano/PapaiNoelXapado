namespace PapaiNoelApi.Repositories
{
    public interface ICartaCartasRepository
    {
        Task<IEnumerable<Models.CartaCartas>> GetAllAsync();
        Task<Models.CartaCartas?> GetByIdAsync(int id);
        Task<Models.CartaCartas> AddAsync(Models.CartaCartas carta);
    }
}