# NOVA Desktop — Etapa 1

## Gerar o instalador pelo GitHub
1. Crie um repositório e envie todo o conteúdo desta pasta, inclusive `.github` (use o GitHub Desktop).
2. Abra **Actions → build** e aguarde terminar.
3. Baixe o artefato **NOVA-Desktop-Setup**.

## Compilar no seu PC
Requer o SDK do .NET 10 e o Inno Setup 6.

    dotnet test tests/Nova.Core.Tests -c Release
    dotnet publish src/Nova.App -c Release -r win-x64 --self-contained true -o publish
    ISCC installer\nova.iss

## Adicionar um tema
Copie uma pasta de `themes/`, mude `id`, `name`, cores (`#RRGGBB`), `mode` (`dark` ou `light`) e `order`.
