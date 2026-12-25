from pathlib import Path
import fitz
root=Path(__file__).resolve().parents[2]
doc=fitz.open(root/'output/pdf/VELNIO-NESTI-Systems.pdf')
for k,page in enumerate(doc):
 pix=page.get_pixmap(matrix=fitz.Matrix(1,1))
 pix.save(root/f'scratch/game{k+1:02}.png')
print(len(doc),len(doc.get_toc()),len(doc[-1].get_links()))
