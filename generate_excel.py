"""Run Tools/Cards/Export runtime catalog in Unity first, then this generator."""
import argparse
import csv
import json
from pathlib import Path

import openpyxl
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side

wb = openpyxl.Workbook()
ws = wb.active
ws.title = "卡库"

root = Path(__file__).resolve().parent
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--catalog", type=Path, default=root / "Library/card_catalog.json")
args = parser.parse_args()
if not args.catalog.exists():
    parser.error("请先在 Unity 中运行 Tools/Cards/Export runtime catalog")
catalog = json.loads(args.catalog.read_text(encoding="utf-8-sig"))
columns = ("cardId cardName cardType keyword keywordParam effects enhanceCondition "
           "enhanceEffects cancelCondition choiceOptions deckCount grantBuffs "
           "grantBuffsToOpponent mustPlayFirst 备注 level mustPlayLast responseOnly "
           "responseNullifies tags").split()
headers = "ID 卡名 类型 词条 词条参数 基础效果 增强条件 增强效果 反制条件 抉择选项 牌库数量 授予状态 状态给对手 优先打出 备注 等级 最后打出 仅响应 响应抵消 标签".split()
csv_path = root / "card_library.csv"
notes = {}
if csv_path.exists():
    with csv_path.open(encoding="utf-8-sig", newline="") as stream:
        for row in csv.DictReader(stream):
            notes[row["cardId"], row["cardName"]] = row.get("备注", "")


def effects(items):
    return " / ".join(f"{e['key']}({e['value']})" for e in items)


def buff_text(buff):
    details = [f"{k}={v}" for k, v in buff.items() if k != "buffName" and v]
    return " ".join([buff["buffName"], *details])


cards = []
for i, card in enumerate(catalog["cards"]):
    card["cardType"] = catalog["types"][i]
    card["keyword"] = catalog["keywords"][i]
    card["备注"] = notes.get((str(card["cardId"]), card["cardName"]), "")
    card["effects"] = effects(card["effects"])
    card["enhanceEffects"] = effects(card["enhanceEffects"])
    card["choiceOptions"] = " / ".join(opt["description"] for opt in card["choiceOptions"])
    card["grantBuffs"] = " / ".join(map(buff_text, card["grantBuffs"]))
    card["tags"] = ", ".join(card["tags"])
    cards.append([card[k] for k in columns])

if not cards or len(set(row[0] for row in cards)) != len(cards):
    raise ValueError("空卡库或重复 ID")
with csv_path.open("w", encoding="utf-8-sig", newline="") as stream:
    writer = csv.writer(stream)
    writer.writerow(columns)
    writer.writerows(cards)

header_font = Font(name="微软雅黑", bold=True, size=11, color="FFFFFF")
header_fill = PatternFill(start_color="4472C4", end_color="4472C4", fill_type="solid")
data_font = Font(name="微软雅黑", size=10)
thin_border = Border(
    left=Side(style="thin"),
    right=Side(style="thin"),
    top=Side(style="thin"),
    bottom=Side(style="thin"),
)
wrap_align = Alignment(wrap_text=True, vertical="center")
center_align = Alignment(horizontal="center", vertical="center", wrap_text=True)

for col_idx, header in enumerate(headers, 1):
    cell = ws.cell(row=1, column=col_idx, value=header)
    cell.font = header_font
    cell.fill = header_fill
    cell.alignment = center_align
    cell.border = thin_border

for row_idx, card in enumerate(cards, 2):
    ws.row_dimensions[row_idx].height = 18 * max(2, max(len(str(v)) // 20 + 1 for v in card))
    for col_idx, value in enumerate(card, 1):
        cell = ws.cell(row=row_idx, column=col_idx, value=value)
        cell.font = data_font
        cell.border = thin_border
        if col_idx in (1, 11, 13, 14, 16, 17, 18, 19):
            cell.alignment = center_align
        else:
            cell.alignment = wrap_align

col_widths = {
    "A": 5, "B": 22, "C": 8, "D": 14, "E": 8,
    "F": 30, "G": 18, "H": 16, "I": 16,
    "J": 30, "K": 8, "L": 14, "M": 10,
    "N": 14, "O": 42, "P": 8, "Q": 14, "R": 12, "S": 14, "T": 24
}
col_widths.update(C=12, D=20, F=38, G=24, H=32, I=24, J=44, L=46, M=16)
ws.row_dimensions[1].height = 32
for col_letter, width in col_widths.items():
    ws.column_dimensions[col_letter].width = width

ws.auto_filter.ref = ws.dimensions

ws.freeze_panes = "A2"

output_path = root / "card_library.xlsx"
wb.save(output_path)
print(f"Excel generated: {output_path}")
