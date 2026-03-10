using fesztival_tracker.Models;

namespace fesztival_tracker.Interfaces
{
    public interface IFesztivalRepository
    {
        Task<IEnumerable<Fesztival>> GetFesztivalByBand(string bandName);
    }
}
