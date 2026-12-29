"""Check the exact non-executing source-reference NuGet payload and metadata."""
from pathlib import Path
import sys, zipfile, xml.etree.ElementTree as ET
p=Path(sys.argv[1])
id='hamerstandr.TrafficWatch.Dashboard.Source'
version='2.1.0-preview.1'
source='contentFiles/any/any/TrafficWatch.Dashboard/AddonInfo.cs'
example='contentFiles/any/any/TrafficWatch.Dashboard/addon.example.json'
with zipfile.ZipFile(p) as z:
    names=set(z.namelist())
    meta=[n for n in names if n.startswith('package/services/metadata/core-properties/') and n.endswith('.psmdcp')]
    expect={'_rels/.rels',id+'.nuspec','README.md',source,example,'[Content_Types].xml',*meta}
    assert len(meta)==1 and names==expect, f'Unexpected NuGet payload: {names-expect}'
    assert z.read(source)==Path('TrafficWatch/Models/Dashboard/AddonInfo.cs').read_bytes(), 'Source differs'
    assert z.read(example)==Path('DeveloperPackage/addon.example.json').read_bytes(), 'Example differs'
    root=ET.fromstring(z.read(id+'.nuspec'))
    def find(k): return root.find('.//{*}'+k)
    assert find('id').text==id and find('version').text==version
    assert find('repository').attrib['url']=='https://github.com/hamerstandr/TrafficWatch'
    content=find('contentFiles')
    assert content is not None
    assert len(content)==2 and all(x.attrib.get('buildAction','').lower()=='none' and x.attrib.get('copyToOutput','false').lower()!='true' for x in content), 'Unexpected compile/copy metadata'
print('Verified source-only NuGet metadata, source and example; no DLL, EXE, build scripts or executable payload.')
