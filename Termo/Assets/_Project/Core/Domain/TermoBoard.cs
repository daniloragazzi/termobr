using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace RagazziStudios.Termo.Domain
{
    public enum BoardState { Playing, Won, Lost }

    /// <summary>
    /// Board único de Termo: contém a palavra-alvo e uma lista de tentativas.
    /// Máximo de 6 tentativas. Puro C# sem dependência de Unity.
    /// </summary>
    public class TermoBoard
    {
        public const int MAX_ATTEMPTS = 6;

        /// <summary>Palavra-alvo deste board (maiúscula).</summary>
        public string TargetWord { get; }

        /// <summary>Tentativas registradas até o momento.</summary>
        public ReadOnlyCollection<TermoGuess> Guesses { get; }

        /// <summary>Estado atual do board.</summary>
        public BoardState State { get; private set; } = BoardState.Playing;

        /// <summary>Quantas tentativas restam.</summary>
        public int AttemptsLeft => MAX_ATTEMPTS - _guesses.Count;

        /// <summary>Número de tentativas já realizadas.</summary>
        public int AttemptCount => _guesses.Count;

        private readonly List<TermoGuess> _guesses = new();

        public TermoBoard(string targetWord)
        {
            TargetWord = targetWord.ToUpper();
            Guesses = _guesses.AsReadOnly();
        }

        /// <summary>
        /// Registra uma tentativa validada. Atualiza o estado do board.
        /// Ignorado se o board já foi concluído.
        /// </summary>
        public void AddGuess(TermoGuess guess)
        {
            if (State != BoardState.Playing) return;

            _guesses.Add(guess);

            if (guess.IsCorrect)
                State = BoardState.Won;
            else if (_guesses.Count >= MAX_ATTEMPTS)
                State = BoardState.Lost;
        }
    }
}
