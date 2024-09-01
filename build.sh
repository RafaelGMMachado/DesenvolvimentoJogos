#!/bin/bash

# Pega a raiz e usa para mudar para o diretório com a documentação LaTeX
PROJECT_ROOT="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
DOC_DIR="$PROJECT_ROOT/Documentation"
cd "$DOC_DIR"

# Compila o LaTeX. O modo nonstop é para ele não solicitar entrada
pdflatex -interaction=nonstopmode main.tex
bibtex main
pdflatex -interaction=nonstopmode main.tex
pdflatex -interaction=nonstopmode main.tex

# Move e renomeia o PDF para a raiz
mv main.pdf "$PROJECT_ROOT/Relatorio.pdf"

# Remove todos os arquivos temporários
rm -f main.aux main.log main.out main.bbl main.blg main.toc main.bcf main.idx main.mw main.run.xml pdfa.xmpi

cd "$PROJECT_ROOT"

# Roda se passar o argumento 'open'
if [ "$1" == "open" ]; then
    # Verifica o sistema operacional para abrir o PDF
    if [[ "$OSTYPE" == "linux-gnu"* ]]; then
        xdg-open Relatorio.pdf  # Para Linux
    elif [[ "$OSTYPE" == "darwin"* ]]; then
        open Relatorio.pdf      # Para Mac
    elif [[ "$OSTYPE" == "cygwin" ]] || [[ "$OSTYPE" == "msys" ]] || [[ "$OSTYPE" == "win32" ]]; then
        start Relatorio.pdf     # Para Windows
    fi
fi