"""Aggregate the actual package notices installed for Colares. Run from My project.
python Tools/notices166.py [Library/PackageCache] --write
Without --write, compare the existing player notice with the locked packages.
"""
import argparse
import json
from pathlib import Path

def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument('cache', nargs='?', type=Path, default=Path('Library/PackageCache'))
    cli.add_argument('--write', action='store_true')
    args = cli.parse_args()
    packages = json.loads(Path('Packages/packages-lock.json').read_text(encoding='utf8'))['dependencies']
    # Include indirect dependencies too. Exclude editor-only integrations and test runners.
    excluded = ('com.unity.ide.', 'com.unity.test-framework', 'com.unity.ext.nunit',
                'com.unity.collab-proxy', 'com.unity.multiplayer.center')
    credits = ['''COLARES — 1977  /  SOMBRA GAMES

Production tools
Unity 6 and Universal Render Pipeline · Blender · Python · FFmpeg · OpenAI Codex
Water against wood (Banzeiro156) · Sound effect generated with ElevenLabs

Localization
Drafts prepared using Argos Translate, CTranslate2 and SentencePiece.
Models from https://github.com/argosopentech/argospm-index
pt → en, en → fr, en → zh, en → de, en → it, en → ja, en → ko, en → ru, en → es.
Jörg Tiedemann and Santhosh Thottingal, OPUS-MT — Building open translation
services for the World (EAMT, 2020). The pt → en, en → fr and en → zh packages
identify the OPUS source model under CC BY 4.0.
https://creativecommons.org/licenses/by/4.0/  ·  https://opus.nlpl.eu/
Translations were adapted for the game. Model weights are not included.

Third-party package acknowledgements
The following notices concern the components named in each section.
They do not license the story, studio mark or original art of Colares — 1977.''']
    count = 0
    for name, lock in sorted(packages.items()):
        if name.startswith(excluded) or name.startswith('com.unity.modules.'):
            continue
        version = lock['version']
        matches = [p.parent for p in args.cache.glob(name+'@*/package.json')
                   if json.loads(p.read_text(encoding='utf-8-sig'))['version'] == version]
        if len(matches) != 1:
            raise SystemExit(f'Expected one local copy of {name} {version}, found {len(matches)}')
        root = matches[0]
        notes = [p for p in sorted(root.iterdir()) if p.is_file() and
                 p.stem.lower().replace(' ', '') in ('license','thirdpartynotices','notice')
                 and p.suffix.lower() in ('','.md','.txt')]
        if not notes:
            print('No standalone notice:', name, version)
            continue
        count += 1
        for doc in notes:
            body = doc.read_text(encoding='utf-8-sig')
            credits.append('—'*58+'\n'+name+'  '+version+'  /  '+doc.name+'\n\n'+
                           '\n'.join(line.rstrip() for line in body.splitlines()).strip())
    result = '\n\n'.join(credits)+'\n'
    target = Path('Assets/StreamingAssets/ThirdPartyNotices.txt')
    if args.write:
        target.parent.mkdir(exist_ok=True)
        target.write_text(result, encoding='utf8', newline='\n')
    if target.read_text(encoding='utf8') != result:
        raise SystemExit('ThirdPartyNotices.txt differs from installed packages')
    print(f'{count} packages, {len(credits)-1} documents, {len(result)} characters')

if __name__ == '__main__':
    main()
