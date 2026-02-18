using NUnit.Framework;
using RagazziStudios.Termo.Domain;

namespace RagazziStudios.Tests
{
    /// <summary>
    /// Testes do Domain Layer — pure C#, sem dependências de Unity.
    /// </summary>
    public class TermoValidatorTests
    {
        [Test]
        public void Validate_AllCorrect_ReturnsAllCorrect()
        {
            var guess = TermoValidator.Validate("TERMO", "TERMO");
            foreach (var s in guess.States)
                Assert.AreEqual(LetterState.Correct, s);
            Assert.IsTrue(guess.IsCorrect);
        }

        [Test]
        public void Validate_NoMatch_ReturnsAllAbsent()
        {
            var guess = TermoValidator.Validate("ABCDE", "FGHIJ");
            foreach (var s in guess.States)
                Assert.AreEqual(LetterState.Absent, s);
        }

        [Test]
        public void Validate_CorrectPosition()
        {
            // CARRO vs CARTA: C=Correct, A=Correct, R=Present, R=Absent, O=Absent
            var guess = TermoValidator.Validate("CARRO", "CARTA");
            Assert.AreEqual(LetterState.Correct, guess.States[0]); // C
            Assert.AreEqual(LetterState.Correct, guess.States[1]); // A
            Assert.AreEqual(LetterState.Present, guess.States[2]); // R (existe em pos 3)
            Assert.AreEqual(LetterState.Absent, guess.States[3]); // R (segunda R, já consumida)
            Assert.AreEqual(LetterState.Absent, guess.States[4]); // O
        }

        [Test]
        public void TermoBoard_RecordsGuessAndUpdatesState()
        {
            var board = new TermoBoard("TERMO");
            Assert.AreEqual(BoardState.Playing, board.State);

            board.AddGuess(TermoValidator.Validate("XYZWQ", "TERMO"));
            Assert.AreEqual(BoardState.Playing, board.State);

            board.AddGuess(TermoValidator.Validate("TERMO", "TERMO"));
            Assert.AreEqual(BoardState.Won, board.State);
        }

        [Test]
        public void TermoBoard_LostAfterMaxAttempts()
        {
            var board = new TermoBoard("TERMO");
            for (int i = 0; i < TermoBoard.MAX_ATTEMPTS; i++)
                board.AddGuess(TermoValidator.Validate("XYZWQ", "TERMO"));
            Assert.AreEqual(BoardState.Lost, board.State);
        }

        [Test]
        public void TermoGame_SingleMode_WinWhenCorrect()
        {
            var game = new TermoGame(GameMode.Termo, new[] { "CHUVA" });
            game.SubmitGuess("CHUVA");
            Assert.AreEqual(GameResult.Won, game.Result);
        }
    }
}
