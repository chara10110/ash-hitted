import openpyxl
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side

wb = openpyxl.Workbook()
ws = wb.active
ws.title = "卡库"

headers = [
    "ID", "卡名", "类型", "词条", "词条参数",
    "基础效果", "增强条件", "增强效果", "Cancel条件",
    "抉择选项", "牌库数量", "授予Buff", "Buff给对手",
    "优先打出", "备注"
]

cards = [
    [1, "欧拉", "Action", "Enhance", "", "物理伤害2", "each_played", "物理伤害1", "", "", 6, "", False, False, ""],
    [2, "奥术飞弹", "Spell", "", "", "法术伤害2", "", "", "", "", 4, "", False, False, ""],
    [3, "木大", "Action", "Response", "action", "物理伤害1", "", "", "", "", 3, "", False, False, ""],
    [4, "一闪", "Action", "Instant", "", "物理伤害2", "", "", "", "", 3, "", False, False, ""],
    [5, "擂响战鼓", "Skill", "", "", "", "", "", "", "", 1, "战鼓", False, False, "战鼓:物理伤害+1,物理受伤-1"],
    [6, "悬壶", "Spell", "", "", "", "", "", "", "", 2, "淬毒x2", True, False, "对手淬毒2"],
    [7, "不动如山", "Action", "", "", "", "", "", "", "", 2, "盾x2", False, False, "护盾2"],
    [8, "唯物之光", "Spell", "Field", "spell", "", "", "", "", "", 1, "", False, False, "场地:禁止打出法术牌"],
    [9, "净化", "Action", "Choice", "", "", "", "", "", "1.消除自身所有效果\n2.消除对方所有效果\n3.消除场地", 3, "", False, False, ""],
    [10, "偷袭", "Action", "Enhance", "", "物理伤害1", "no_damage_last_turn", "物理伤害2", "", "", 1, "", False, False, "上回合未造成伤害则额外+2物理"],
    [11, "打断施法", "Spell", "Response", "spell", "法术伤害1", "", "", "", "", 3, "", False, False, ""],
    [12, "UT", "Skill", "Choice", "", "", "", "", "", "1.双方物理和法术伤害+1\n2.双方物理和法术伤害-1", 0, "", False, False, "不洗入牌库"],
    [13, "白金之星", "Action", "", "", "", "", "", "", "", 1, "白金", False, False, "抽1;白金:欧拉获得瞬发"],
    [14, "轻装上阵", "Skill", "", "", "弃牌2张并加入2张欧拉", "", "", "", "", 1, "", False, False, ""],
    [15, "流醉拳", "Action", "Instant", "", "翻牌库顶3张并筛选", "", "", "", "", 1, "", False, False, ""],
    [16, "枪口消音器", "Skill", "", "", "", "", "", "", "", 1, "消音", False, False, "消音:欧拉给予护盾"],
    [17, "九日凌空", "Skill", "Choice", "", "不可被响应", "", "", "", "1.对对手造成2真伤\n2.自身回复2生命", 1, "", False, False, ""],
    [18, "烈阳之子", "Skill", "Choice", "", "", "", "", "", "1.回合开始对手损失1生命\n2.回合结束自身回复1生命", 0, "", False, False, "不洗入牌库;设置场地持续效果"],
    [19, "肃穆", "Action", "", "", "回复1", "", "", "", "", 1, "盾x1", False, False, ""],
    [20, "挥舞自然", "Spell", "Instant", "", "", "", "", "", "", 1, "自然", False, False, "自然:回复+1,生命损失免疫"],
    [21, "日升之屋", "Action", "", "", "日升之屋综合结算", "", "", "", "", 0, "", False, False, "不洗入牌库;对手淬毒>自身盾→拆盾等量物理;对手盾>自身毒→拆盾等量法术;对手无盾→1真伤/1法术"],
    [22, "焦土郑策", "Skill", "", "", "自身生命损失2", "", "", "", "", 1, "焦土", False, False, "焦土:物理→真实,伤害+1"],
    [23, "燃烧契约", "Skill", "", "", "自身生命损失4,抽2", "", "", "", "", 1, "", False, False, ""],
    [24, "舍吾皮肉", "Action", "Instant", "", "不可被响应/自身生命损失2", "", "", "", "", 2, "", False, False, ""],
    [25, "断汝筋骨", "Action", "Instant", "", "弃1张牌,若弃的是瞬发则本回合出牌+1", "", "", "", "", 1, "", False, False, ""],
    [26, "枪火击溃", "Action", "Return", "", "物理伤害2", "", "", "", "", 0, "", False, False, "不洗入牌库;打出后回手"],
    [27, "抵近射击", "Action", "Instant", "", "自身生命损失1/物理伤害3", "", "", "", "", 1, "", False, False, ""],
    [28, "坚毅不倒", "Skill", "", "", "自身生命损失5", "", "", "", "", 1, "坚毅", False, False, "坚毅:自身受伤害时抽1"],
    [29, "今晚的康桥", "Skill", "Field", "skill", "", "", "", "", "", 1, "", False, False, "场地:禁止打出技能牌"],
    [30, "哲学六边形", "Action", "Field", "action", "", "", "", "", "", 1, "", False, False, "场地:禁止打出行动牌"],
    [31, "鲁莽", "Action", "", "", "物理伤害4", "", "", "", "", 1, "", False, True, "必须优先打出"],
    [32, "我这把刀可是涂了毒的", "Spell", "", "", "自身生命损失1", "", "", "", "", 1, "淬毒x4", True, False, "对手淬毒4"],
    [33, "让我看看", "Skill", "", "", "", "", "", "", "", 1, "虚弱", True, False, "虚弱:对手物理/法术伤害-1"],
    [34, "终天的闭幕曲", "Spell", "", "", "", "", "", "", "", 1, "闭幕曲", False, False, "闭幕曲:对手出牌时触发扣血"],
    [35, "源石病", "Spell", "", "", "法术伤害5", "", "", "", "", 1, "淬毒x2", False, False, "自身淬毒2"],
    [36, "The World!", "Special", "", "", "抽1/不可被响应", "", "", "", "", 1, "", False, False, ""],
    [37, "开摆", "Skill", "", "", "", "", "", "", "", 1, "混乱,摆", False, False, "混乱+摆:物理/法术受伤-1"],
    [38, "高速神言", "Spell", "", "", "", "", "", "", "", 1, "混乱,极速", False, False, "混乱+极速:抽牌时多抽1张瞬发"],
    [39, "偏差认知", "Spell", "", "", "抽1", "", "", "", "", 1, "集中", False, False, "集中:法术伤害+1,物理伤害-1"],
    [40, "冰汽凝棘", "Spell", "Return", "", "法术伤害1", "", "", "", "", 2, "", False, False, "打出后回手"],
    [41, "回环连击", "Action", "Return, Cancel", "", "物理伤害1", "", "", "damage_dealt", "", 2, "", False, False, "造成伤害时触发Cancel抽牌"],
    [42, "燃烧指节", "Spell", "Cancel", "", "按已打出卡牌数x2法术伤害", "", "", "played_two_cards", "", 1, "", False, False, "本回合打出2张牌时触发Cancel抽牌"],
    [43, "PUSH!", "Skill", "Cancel", "", "自身生命损失1/抽1", "", "", "last_responded", "", 2, "", False, False, "上一张打出的是响应牌时触发Cancel抽牌"],
    [44, "蜃景", "Spell", "", "", "获盾=对手毒层数", "", "", "", "", 1, "淬毒x1", True, False, "对手淬毒1"],
    [45, "涂毒", "Spell", "", "", "", "", "", "", "", 1, "涂毒", False, False, "涂毒:造成伤害时追加淬毒"],
    [46, "虫之呼吸", "Spell", "", "", "", "", "", "", "", 1, "虫呼", False, False, "虫呼:打出法术时淬毒,免疫淬毒"],
    [47, "础-阵风", "Spell", "Instant", "", "选择弃置对手1张手牌", "", "", "", "", 1, "", False, False, "瞬发:选择并弃置对手一张手牌"],
    [48, "布阵", "Spell", "Return", "", "", "", "", "", "", 1, "盾x1", False, False, "打出后回手"],
    [49, "最后的绿宝石水花", "Spell", "Enhance", "", "按弃牌数造成法术伤害", "discard_count_gte_4", "揭示对手1张手牌", "", "", 1, "", False, False, "弃牌数≥4时增强:揭示对手手牌"],
]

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
    for col_idx, value in enumerate(card, 1):
        cell = ws.cell(row=row_idx, column=col_idx, value=value)
        cell.font = data_font
        cell.border = thin_border
        if col_idx in (1, 12):
            cell.alignment = center_align
        else:
            cell.alignment = wrap_align

col_widths = {
    "A": 5, "B": 22, "C": 8, "D": 14, "E": 8,
    "F": 30, "G": 18, "H": 16, "I": 16,
    "J": 30, "K": 8, "L": 14, "M": 10,
    "N": 8, "O": 42
}
for col_letter, width in col_widths.items():
    ws.column_dimensions[col_letter].width = width

ws.auto_filter.ref = ws.dimensions

ws.freeze_panes = "A2"

output_path = r"d:\ugame\b001\card_library.xlsx"
wb.save(output_path)
print(f"Excel generated: {output_path}")
