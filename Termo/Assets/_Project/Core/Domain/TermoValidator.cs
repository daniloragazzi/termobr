namespace RagazziStudios.Termo.Domain
{
    /// <summary>
    /// Valida uma tentativa contra a palavra-alvo e retorna um TermoGuess com os estados.
    ///
    /// Algoritmo (2 passes):
    ///   1º pass — marca Correct (letra e posição corretos).
    ///   2º pass — para letras ainda não marcadas, verifica se existem
    ///              em outra posição não consumida da palavra-alvo (Present ou Absent).
    ///
    /// Isso garante que letras duplicadas não sejam marcadas Present/Correct
    /// além do número de vezes que aparecem na palavra-alvo.
    /// </summary>
    public static class TermoValidator
    {
        public static TermoGuess Validate(string guess, string target)
        {
            guess = guess.ToUpper();
            target = target.ToUpper();

            var states = new LetterState[TermoGuess.WORD_LENGTH];
            var used = new bool[TermoGuess.WORD_LENGTH]; // posições do target já consumidas

            // ── 1º pass: Correct ─────────────────────────────────────────
            for (int i = 0; i < TermoGuess.WORD_LENGTH; i++)
            {
                if (guess[i] == target[i])
                {
                    states[i] = LetterState.Correct;
                    used[i] = true;
                }
            }

            // ── 2º pass: Present / Absent ─────────────────────────────────
            for (int i = 0; i < TermoGuess.WORD_LENGTH; i++)
            {
                if (states[i] == LetterState.Correct) continue;

                bool found = false;
                for (int j = 0; j < TermoGuess.WORD_LENGTH; j++)
                {
                    if (!used[j] && guess[i] == target[j])
                    {
                        states[i] = LetterState.Present;
                        used[j] = true;
                        found = true;
                        break;
                    }
                }

                if (!found) states[i] = LetterState.Absent;
            }

            return new TermoGuess(guess, states);
        }
    }
}
