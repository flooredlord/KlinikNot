"""python tools/catalogue.py <TITCK.xlsx>  (openpyxl, 11.12.2026)"""
import hashlib
import re
import sys
from pathlib import Path
import openpyxl

file = Path(sys.argv[1])
if hashlib.sha256(file.read_bytes()).hexdigest() != 'a056df0f0b51568a205c32bd342e719fcfc1662a4ad677fcf0c50bf000ae5247':
    raise ValueError('Verify source, date and columns before updating the catalogue')
rows = openpyxl.load_workbook(file,read_only=True,data_only=True).active.iter_rows(min_row=3,values_only=True)
out = set()
for row in rows:
    if not row[2] or not row[3] or str(row[11])!='0':
        continue
    product, ingredient, code = (' '.join(str(v).split()) for v in row[2:5])
    if not re.match('A10[AB]|C0[23789]|C10|B01AC',code):
        continue
    product = re.sub(r'-(?=\d+(?:[.,]\d+)?-MG)', ' ',product)
    name = re.split(r'\s+(?=\d|%|TABLET\b|F[İI]LM\b|ENTER[İI]K\b|KAPSÜL\b)', product,1)[0]
    if 3<=len(name)<=45:
        out.add('\t'.join([name,ingredient,code]))
Path('Medicines.tsv').write_text('\n'.join(sorted(out))+'\n',encoding='utf-8')
