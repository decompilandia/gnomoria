#!/usr/bin/env python3
"""Monta a arvore de build do port a partir da SUA copia do Gnomoria.

Uso: python3 tools/setup.py /caminho/para/pasta-do-gnomoria
Requer: dotnet SDK + ilspycmd (dotnet tool install -g ilspycmd)

O que faz:
1. Descompila Gnomoria.exe e gnomorialib.dll da sua copia (ILSpy).
2. Aplica os patches deste repo (a camada do port).
3. Copia os arquivos novos do port (Android, UI mobile, plataforma).
4. Copia Content/ da sua copia para a arvore de build.
Resultado em ./build/ — nenhum arquivo do jogo original vive neste repo.
"""
import os, shutil, subprocess, sys

def run(*args, **kw):
    print('+', ' '.join(args)); subprocess.run(args, check=True, **kw)

def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    game = os.path.abspath(sys.argv[1])
    root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    build = os.path.join(root, 'build')
    exe = os.path.join(game, 'Gnomoria.exe')
    lib = os.path.join(game, 'gnomorialib.dll')
    for f in (exe, lib):
        if not os.path.exists(f):
            sys.exit(f'nao achei {f} — aponte para a pasta de instalacao do Gnomoria')
    if os.path.exists(build):
        shutil.rmtree(build)
    os.makedirs(build)
    run('ilspycmd', '-p', '-o', os.path.join(build, 'Gnomoria'), exe)
    run('ilspycmd', '-p', '-o', os.path.join(build, 'gnomorialib'), lib)
    # patches
    for dirpath, _, names in os.walk(os.path.join(root, 'patches')):
        for n in names:
            if n.endswith('.patch'):
                p = os.path.join(dirpath, n)
                run('patch', '-p1', '-d', build, '-i', p)
    # arquivos novos do port
    shutil.copytree(os.path.join(root, 'new-files'), build, dirs_exist_ok=True)
    # data do jogo, da copia do usuario
    shutil.copytree(os.path.join(game, 'Content'), os.path.join(build, 'Content'))
    print('\nPronto:', build)
    print('Build Android: dotnet build build/Gnomoria.Android -c Release')

if __name__ == '__main__':
    main()
