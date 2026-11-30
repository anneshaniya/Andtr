"""Package reviewable source and observed test evidence, never credentials or build caches."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import shutil

base = Path(__file__).resolve().parents[1]
evidence = base / 'docs' / 'evidence'
evidence.mkdir(parents=True, exist_ok=True)
shutil.copyfile(base / 'TestResults' / 'validation.trx', evidence / 'validation.trx')
files = []
for folder in ['src', 'tests', 'docs', 'scripts', 'data', '.config']:
    for p in (base / folder).rglob('*'):
        if p.is_file() and not any(part in {'bin', 'obj', '__pycache__'} for part in p.relative_to(base).parts):
            files.append(p)
files += [base / name for name in ['README.md', '.gitignore', 'ANDtr.slnx']]
manifest = base / 'docs' / 'FILE_MANIFEST.md'
manifest.write_text('# Delivered source file manifest\n\nGenerated file list. Vendored Bootstrap/jQuery assets are included in the archive. Build caches, tools, original-reference and Git metadata are excluded.\n\n' + '\n'.join('- `' + p.relative_to(base).as_posix() + '`' for p in sorted(files) if '/wwwroot/lib/' not in p.as_posix()) + '\n', encoding='utf-8')
if manifest not in files:
    files.append(manifest)
archive = base / 'ANDtr-Group06.zip'
with ZipFile(archive, 'w', ZIP_DEFLATED) as z:
    for p in files:
        z.write(p, p.relative_to(base))
print(f'Packaged {len(files)} files into {archive.name} ({archive.stat().st_size:,} bytes).')
