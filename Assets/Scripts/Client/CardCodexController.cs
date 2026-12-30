using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 图鉴控制器，挂在图鉴预制体根物体上。
/// 管理卡牌图鉴和效果图鉴两个标签页的显示、筛选、搜索。
/// </summary>
public class CardCodexController : MonoBehaviour
{
    [Header("标签栏")]
    [SerializeField] private Button _cardTabButton;
    [SerializeField] private Button _effectTabButton;
    [SerializeField] private GameObject _cardPage;
    [SerializeField] private GameObject _effectPage;

    [Header("卡牌图鉴")]
    [SerializeField] private TMP_InputField _searchInput;
    [SerializeField] private Button _filterAllButton;
    [SerializeField] private Button _filterActionButton;
    [SerializeField] private Button _filterSpellButton;
    [SerializeField] private Button _filterSkillButton;
    [SerializeField] private Button _filterSpecialButton;
    [SerializeField] private Transform _cardGridContent;
    [SerializeField] private GameObject _cardEntryPrefab;

    [Header("效果图鉴")]
    [SerializeField] private Transform _effectListContent;
    [SerializeField] private GameObject _effectEntryPrefab;

    [Header("卡牌详情")]
    [SerializeField] private GameObject _cardDetailPanel;
    [SerializeField] private Image _detailCardImage;
    [SerializeField] private TMP_Text _detailNameText;
    [SerializeField] private TMP_Text _detailTypeText;
    [SerializeField] private TMP_Text _detailLevelText;
    [SerializeField] private TMP_Text _detailCountText;
    [SerializeField] private TMP_Text _detailEffectsText;
    [SerializeField] private Button _detailCloseButton;

    [Header("通用")]
    [SerializeField] private Button _closeButton;
    [SerializeField] private TransitionOverlay _transitionOverlay;

    private CardType? _currentFilter = null;
    private string _currentSearch = "";
    private List<CodexCardData> _allCards = new List<CodexCardData>();
    private readonly Dictionary<int, GameObject> _cardEntries = new Dictionary<int, GameObject>();
    private List<GameObject> _effectEntries = new List<GameObject>();

    private void Awake()
    {
        if (_closeButton != null)
            _closeButton.onClick.AddListener(OnCloseClicked);

        if (_cardTabButton != null)
            _cardTabButton.onClick.AddListener(OnCardTabClicked);
        if (_effectTabButton != null)
            _effectTabButton.onClick.AddListener(OnEffectTabClicked);

        if (_searchInput != null)
            _searchInput.onValueChanged.AddListener(OnSearchChanged);

        if (_filterAllButton != null)
            _filterAllButton.onClick.AddListener(() => SetFilter(null));
        if (_filterActionButton != null)
            _filterActionButton.onClick.AddListener(() => SetFilter(CardType.Action));
        if (_filterSpellButton != null)
            _filterSpellButton.onClick.AddListener(() => SetFilter(CardType.Spell));
        if (_filterSkillButton != null)
            _filterSkillButton.onClick.AddListener(() => SetFilter(CardType.Skill));
        if (_filterSpecialButton != null)
            _filterSpecialButton.onClick.AddListener(() => SetFilter(CardType.Special));

        if (_detailCloseButton != null)
            _detailCloseButton.onClick.AddListener(HideCardDetail);
    }

    private void OnEnable()
    {
        if (_cardDetailPanel != null) _cardDetailPanel.SetActive(false);
        LoadCardData();
        LoadEffectData();
        ShowCardPage();
    }

    private readonly Dictionary<int, string> _searchIndex = new Dictionary<int, string>();

    private void LoadCardData()
    {
        _allCards.Clear();
        var cards = CardLibrary.GetDefaultCards();
        foreach (var card in cards)
        {
            if (!_searchIndex.ContainsKey(card.cardId))
                _searchIndex[card.cardId] = card.cardName + " " + card.keyword + " " + BuildEffectsDescription(card);
            string spritePath = $"CardImages/{card.cardId}";
            _allCards.Add(new CodexCardData(
                card.cardId, card.cardName, card.cardType,
                card.deckCount, spritePath
            ));
        }
    }

    private void LoadEffectData()
    {
        ClearEffectEntries();

        // Buff descriptions
        if (BuffDefs.Descriptions != null)
        {
            foreach (var kvp in BuffDefs.Descriptions)
            {
                CreateEffectEntry(kvp.Key, kvp.Value);
            }
        }

        // Keywords
        var keywordDescs = new Dictionary<string, string>
        {
            { "Response", "响应 - 可在对手出牌时打出此牌进行响应" },
            { "Enhance", "增强 - 满足特定条件时获得额外效果" },
            { "Instant", "瞬发 - 使用后不结束出牌阶段" },
            { "Return", "归还 - 使用后返回手牌而非弃牌堆" },
            { "Choice", "选择 - 提供多个选项供选择" },
            { "Field", "场地 - 创建场地效果" },
            { "Cancel", "取消 - 特定条件下取消卡牌" },
            { "Divination", "占卜 - 可以查看牌库顶部的卡牌" },
            { "Stance", "姿态 - 创建姿态/倒计时效果" }
        };

        foreach (var kvp in keywordDescs)
        {
            CreateEffectEntry(kvp.Key, kvp.Value);
        }
    }

    private void CreateEffectEntry(string name, string description)
    {
        if (_effectEntryPrefab == null || _effectListContent == null) return;

        var go = Instantiate(_effectEntryPrefab, _effectListContent);
        go.SetActive(true);

        var texts = go.GetComponentsInChildren<TMP_Text>(true);
        if (texts.Length >= 2)
        {
            texts[0].text = name;
            texts[1].text = description;
        }
        else if (texts.Length == 1)
        {
            texts[0].text = $"{name}：{description}";
        }

        _effectEntries.Add(go);
    }

    private void ClearEffectEntries()
    {
        foreach (var entry in _effectEntries)
        {
            if (entry != null) Destroy(entry);
        }
        _effectEntries.Clear();
    }

    // --- Tab switching ---

    private void OnCardTabClicked()
    {
        ShowCardPage();
    }

    private void OnEffectTabClicked()
    {
        ShowEffectPage();
    }

    private void ShowCardPage()
    {
        if (_cardPage != null) _cardPage.SetActive(true);
        if (_effectPage != null) _effectPage.SetActive(false);
        RefreshCardGrid();
    }

    private void ShowEffectPage()
    {
        if (_cardPage != null) _cardPage.SetActive(false);
        if (_effectPage != null) _effectPage.SetActive(true);
    }

    // --- Filtering & Search ---

    private void SetFilter(CardType? type)
    {
        _currentFilter = type;
        RefreshCardGrid();
    }

    private void OnSearchChanged(string value)
    {
        _currentSearch = value?.Trim() ?? "";
        RefreshCardGrid();
    }

    private void RefreshCardGrid()
    {
        foreach (var card in _allCards)
        {
            bool visible = (!_currentFilter.HasValue || card.cardType == _currentFilter.Value)
                && (_currentSearch.Length == 0 || _searchIndex[card.cardId].IndexOf(
                    _currentSearch, System.StringComparison.OrdinalIgnoreCase) >= 0);
            if (!_cardEntries.TryGetValue(card.cardId, out var entry))
            {
                CreateCardEntry(card);
                if (!_cardEntries.TryGetValue(card.cardId, out entry)) continue;
            }
            if (entry.activeSelf != visible) entry.SetActive(visible);
        }
    }

    private void CreateCardEntry(CodexCardData card)
    {
        if (_cardEntryPrefab == null || _cardGridContent == null) return;

        var go = Instantiate(_cardEntryPrefab, _cardGridContent);
        go.SetActive(true);

        // Set card image
        var cardImage = go.GetComponent<Image>();
        if (cardImage != null)
        {
            var sprite = Resources.Load<Sprite>(card.spritePath);
            if (sprite != null)
                cardImage.sprite = sprite;
        }

        // Set deck count text
        var countTexts = go.GetComponentsInChildren<TMP_Text>(true);
        if (countTexts.Length > 0)
            countTexts[0].text = $"x{card.deckCount}";

        // Add click handler for detail view
        var button = go.GetComponent<Button>();
        if (button == null)
            button = go.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        var capturedCard = card;
        button.onClick.AddListener(() => ShowCardDetail(capturedCard));

        _cardEntries.Add(card.cardId, go);
    }

    private void ClearCardEntries()
    {
        foreach (var entry in _cardEntries.Values)
        {
            if (entry != null) Destroy(entry);
        }
        _cardEntries.Clear();
    }

    // --- Card Detail ---

    private void ShowCardDetail(CodexCardData card)
    {
        if (_cardDetailPanel == null) return;

        _cardDetailPanel.SetActive(true);

        if (_detailCardImage != null)
        {
            var sprite = Resources.Load<Sprite>(card.spritePath);
            if (sprite != null)
                _detailCardImage.sprite = sprite;
        }

        if (_detailNameText != null)
            _detailNameText.text = card.cardName ?? $"Card {card.cardId}";

        if (_detailTypeText != null)
            _detailTypeText.text = GetCardTypeName(card.cardType);

        if (_detailCountText != null)
            _detailCountText.text = $"牌组数量: x{card.deckCount}";

        // Load full card data for effects
        var fullCard = CardLibrary.GetCardById(card.cardId);
        if (fullCard != null)
        {
            if (_detailLevelText != null)
                _detailLevelText.text = $"等级 {fullCard.level}";

            if (_detailEffectsText != null)
                _detailEffectsText.text = BuildEffectsDescription(fullCard);
        }
    }

    private void HideCardDetail()
    {
        if (_cardDetailPanel != null)
            _cardDetailPanel.SetActive(false);
    }

    private string GetCardTypeName(CardType type)
    {
        switch (type)
        {
            case CardType.Action: return "行动";
            case CardType.Spell: return "法术";
            case CardType.Skill: return "技能";
            case CardType.Special: return "特殊";
            default: return type.ToString();
        }
    }

    private string BuildEffectsDescription(GameCard card)
    {
        var parts = new List<string>();

        // Keywords
        if (card.keyword != CardKeyword.None)
        {
            if ((card.keyword & CardKeyword.Response) != 0) parts.Add("响应");
            if ((card.keyword & CardKeyword.Enhance) != 0) parts.Add("增强");
            if ((card.keyword & CardKeyword.Instant) != 0) parts.Add("瞬发");
            if ((card.keyword & CardKeyword.Return) != 0) parts.Add("归还");
            if ((card.keyword & CardKeyword.Choice) != 0) parts.Add("选择");
            if ((card.keyword & CardKeyword.Field) != 0) parts.Add("场地");
            if ((card.keyword & CardKeyword.Cancel) != 0) parts.Add("反制（取消）");
            if ((card.keyword & CardKeyword.Divination) != 0) parts.Add("占卜");
            if ((card.keyword & CardKeyword.Stance) != 0) parts.Add("姿态");
        }

        // Effects
        if (card.effects != null)
        {
            foreach (var effect in card.effects)
            {
                string desc = GetEffectDescription(effect.key, effect.value);
                if (!string.IsNullOrEmpty(desc))
                    parts.Add(desc);
            }
        }

        // Grant buffs
        if (card.grantBuffs != null)
        {
            foreach (var buff in card.grantBuffs)
            {
                if (!string.IsNullOrEmpty(buff.buffName))
                    parts.Add($"获得 {buff.buffName}");
            }
        }

        if (card.grantBuffsToOpponent)
            parts.Add("效果作用于对手");

        return parts.Count > 0 ? string.Join("\n", parts) : "无特殊效果";
    }

    private string GetEffectDescription(string key, int value)
    {
        switch (key)
        {
            case "physical_damage": return $"物理伤害 {value}";
            case "magic_damage": return $"法术伤害 {value}";
            case "true_damage": return $"真实伤害 {value}";
            case "poison": return $"毒素 {value} 层";
            case "shield": return $"护盾 {value} 层";
            case "heal": return $"治疗 {value}";
            case "hp_loss": return $"生命损失 {value}";
            case "draw": return $"抽 {value} 张牌";
            case "foresee_future": return $"预见未来 {value} 张";
            case "self_hp_loss": return $"自身生命损失 {value}";
            case "unresponsive": return value > 0 ? "不可响应" : "";
            case "execute_threshold": return $"斩杀 (生命值低于 {value} 时)";
            default: return $"{key} {value}";
        }
    }

    // --- Close ---

    private void OnCloseClicked()
    {
        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(onComplete: null, setupAction: DoClose);
        }
        else
        {
            DoClose();
        }
    }

    private void DoClose()
    {
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
            canvas.gameObject.SetActive(false);
        else
            gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        ClearCardEntries();
        ClearEffectEntries();
    }
}
