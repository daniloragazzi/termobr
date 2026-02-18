using System;

namespace RagazziStudios.Termo.Domain
{
    /// <summary>
    /// Representa uma tentativa de 5 letras com os estados retornados pelo validador.
    /// Imutável após criação.
    /// </summary>
    public class TermoGuess
    {
        public const int WORD_LENGTH = 5;

        /// <summary>Palavra tentada (sempre maiúscula, sem acento).</summary>
        public string Word { get; }

        /// <summary>Estado de cada letra da tentativa.</summary>
        public LetterState[] States { get; }

        /// <summary>True se todas as letras estão na posição correta.</summary>
        public bool IsCorrect
        {
            get
            {
                foreach (var s in States)
                    if (s != LetterState.Correct) return false;
                return true;
            }
        }

        public TermoGuess(string word, LetterState[] states)
        {
            if (word == null || word.Length != WORD_LENGTH)
                throw new ArgumentException($"Guess deve ter {WORD_LENGTH} letras.");
            if (states == null || states.Length != WORD_LENGTH)
                throw new ArgumentException($"States deve ter {WORD_LENGTH} elementos.");

            Word = word;
            States = states;
        }
    }
}
