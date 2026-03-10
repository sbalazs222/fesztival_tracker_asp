using fesztival_tracker.Interfaces;
using fesztival_tracker.Models;
using Dapper;
using MySqlConnector;

namespace fesztival_tracker.Repositories
{
    public class FestivalRepository : IFesztivalRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public FestivalRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Fesztival>> GetFesztivalByBand(string bandId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var query = @"
                SELECT f.name, f.location, f.date
                FROM lineups l
                INNER JOIN festivals f ON l.festival_id = f.id
                WHERE l.band_id = @BandId
            ";
            return await connection.QueryAsync<Fesztival>(query, new { BandId = bandId });
        }
    }
}
