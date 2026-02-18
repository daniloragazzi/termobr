using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace RagazziStudios.Termo.Domain
{
    /// <summary>
    /// Modo de jogo: quantos boards simultâneos.
    /// </summary>
    public enum GameMode
    {
        Termo = 1,  // 1 palavra
        Dueto = 2,  // 2 palavras simultâneas
        Quartixo = 4   // 4 palavras simultâneas
    }

    /// <summary>
    /// Resultado global do jogo (todos os boards).
    /// </summary>
    public enum GameResult { Playing, Won, Lost }

    /// <summary>
    /// Estado completo de uma partida de Termo.
    /// Gerencia 1, 2 ou 4 boards dependendo do modo.
    ///
    /// Regra: uma tentativa é aplicada a todos os boards ainda em Playing.
    /// O jogo termina quando todos os boards estão concluídos (Won ou Lost).
    /// O resultado é Won apenas se TODOS os boards forem Won.
    /// </summary>
    public class TermoGame
    {
        public GameMode Mode { get; }
        public ReadOnlyCollection<TermoBoard> Boards { get; }
        public GameResult Result { get; private set; } = GameResult.Playing;

        /// <summary>Tentativas restantes (sincronizado pelo primeiro board).</summary>
        public int AttemptsLeft => Boards[0].AttemptsLeft;

        /// <summary>Número de tentativas já submetidas.</summary>
        public int AttemptCount => Boards[0].AttemptCount;

        private readonly List<TermoBoard> _boards = new();

        public TermoGame(GameMode mode, IEnumerable<string> targetWords)
        {
            Mode = mode;
            foreach (var word in targetWords)
                _boards.Add(new TermoBoard(word));

            if (_boards.Count != (int)mode)
                throw new ArgumentException($"Modo {mode} requer {(int)mode} palavra(s), foram fornecidas {_boards.Count}.");

            Boards = _boards.AsReadOnly();
        }

        /// <summary>
        /// Submete uma tentativa para todos os boards ainda em Playing.
        /// Atualiza o resultado global após cada submissão.
        /// </summary>
        public void SubmitGuess(string word)
        {
            if (Result != GameResult.Playing) return;

            foreach (var board in _boards)
            {
                if (board.State == BoardState.Playing)
                {
                    var guess = TermoValidator.Validate(word, board.TargetWord);
                    board.AddGuess(guess);
                }
            }

            UpdateResult();
        }

        private void UpdateResult()
        {
            bool anyPlaying = false;
            bool allWon = true;

            foreach (var b in _boards)
            {
                if (b.State == BoardState.Playing) { anyPlaying = true; allWon = false; }
                else if (b.State == BoardState.Lost) { allWon = false; }
            }

            if (!anyPlaying)
                Result = allWon ? GameResult.Won : GameResult.Lost;
        }
    }
}
