namespace RagazziStudios.Termo.Domain
{
    /// <summary>
    /// Estado de uma letra em uma tentativa do Termo.
    /// </summary>
    public enum LetterState
    {
        /// <summary>Letra ainda não tentada (teclado virtual).</summary>
        Unused,

        /// <summary>Letra não existe na palavra-alvo.</summary>
        Absent,

        /// <summary>Letra existe na palavra, mas está na posição errada.</summary>
        Present,

        /// <summary>Letra está na posição correta.</summary>
        Correct
    }
}
