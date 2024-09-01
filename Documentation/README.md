# Instruções para Compilação do LaTeX
Este README explica como instalar o MiKTeX no Windows e como usar o script build.sh para compilar e gerenciar o PDF gerado.

## Instalação do MiKTeX (para Windows)
O MiKTeX é uma distribuição de LaTeX para Windows que fornece os compiladores e pacotes necessários para compilar documentos LaTeX.

### Passos para Instalar MiKTeX:
Baixar o Instalador no site oficial do [MiKTeX](https://miktex.org/download).
Após a instalação, abra um novo terminal Git Bash e execute o comando ```pdflatex --version ``` para verificar se o pdflatex está instalado corretamente.

Se o comando retornar a versão do pdflatex, a instalação foi bem-sucedida.

## Rodando o Script build.sh
O script build.sh serve para automatizar o processo de compilação do LaTeX.

### Passos para Usar o build.sh:
Se estiver no Linux, no terminal, navegue até o diretório onde o build.sh está localizado (raiz) e torne o script executável com o comando ```chmod +x build.sh```

Para compilar o LaTeX, em qualquer S.O, execute o comando ```./build.sh``` usando o Git Bash

Se quiser abrir o PDF gerado automaticamente quando terminar de compilar, execute o comando ```./build.sh open```