using PapaiNoelApi.Models;
using System.Collections.Concurrent;

namespace PapaiNoelApi.Repositories
{
    public class CartaCartasRepository : ICartaCartasRepository
    {
        private static readonly ConcurrentBag<CartaCartas> _cartas = new();

        private static int _nextId = 1;

        public Task<IEnumerable<CartaCartas>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<CartaCartas>>(_cartas);
        }

        public Task<CartaCartas?> GetByIdAsync(int id)
        {
            var carta = _cartas.FirstOrDefault(c => c.Id == id);
            return Task.FromResult<CartaCartas?>(carta);
        }

        public Task<CartaCartas> AddAsync(CartaCartas carta)
        {
            carta.Id = _nextId++;
            _cartas.Add(carta);
            return Task.FromResult(carta);
        }
    }
}