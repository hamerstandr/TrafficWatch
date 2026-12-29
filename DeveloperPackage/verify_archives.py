"""Verify GitHub archive file inventories against git archive of the exact commit."""
import sys, tarfile, zipfile
from pathlib import PurePosixPath
blocked_dirs={'.vs','bin','obj','packages','installer','bundle','signing'}
blocked_ext={'.exe','.dll','.pdb','.msi','.nupkg','.snupkg','.p7s','.pfx','.p12','.snk','.zip','.suo','.user'}
def check(path):
    p=PurePosixPath(path)
    if p.is_absolute() or '..' in p.parts or any(x.lower() in blocked_dirs for x in p.parts) or p.suffix.lower() in blocked_ext:
        raise ValueError(f'Unexpected archived entry: {path}')
    return str(p)
def files_tar(path, nested=False):
    with tarfile.open(path,'r:*') as archive:
        return {check('/'.join(PurePosixPath(x.name).parts[1:]) if nested else x.name) for x in archive.getmembers() if x.isfile()}
def files_zip(path):
    with zipfile.ZipFile(path) as archive:
        return {check('/'.join(PurePosixPath(x.filename).parts[1:])) for x in archive.infolist() if not x.is_dir()}
local,zipped,tarred=files_tar(sys.argv[1]),files_zip(sys.argv[2]),files_tar(sys.argv[3],True)
assert local and 'TrafficWatch/TrafficWatch.csproj' in local and 'README.md' in local, 'Missing sources'
assert zipped==local and tarred==local, f'Archive mismatch: git={len(local)} / zip={len(zipped)} / tar={len(tarred)}'
print(f'Exact source inventory verified: {len(local)} files; both GitHub formats match git archive.')
