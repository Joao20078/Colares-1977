"""Inspect release inputs from My project. Reads only, works without starting Unity.
Reports references to local-only files in the active scene, Resources and their
serialized dependencies. No inference about package GUIDs or load-by-name code.
"""
from collections import Counter, deque
from pathlib import Path
import re
import subprocess
import sys


def listing(*args):
    paths = subprocess.check_output(['git', 'ls-files', '-z', *args, 'Assets'])
    return set(paths.decode('utf8').strip('\0').split('\0')) - {''}


def inspect():
    tracked = listing()
    paths = tracked | listing('--others', '--exclude-standard')
    local_ids = {}
    problems = []
    for name in sorted(paths):
        if not name.endswith('.meta'):
            continue
        p = Path(name)
        if not p.is_file():
            continue
        with p.open('rb') as stream:
            guid = re.search(rb'(?m)^guid: ([\da-f]{32})', stream.read(512))
        if guid and name[:-5] in paths:
            key = guid[1]
            if key in local_ids:
                problems.append(('GUID duplicado', name, local_ids[key]))
            local_ids[key] = name[:-5]

    build = Path('ProjectSettings/EditorBuildSettings.asset')
    scenes = re.findall(r'enabled: 1\s+path: (.+)', build.read_text('utf8'))
    if scenes != ['Assets/Scenes/Colares_RC149.unity']:
        problems.append(('Rever cenas', str(build), str(scenes)))
    roots = set(scenes)
    for name in sorted(paths):
        if name.endswith('.meta') or '/Editor/' in name or Path(name).name.startswith('.'):
            continue
        if '/Resources/' in name or name.startswith('Assets/StreamingAssets/'):
            roots.add(name)
            if '/Colares/Voices/' in name:
                problems.append(('Voz antiga', name, 'Resources'))
    todo = deque((name, 'raiz') for name in sorted(roots))
    seen = set()
    while todo:
        name, source = todo.popleft()
        if name in seen:
            continue
        seen.add(name)
        p = Path(name)
        if not p.is_file():
            problems.append(('Arquivo ausente', name, source))
            continue
        if '/Colares/Voices/' not in name and (name not in tracked or name+'.meta' not in tracked):
            problems.append(('Fora do índice', name, source))
        with p.open('rb') as stream:
            header = stream.read(128)
            if header.startswith(b'version https://git-lfs.github.com/spec/v1'):
                problems.append(('Ponteiro LFS', name, source))
            if not header.startswith(b'%YAML'):
                continue
            stream.seek(0)
            refs = set(re.findall(rb'guid: ([0-9a-f]{32})', stream.read()))
        for guid in sorted(refs & local_ids.keys()):
            todo.append((local_ids[guid], name))
    return seen, problems


if __name__ == '__main__':
    deps, issues = inspect()
    print('problema\tarquivo\tprimeira referência')
    for row in sorted(issues):
        print('\t'.join(row))
    print(len(deps), 'arquivos alcançados', dict(Counter(r[0] for r in issues)), file=sys.stderr)
    sys.exit(1 if issues else 0)
