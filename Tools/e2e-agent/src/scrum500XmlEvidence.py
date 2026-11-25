"""Read-only XML evidence: never copies document contents into the report."""
from pathlib import Path
from xml.dom import minidom,Node
import hashlib,json,re,sys

try:
    file=Path(sys.argv[1]);inventory=int(sys.argv[2])
    if not file.is_file():
        print(json.dumps(dict(exists=False,targetInventoryId=inventory)));sys.exit(0)
    raw=file.read_bytes()
    if not 0<len(raw)<=64*1024*1024:raise ValueError('XML_SIZE_INVALID')
    if re.search(br'<!DOCTYPE|<!ENTITY',raw.replace(b'\x00',b''),re.I):raise ValueError('XML_DTD_PROHIBITED')
    document=minidom.parseString(raw)
    entries=list(document.getElementsByTagName('DocumentoIndizado'))
    def children(node,name):return [n for n in node.childNodes if n.nodeType==Node.ELEMENT_NODE and n.tagName==name]
    def value(node):return ''.join(n.data for n in node.childNodes if n.nodeType in (Node.TEXT_NODE,Node.CDATA_SECTION_NODE))
    selected=[entry for entry in entries if any(re.fullmatch(r'[0-9]+',value(n).strip()) and int(value(n).strip())==inventory for n in children(entry,'Id'))]
    target=None;typology=None;text=None
    if len(selected)==1:
        target=selected[0];types=children(target,'Tipologia_Documental');ids=children(target,'Id')
        if len(types)==len(ids)==1 and all(n.nodeType in (Node.TEXT_NODE,Node.CDATA_SECTION_NODE) for n in ids[0].childNodes+types[0].childNodes):
            typology=types[0];text=value(typology)
    def structure(node):
        attrs=sorted((node.attributes.item(i).name,node.attributes.item(i).value) for i in range(node.attributes.length)) if node.attributes else []
        if node is typology:return [node.nodeType,node.nodeName,attrs,'__SCRUM500_TARGET_TYPOLOGY__']
        return [node.nodeType,node.nodeName,attrs,node.nodeValue,[structure(n) for n in node.childNodes]]
    digest=hashlib.sha256(json.dumps(structure(document),ensure_ascii=False,separators=(',',':')).encode('utf-8')).hexdigest()
    print(json.dumps(dict(exists=True,byteLength=len(raw),rawSha256=hashlib.sha256(raw).hexdigest(),documentNodeCount=len(entries),targetInventoryId=inventory,targetMatches=len(selected),targetTypologyValid=typology is not None,targetTypologyText=text,allOtherXmlNodesDigest=digest),ensure_ascii=False))
except Exception as error:
    print(json.dumps(dict(status='failed',code=str(error) if isinstance(error,ValueError) and re.fullmatch(r'XML_[A-Z_]+',str(error)) else 'XML_READ_OR_PARSE_FAILED',type=type(error).__name__)))
    sys.exit(1)
