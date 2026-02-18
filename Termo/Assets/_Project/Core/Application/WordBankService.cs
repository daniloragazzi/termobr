using System.Collections.Generic;
using UnityEngine;

namespace RagazziStudios.Termo.Application
{
    public interface IWordBankService
    {
        bool IsLoaded { get; }

        /// <summary>Retorna uma palavra-alvo aleatória.</summary>
        string GetRandomTarget();

        /// <summary>Retorna <paramref name="count"/> palavras-alvo distintas (para Dueto/Quartixo).</summary>
        IReadOnlyList<string> GetRandomTargets(int count);

        /// <summary>Verifica se a palavra é aceita como tentativa válida.</summary>
        bool IsValidGuess(string word);
    }

    /// <summary>
    /// Carrega as listas de palavras de Resources/Data/ e disponibiliza via interface.
    ///
    /// Arquivos esperados:
    ///   - Resources/Data/words_5.json  — palavras-alvo (1 000+ entradas)
    ///   - Resources/Data/valid_5.json  — dicionário completo de tentativas válidas
    ///
    /// Ambos os JSONs seguem o formato: { "words": ["TERMO", "CHUVA", ...] }
    /// Gerados por scripts/data/build_termo.py.
    /// </summary>
    public class WordBankService : IWordBankService
    {
        private List<string> _targets = new();
        private HashSet<string> _valid = new();
        private readonly System.Random _rng = new();

        public bool IsLoaded { get; private set; }

        public void Load()
        {
            var targetsAsset = Resources.Load<TextAsset>("Data/words_5");
            var validAsset = Resources.Load<TextAsset>("Data/valid_5");

            if (targetsAsset != null)
            {
                var data = JsonUtility.FromJson<WordList>(targetsAsset.text);
                if (data?.words != null)
                    _targets = new List<string>(data.words);
            }
            else
            {
                Debug.LogError("[WordBank] Resources/Data/words_5.json não encontrado. Execute build_termo.py.");
            }

            if (validAsset != null)
            {
                var data = JsonUtility.FromJson<WordList>(validAsset.text);
                if (data?.words != null)
                    foreach (var w in data.words) _valid.Add(w.ToUpper());
            }
            else
            {
                Debug.LogWarning("[WordBank] Resources/Data/valid_5.json não encontrado — usando somente targets como dicionário.");
            }

            // Alvos sempre entram no dicionário válido
            foreach (var w in _targets) _valid.Add(w.ToUpper());

            IsLoaded = _targets.Count > 0;
            Debug.Log($"[WordBank] {_targets.Count} alvos carregados, {_valid.Count} palavras no dicionário.");
        }

        public string GetRandomTarget()
        {
            if (!IsLoaded || _targets.Count == 0) return "TERMO";
            return _targets[_rng.Next(_targets.Count)].ToUpper();
        }

        public IReadOnlyList<string> GetRandomTargets(int count)
        {
            var result = new List<string>(count);
            var pool = new List<string>(_targets);

            for (int i = 0; i < count && pool.Count > 0; i++)
            {
                int idx = _rng.Next(pool.Count);
                result.Add(pool[idx].ToUpper());
                pool.RemoveAt(idx);
            }

            return result;
        }

        public bool IsValidGuess(string word) => _valid.Contains(word.ToUpper());

        [System.Serializable]
        private class WordList { public string[] words; }
    }
}
