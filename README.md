# Termo BR

Jogo de palavras estilo Wordle para o mercado brasileiro, desenvolvido com Unity 6.

## Sobre

Termo BR é o segundo jogo da Ragazzi Studios. Adivinhe a palavra de 5 letras em até 6 tentativas.
Suporta modos: **Termo** (1 palavra), **Dueto** (2 palavras) e **Quartixo** (4 palavras).

## Estrutura

```
TermoBR/
├── Termo/                  # Projeto Unity 6
│   ├── Assets/
│   │   └── _Project/
│   │       ├── Core/
│   │       │   ├── Domain/        # LetterState, TermoBoard, TermoValidator, TermoGame
│   │       │   └── Application/   # TermoGameManager, StatsManager, WordBankService
│   │       ├── Game/              # MonoBehaviours de UI e GameObjects
│   │       ├── Editor/            # Ferramentas de editor
│   │       ├── Art/               # Sprites, fontes, ícones
│   │       └── Resources/
│   │           └── Data/          # words_5.json, valid_5.json
│   ├── Packages/
│   │   └── manifest.json          # com.ragazzistudios.core referenciado
│   └── ProjectSettings/
└── scripts/
    └── data/
        └── build_termo.py         # Gera words_5.json e valid_5.json
```

## Dependências

- Unity 6.3 LTS (6000.3.8f1)
- [RagazziCore](https://github.com/daniloragazzi/RagazziCore) — pacote compartilhado Ragazzi Studios
- TextMeshPro (builtin Unity 6)

## Setup

1. Abra o projeto `Termo/` no Unity Hub (Unity 6.3 LTS)
2. O Unity importará automaticamente o pacote `com.ragazzistudios.core`
3. Execute **Build → Ragazzi Studios → Generate Theme Assets** para criar os temas

## Banco de Palavras

```bash
cd scripts/data
python build_termo.py
```

Gera `Termo/Assets/_Project/Resources/Data/words_5.json` e `valid_5.json`.
