using RagazziStudios.Core.Infrastructure.Storage;

namespace RagazziStudios.Termo.Application
{
    /// <summary>
    /// Gerencia as estatísticas persistentes do jogador via StorageService.
    ///
    /// Chaves utilizadas (definidas em StorageKeys do RagazziCore):
    ///   TERMO_GAMES_PLAYED, TERMO_GAMES_WON,
    ///   TERMO_CURRENT_STREAK, TERMO_MAX_STREAK,
    ///   TermoGuessDistribution(n) para n de 1 a 6.
    /// </summary>
    public class StatsManager
    {
        private IStorageService _storage;

        public int GamesPlayed => _storage?.GetInt(StorageKeys.TERMO_GAMES_PLAYED) ?? 0;
        public int GamesWon => _storage?.GetInt(StorageKeys.TERMO_GAMES_WON) ?? 0;
        public int CurrentStreak => _storage?.GetInt(StorageKeys.TERMO_CURRENT_STREAK) ?? 0;
        public int MaxStreak => _storage?.GetInt(StorageKeys.TERMO_MAX_STREAK) ?? 0;

        public float WinRate => GamesPlayed > 0 ? (float)GamesWon / GamesPlayed * 100f : 0f;

        public void Initialize(IStorageService storage)
        {
            _storage = storage;
        }

        /// <summary>Registra vitória na tentativa indicada (1–6).</summary>
        public void RecordWin(int attempts)
        {
            if (_storage == null) return;

            _storage.SetInt(StorageKeys.TERMO_GAMES_PLAYED, GamesPlayed + 1);
            _storage.SetInt(StorageKeys.TERMO_GAMES_WON, GamesWon + 1);

            int streak = CurrentStreak + 1;
            _storage.SetInt(StorageKeys.TERMO_CURRENT_STREAK, streak);
            if (streak > MaxStreak)
                _storage.SetInt(StorageKeys.TERMO_MAX_STREAK, streak);

            string distKey = StorageKeys.TermoGuessDistribution(attempts);
            _storage.SetInt(distKey, _storage.GetInt(distKey) + 1);
        }

        /// <summary>Registra derrota (zera streak).</summary>
        public void RecordLoss()
        {
            if (_storage == null) return;

            _storage.SetInt(StorageKeys.TERMO_GAMES_PLAYED, GamesPlayed + 1);
            _storage.SetInt(StorageKeys.TERMO_CURRENT_STREAK, 0);
        }

        /// <summary>Quantidade de vitórias na <paramref name="attempts"/>ª tentativa.</summary>
        public int GetDistribution(int attempts) =>
            _storage?.GetInt(StorageKeys.TermoGuessDistribution(attempts)) ?? 0;
    }
}
