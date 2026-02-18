#!/usr/bin/env python3
"""
build_termo.py — Geração do banco de palavras para o Termo BR.

Saída:
  Termo/Assets/_Project/Resources/Data/words_5.json   — palavras-alvo
  Termo/Assets/_Project/Resources/Data/valid_5.json   — dicionário completo de tentativas

Uso:
  python build_termo.py [--source <arquivo>] [--min-freq <n>]

Fonte padrão: wordlist_pt.txt (uma palavra por linha, UTF-8).
Se não existir, um conjunto mínimo de demonstração é gerado.
"""

import json
import re
import unicodedata
import argparse
from pathlib import Path

# ─── Configuração ─────────────────────────────────────────────────────────────

SCRIPT_DIR  = Path(__file__).parent
REPO_ROOT   = SCRIPT_DIR.parent.parent          # c:\repos\unity\TermoBR
PROJECT_DIR = REPO_ROOT / "Termo"
OUTPUT_DIR  = PROJECT_DIR / "Assets" / "_Project" / "Resources" / "Data"
SOURCE_FILE = SCRIPT_DIR / "wordlist_pt.txt"

WORD_LENGTH = 5

# Conjunto de demonstração (usado se SOURCE_FILE não existir)
DEMO_WORDS = [
    "TERRA", "CHUVA", "VENTO", "FOLHA", "PEDRA",
    "BRAVO", "CLARO", "FESTA", "GRIPE", "HOTEL",
    "JUNTA", "LINHA", "MUNDO", "NOBRE", "ORDEM",
    "PRATA", "QUEDA", "RISCO", "SUAVE", "TIRAR",
    "ULTRA", "VALOR", "XENON", "YUKON", "ZEBRA",
    "ABRIR", "BANCO", "CAMPO", "DENTE", "ESTOU",
    "FERRO", "GRAMA", "HONRA", "IGUAL", "JOGAR",
    "KOALA", "LIVRO", "MARCO", "NUVEM", "OSSOS",
    "PRAIA", "QUILO", "REMAR", "SABIA", "TODAS",
    "UNIAO", "VIRAR", "WALTZ", "XADRE", "ZINCO",
]

# ─── Helpers ──────────────────────────────────────────────────────────────────

def normalize(word: str) -> str:
    """Remove acentos e converte para maiúsculo."""
    nfkd = unicodedata.normalize("NFKD", word)
    ascii_only = "".join(c for c in nfkd if not unicodedata.combining(c))
    return ascii_only.upper()


def is_valid_word(word: str) -> bool:
    """5 letras, somente A-Z (já normalizado)."""
    return len(word) == WORD_LENGTH and bool(re.fullmatch(r"[A-Z]+", word))


def load_source(path: Path) -> list[str]:
    """Carrega palavras do arquivo fonte, normaliza e filtra."""
    words = []
    try:
        with open(path, "r", encoding="utf-8", errors="ignore") as f:
            for line in f:
                word = normalize(line.strip().split()[0]) if line.strip() else ""
                if is_valid_word(word):
                    words.append(word)
        print(f"[WordBank] {len(words)} palavras carregadas de {path.name}")
    except FileNotFoundError:
        print(f"[WordBank] {path.name} não encontrado. Usando conjunto de demonstração.")
        words = [w for w in DEMO_WORDS if is_valid_word(w)]
    return words


def deduplicate(words: list[str]) -> list[str]:
    seen = set()
    result = []
    for w in words:
        if w not in seen:
            seen.add(w)
            result.append(w)
    return result


def save_json(path: Path, words: list[str]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with open(path, "w", encoding="utf-8") as f:
        json.dump({"words": words}, f, ensure_ascii=False, indent=2)
    print(f"[WordBank] {len(words)} palavras → {path.relative_to(REPO_ROOT)}")


# ─── Main ─────────────────────────────────────────────────────────────────────

def main():
    parser = argparse.ArgumentParser(description="Gera banco de palavras para o Termo BR")
    parser.add_argument("--source",   default=str(SOURCE_FILE), help="Arquivo fonte de palavras")
    parser.add_argument("--min-freq", type=int, default=0,     help="Frequência mínima (se fonte tiver colunas)")
    args = parser.parse_args()

    all_words = load_source(Path(args.source))
    all_words = deduplicate(all_words)

    if not all_words:
        print("[WordBank] ERRO: Nenhuma palavra válida encontrada.")
        return

    # Palavras-alvo: 1ª metade (as mais comuns / início da lista)
    # Em produção, use uma lista curada separadamente.
    split = max(1, len(all_words) // 2)
    targets = sorted(all_words[:split])
    valid   = sorted(all_words)          # dicionário completo = alvos + extras

    save_json(OUTPUT_DIR / "words_5.json", targets)
    save_json(OUTPUT_DIR / "valid_5.json", valid)

    print(f"\n✅  Concluído: {len(targets)} alvos, {len(valid)} palavras válidas.")
    print(f"   → {OUTPUT_DIR.relative_to(REPO_ROOT)}")


if __name__ == "__main__":
    main()
