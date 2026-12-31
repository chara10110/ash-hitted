using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IronPageController : MonoBehaviour
{
    [Header("槽位面板")]
    [SerializeField] private GameObject _slotPanel;
    [SerializeField] private Button _slotButton0;
    [SerializeField] private TMP_Text _slotLabel0;
    [SerializeField] private Button _slotButton1;
    [SerializeField] private TMP_Text _slotLabel1;
    [SerializeField] private Button _slotButton2;
    [SerializeField] private TMP_Text _slotLabel2;
    [SerializeField] private Button _slotButton3;
    [SerializeField] private TMP_Text _slotLabel3;
    [SerializeField] private TMP_Text _hintText;

    [Header("角色栏")]
    [SerializeField] private Transform _characterBarContent;
    [SerializeField] private GameObject _characterButtonPrefab;

    [Header("角色配置面板")]
    [SerializeField] private GameObject _characterConfigPanel;
    [SerializeField] private GameObject _configPanel;
    [SerializeField] private TMP_Text _characterNameText;

    [Header("卡池选择")]
    [SerializeField] private Transform _cardPoolContent;
    [SerializeField] private GameObject _cardEntryPrefab;
    [SerializeField] private TMP_Text _selectedCardsText;

    [Header("已选卡牌区域")]
    [SerializeField] private Transform _selectedCardsArea;
    [SerializeField] private float _cardMoveDuration = 0.3f;

    [Header("卡牌预览")]
    [SerializeField] private Image _cardPreviewImage;

    [Header("被动选择")]
    [SerializeField] private Transform _passiveSlotsContent;
    [SerializeField] private GameObject _passiveSlotPrefab;

    [Header("页面滑动")]
    [SerializeField] private GameObject _cardPanel;
    [SerializeField] private GameObject _passPanel;
    [SerializeField] private Button _cardToPassButton;
    [SerializeField] private Button _passToCardButton;
    [SerializeField] private TMP_Text _panelCharacterNameText;
    [SerializeField] private float _panelSlideDuration = 0.35f;

    [Header("保存/返回")]
    [SerializeField] private Button _saveConfigButton;
    [SerializeField] private Button _backToSlotButton;
    [SerializeField] private Button _backButton;

    [Header("保存确认")]
    [SerializeField] private GameObject _saveConfirmPanel;
    [SerializeField] private Button _saveConfirmYesButton;
    [SerializeField] private Button _saveConfirmNoButton;

    [Header("过渡")]
    [SerializeField] private TransitionOverlay _transitionOverlay;
    [SerializeField] private MainPageController _mainPageController;

    private static readonly Color SelectedTint = new Color(1f, 0.85f, 0.3f, 1f);
    private static readonly Color DimmedColor = new Color(0.55f, 0.55f, 0.6f, 1f);
    private static readonly Vector2 CardEntrySize = new Vector2(120, 160);
    private static readonly Vector2 CandidateCardSize = new Vector2(210, 280);

    private Client _client;
    private IronConfig _currentConfig;
    private string _currentCharacterId;
    private int _currentSlotIndex;
    private List<IronConfig> _allConfigs;
    private List<int> _selectedCardIndices = new List<int>();
    private List<int> _selectedPassiveIndices = new List<int>();

    private List<GameObject> _characterButtons = new List<GameObject>();
    private List<GameObject> _cardEntries = new List<GameObject>();
    private List<GameObject> _passiveSlotObjects = new List<GameObject>();
    private Dictionary<int, GameObject> _selectedCardObjects = new Dictionary<int, GameObject>();
    private HashSet<int> _animatingCards = new HashSet<int>();
    private Coroutine _slideCoroutine;
    private bool _showingCardPanel;

    private GameObject _hintPanel;
    private IronConfigSaveData _pendingSave;
    private Coroutine _previewRoutine;
    private GameObject _previewSource;

    private void OnEnable()
    {
        var cg = UIHelper.GetOrAddCanvasGroup(gameObject);
        cg.alpha = 0f;

        var canvases = GetComponentsInChildren<Canvas>(true);
        foreach (var c in canvases)
        {
            c.gameObject.SetActive(true);
            UIHelper.EnsureCanvasScaler(c);
            UIHelper.EnsureGraphicRaycaster(c);
            if (c.isRootCanvas)
                UIHelper.EnsureRenderTextureAdapter(c);
            else
                UIHelper.EnsureRenderTextureRaycaster(c);
        }

        _allConfigs = new List<IronConfig> { null, null, null, null };
        _currentConfig = null;
        _currentCharacterId = null;
        _currentSlotIndex = 0;
        _selectedCardIndices = new List<int>();
        _selectedPassiveIndices = new List<int>();

        HideCardPreview();
        ShowSlotPanel();

        BindButtons();
        LoadConfigsFromClient();
    }

    private void OnDisable()
    {
        EndSave();
        CancelInvoke(nameof(ClearHint));
        ClearHint();
        StopSlideCoroutine();
        HideCardPreview();
        StopAllCoroutines();
    }

    private void BindButtons()
    {
        if (_backButton != null)
        {
            _backButton.onClick.RemoveAllListeners();
            _backButton.onClick.AddListener(OnBackClick);
        }
        if (_saveConfigButton != null)
        {
            _saveConfigButton.onClick.RemoveAllListeners();
            _saveConfigButton.onClick.AddListener(ShowSaveConfirm);
        }
        if (_backToSlotButton != null)
        {
            _backToSlotButton.onClick.RemoveAllListeners();
            _backToSlotButton.onClick.AddListener(BackToSlotPanel);
        }
        if (_cardToPassButton != null)
        {
            _cardToPassButton.onClick.RemoveAllListeners();
            _cardToPassButton.onClick.AddListener(SlideCardToPass);
        }
        if (_passToCardButton != null)
        {
            _passToCardButton.onClick.RemoveAllListeners();
            _passToCardButton.onClick.AddListener(SlidePassToCard);
        }

        BindSlotButton(_slotButton0, 0);
        BindSlotButton(_slotButton1, 1);
        BindSlotButton(_slotButton2, 2);
        BindSlotButton(_slotButton3, 3);
    }

    private void BindSlotButton(Button btn, int index)
    {
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => EnterSlot(index));
    }

    private void ShowSlotPanel()
    {
        if (_slotPanel != null) _slotPanel.SetActive(true);
        if (_characterConfigPanel != null) _characterConfigPanel.SetActive(false);
        if (_configPanel != null) _configPanel.SetActive(false);
        if (_cardPanel != null) _cardPanel.SetActive(false);
        if (_passPanel != null) _passPanel.SetActive(false);
        if (_cardToPassButton != null) _cardToPassButton.gameObject.SetActive(false);
        if (_passToCardButton != null) _passToCardButton.gameObject.SetActive(false);
        HideCardPreview();
    }

    private void ShowCharacterConfigPanel()
    {
        if (_slotPanel != null) _slotPanel.SetActive(false);
        if (_characterConfigPanel != null) _characterConfigPanel.SetActive(true);
        if (_configPanel != null) _configPanel.SetActive(false);
        if (_cardPanel != null) _cardPanel.SetActive(false);
        if (_passPanel != null) _passPanel.SetActive(false);
        if (_cardToPassButton != null) _cardToPassButton.gameObject.SetActive(false);
        if (_passToCardButton != null) _passToCardButton.gameObject.SetActive(false);
    }

    private void LoadConfigsFromClient()
    {
        _allConfigs = new List<IronConfig> { null, null, null, null };
        if (_client != null && _client.IsLoggedIn && _client.IronConfigs != null)
        {
            var saved = _client.IronConfigs;
            _allConfigs = new List<IronConfig>(saved);
        }
        while (_allConfigs.Count < 4)
            _allConfigs.Add(null);

        UpdateSlotLabels();
    }

    private void UpdateSlotLabels()
    {
        SetSlotLabel(_slotLabel0, 0);
        SetSlotLabel(_slotLabel1, 1);
        SetSlotLabel(_slotLabel2, 2);
        SetSlotLabel(_slotLabel3, 3);
    }

    private void SetSlotLabel(TMP_Text label, int index)
    {
        if (label == null) return;
        var config = _allConfigs.Count > index ? _allConfigs[index] : null;
        bool hasConfig = config != null && !string.IsNullOrEmpty(config.characterId);
        if (hasConfig)
        {
            var def = CharacterLibrary.GetCharacter(config.characterId);
            label.text = $"栏位 {index + 1}\n{def?.characterName ?? config.characterId}";
        }
        else
        {
            label.text = $"栏位 {index + 1}";
        }
    }

    private void EnterSlot(int slotIndex)
    {
        _currentSlotIndex = slotIndex;

        var config = _allConfigs.Count > slotIndex ? _allConfigs[slotIndex] : null;
        bool hasConfig = config != null && !string.IsNullOrEmpty(config.characterId);

        HideCardPreview();
        ShowCharacterConfigPanel();
        BuildCharacterBar();

        if (hasConfig)
        {
            ApplyConfig(config);
        }
    }

    private void ApplyConfig(IronConfig config)
    {
        _currentConfig = config;
        _currentCharacterId = config.characterId;

        var def = CharacterLibrary.GetCharacter(config.characterId);
        if (def == null) return;

        _selectedCardIndices.Clear();
        if (config.selectedCardIds != null)
        {
            foreach (int cardId in config.selectedCardIds)
            {
                int idx = def.cardPoolCardIds.IndexOf(cardId);
                if (idx >= 0) _selectedCardIndices.Add(idx);
            }
        }

        _selectedPassiveIndices = config.selectedPassiveIndices != null
            ? new List<int>(config.selectedPassiveIndices)
            : new List<int> { 0, 0, 0 };

        while (_selectedPassiveIndices.Count < 3)
            _selectedPassiveIndices.Add(0);

        if (_characterNameText != null)
            _characterNameText.text = def.characterName;

        BuildCardPool(def);
        BuildPassiveSlots(def);

        RefreshCardVisuals();

        UpdateSelectedCardsText();

        ShowCardPanelWithSlide();
    }

    private void PopulateSelectedCards()
    {
        foreach (var kvp in _selectedCardObjects)
            Destroy(kvp.Value);
        _selectedCardObjects.Clear();

        if (_selectedCardsArea == null || _cardEntryPrefab == null) return;

        for (int i = 0; i < _selectedCardIndices.Count; i++)
        {
            int cardIdx = _selectedCardIndices[i];
            if (cardIdx < 0 || cardIdx >= _cardEntries.Count) continue;

            var poolEntry = _cardEntries[cardIdx];
            var selectedGo = CreateSelectedCardObject(cardIdx, poolEntry);
            _selectedCardObjects[cardIdx] = selectedGo;
        }

        for (int i = 0; i < _selectedCardIndices.Count; i++)
        {
            int cardIdx = _selectedCardIndices[i];
            if (!_selectedCardObjects.ContainsKey(cardIdx)) continue;

            var rt = _selectedCardObjects[cardIdx].GetComponent<RectTransform>();
            Vector3 targetPos = GetSelectedCardTargetPosBySlot(i);
            rt.position = targetPos;
        }
    }

    private void BackToSlotPanel()
    {
        StopSlideCoroutine();
        HideCardPreview();
        ClearCardEntries();
        ShowSlotPanel();
        UpdateSlotLabels();
    }

    private void ClearCardEntries()
    {
        foreach (var entry in _cardEntries)
            Destroy(entry);
        _cardEntries.Clear();

        foreach (var kvp in _selectedCardObjects)
            Destroy(kvp.Value);
        _selectedCardObjects.Clear();
        _animatingCards.Clear();
    }

    private void BuildCharacterBar()
    {
        if (_characterBarContent == null || _characterButtonPrefab == null) return;

        foreach (var btn in _characterButtons)
            Destroy(btn);
        _characterButtons.Clear();

        EnsureLayoutGroup(_characterBarContent, layoutSpacing: 8f, vertical: true);

        var characters = CharacterLibrary.GetAllCharacters();
        foreach (var character in characters)
        {
            var go = Instantiate(_characterButtonPrefab, _characterBarContent);
            var btn = go.GetComponent<Button>();
            var label = go.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = character.characterName;

            var portraitSprite = CharacterLibrary.LoadPortraitSprite(character.characterId);
            if (portraitSprite != null)
            {
                var image = go.GetComponent<Image>();
                if (image != null)
                {
                    image.sprite = portraitSprite;
                    image.preserveAspect = true;
                }
            }

            var capturedId = character.characterId;
            btn.onClick.AddListener(() => SelectCharacter(capturedId));

            _characterButtons.Add(go);
        }
    }

    private void EnsureLayoutGroup(Transform container, float layoutSpacing, bool vertical = false)
    {
        var rt = container.GetComponent<RectTransform>();
        if (rt == null) return;

        if (vertical)
        {
            var hlg = container.GetComponent<HorizontalLayoutGroup>();
            if (hlg != null) Destroy(hlg);

            var layout = container.GetComponent<VerticalLayoutGroup>();
            if (layout == null) layout = container.gameObject.AddComponent<VerticalLayoutGroup>();

            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = layoutSpacing;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
        }
        else
        {
            var vlg = container.GetComponent<VerticalLayoutGroup>();
            if (vlg != null) Destroy(vlg);

            var layout = container.GetComponent<HorizontalLayoutGroup>();
            if (layout == null) layout = container.gameObject.AddComponent<HorizontalLayoutGroup>();

            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = layoutSpacing;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
        }
    }

    private void SelectCharacter(string characterId)
    {
        var savedConfig = _allConfigs.Count > _currentSlotIndex ? _allConfigs[_currentSlotIndex] : null;
        if (savedConfig != null && savedConfig.characterId == characterId)
        {
            ApplyConfig(savedConfig);
            return;
        }

        _currentCharacterId = characterId;
        _currentConfig = new IronConfig
        {
            characterId = characterId,
            selectedCardIds = new List<int>(),
            selectedPassiveIndices = new List<int>()
        };
        _selectedCardIndices.Clear();
        _selectedPassiveIndices.Clear();

        var def = CharacterLibrary.GetCharacter(characterId);
        if (def == null) return;

        if (_characterNameText != null)
            _characterNameText.text = def.characterName;

        BuildCardPool(def);
        BuildPassiveSlots(def);

        RefreshCardVisuals();
        UpdateSelectedCardsText();

        ShowCardPanelWithSlide();
    }

    private void BuildCardPool(CharacterDef def)
    {
        if (_cardPoolContent == null || _cardEntryPrefab == null) return;

        foreach (var entry in _cardEntries)
            Destroy(entry);
        _cardEntries.Clear();

        EnsureLayoutGroup(_cardPoolContent, layoutSpacing: 16f);
        var scroll = _cardPoolContent.GetComponentInParent<ScrollRect>(true);
        if (scroll != null)
        {
            scroll.scrollSensitivity = 120f;
            scroll.StopMovement();
            scroll.horizontalNormalizedPosition = 0f;
            // Keep the gaps between cards draggable too.
            if (!scroll.content.TryGetComponent<Graphic>(out _))
                scroll.content.gameObject.AddComponent<Image>().color = Color.clear;
            if (!scroll.content.TryGetComponent<CardPoolInput>(out _))
                scroll.content.gameObject.AddComponent<CardPoolInput>();
        }

        for (int i = 0; i < def.cardPoolCardIds.Count; i++)
        {
            int cardId = def.cardPoolCardIds[i];
            var card = CardLibrary.GetCardById(cardId);
            if (card == null) continue;

            var go = Instantiate(_cardEntryPrefab, _cardPoolContent);

            var cardImage = go.GetComponent<Image>();
            var sprite = Resources.Load<Sprite>($"CardImages/{cardId}");
            if (cardImage != null && sprite != null)
            {
                cardImage.sprite = sprite;
                cardImage.preserveAspect = true;
                cardImage.color = Color.white;
            }

            var rt = go.GetComponent<RectTransform>();
            if (rt != null) rt.sizeDelta = CandidateCardSize;

            var le = go.GetComponent<LayoutElement>();
            if (le == null) le = go.AddComponent<LayoutElement>();
            le.preferredWidth = CandidateCardSize.x;
            le.preferredHeight = CandidateCardSize.y;

            var label = go.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = card.cardName;

            var btn = go.GetComponent<Button>();
            int capturedIndex = i;
            btn.onClick.AddListener(() => ToggleCardSelection(capturedIndex));

            BindPreview(go);
            AddSelectionBorder(go.transform);

            _cardEntries.Add(go);
        }

        RefreshCardVisuals();
        UpdateSelectedCardsText();
    }

    private void ToggleCardSelection(int index)
    {
        if (_animatingCards.Contains(index)) return;
        HideCardPreview();

        if (_selectedCardIndices.Contains(index))
        {
            DeselectCard(index);
        }
        else
        {
            if (_selectedCardIndices.Count >= 3)
            {
                ShowHint("已选满 3 张，请先点击已选牌取消");
                return;
            }
            SelectCard(index);
        }
        RefreshCardVisuals();
        UpdateSelectedCardsText();
    }

    private void SelectCard(int index)
    {
        _selectedCardIndices.Add(index);
        _animatingCards.Add(index);

        var poolEntry = _cardEntries[index];
        var poolRt = poolEntry.GetComponent<RectTransform>();

        var selectedGo = CreateSelectedCardObject(index, poolEntry);

        _selectedCardObjects[index] = selectedGo;

        var selectedRt = selectedGo.GetComponent<RectTransform>();

        Vector3 worldStart = poolRt.position;
        selectedRt.position = worldStart;

        RebuildSelectedCardPositions(index, _cardMoveDuration, () => _animatingCards.Remove(index));
    }

    private void DeselectCard(int index)
    {
        if (!_selectedCardObjects.ContainsKey(index)) return;

        _animatingCards.Add(index);
        _selectedCardIndices.Remove(index);

        var selectedGo = _selectedCardObjects[index];
        var selectedRt = selectedGo.GetComponent<RectTransform>();

        var poolEntry = _cardEntries[index];
        var poolRt = poolEntry.GetComponent<RectTransform>();

        Vector3 worldStart = selectedRt.position;
        Vector3 worldEnd = poolRt.position;

        StartCoroutine(AnimateCardMove(selectedRt, worldStart, worldEnd, _cardMoveDuration, () =>
        {
            _animatingCards.Remove(index);
            _selectedCardObjects.Remove(index);
            if (_previewSource == selectedGo) HideCardPreview();
            Destroy(selectedGo);
            RebuildSelectedCardPositions(-1, _cardMoveDuration * 0.5f, null);
        }));
    }

    private GameObject CreateSelectedCardObject(int index, GameObject poolEntry)
    {
        var selectedGo = Instantiate(_cardEntryPrefab, _selectedCardsArea);
        var selectedImg = selectedGo.GetComponent<Image>();
        var poolImg = poolEntry.GetComponent<Image>();
        if (selectedImg != null && poolImg != null)
        {
            selectedImg.sprite = poolImg.sprite;
            selectedImg.preserveAspect = true;
            selectedImg.color = Color.white;
        }

        var selectedRt = selectedGo.GetComponent<RectTransform>();
        selectedRt.sizeDelta = CardEntrySize;

        var label = selectedGo.GetComponentInChildren<TMP_Text>();
        if (label != null) label.text = "";

        int capturedIndex = index;
        var btn = selectedGo.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(() => ToggleCardSelection(capturedIndex));
        }

        BindPreview(selectedGo);
        return selectedGo;
    }

    private void RebuildSelectedCardPositions(int animatingIndex, float duration, System.Action onDone)
    {
        for (int i = 0; i < _selectedCardIndices.Count; i++)
        {
            int cardIdx = _selectedCardIndices[i];
            if (!_selectedCardObjects.ContainsKey(cardIdx)) continue;

            var rt = _selectedCardObjects[cardIdx].GetComponent<RectTransform>();
            Vector3 targetPos = GetSelectedCardTargetPosBySlot(i);

            if (cardIdx == animatingIndex)
            {
                StartCoroutine(AnimateCardMove(rt, rt.position, targetPos, duration, onDone));
            }
            else
            {
                StartCoroutine(AnimateCardMove(rt, rt.position, targetPos, duration, null));
            }
        }
    }

    private Vector3 GetSelectedCardTargetPosBySlot(int slotIndex)
    {
        var areaRt = _selectedCardsArea.GetComponent<RectTransform>();
        float spacing = CardEntrySize.x + 20f;
        float startX = -areaRt.rect.width * areaRt.pivot.x + CardEntrySize.x / 2f;

        float x = startX + slotIndex * spacing;
        return _selectedCardsArea.TransformPoint(new Vector3(x, 0f, 0f));
    }

    private IEnumerator AnimateCardMove(RectTransform rt, Vector3 startWorld, Vector3 endWorld, float duration, System.Action onDone)
    {
        if (rt == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            rt.position = Vector3.Lerp(startWorld, endWorld, t);
            yield return null;
        }

        rt.position = endWorld;
        onDone?.Invoke();
    }

    private void RefreshCardVisuals()
    {
        for (int i = 0; i < _cardEntries.Count; i++)
        {
            var entry = _cardEntries[i];
            var img = entry.GetComponent<Image>();
            bool selected = _selectedCardIndices.Contains(i);

            if (img != null)
                img.color = selected || _selectedCardIndices.Count >= 3 ? DimmedColor : Color.white;

            var border = entry.transform.Find("SelectionBorder");
            if (border != null)
                border.gameObject.SetActive(selected);
        }
    }

    private void UpdateSelectedCardsText()
    {
        if (_selectedCardsText == null) return;
        var def = CharacterLibrary.GetCharacter(_currentCharacterId);
        if (def == null) return;

        var names = new List<string>();
        foreach (int idx in _selectedCardIndices)
        {
            if (idx >= 0 && idx < def.cardPoolCardIds.Count)
            {
                var card = CardLibrary.GetCardById(def.cardPoolCardIds[idx]);
                if (card != null) names.Add(card.cardName);
            }
        }
        _selectedCardsText.text = $"已选 {names.Count}/3: {string.Join(", ", names)}";
    }

    // EventSystem raycasts respect the viewport mask and panels covering the cards.
    private void BindPreview(GameObject entry)
    {
        var hover = entry.AddComponent<HoverTrigger>();
        hover.OnHoverEnter += () =>
        {
            HideCardPreview();
            _previewSource = entry;
            _previewRoutine = StartCoroutine(ShowPreviewAfterDelay(entry));
        };
        hover.OnHoverExit += () =>
        {
            if (_previewSource == entry) HideCardPreview();
        };
    }

    private IEnumerator ShowPreviewAfterDelay(GameObject entry)
    {
        yield return new WaitForSecondsRealtime(0.5f);
        _previewRoutine = null;
        if (entry == null || !entry.activeInHierarchy || Input.GetMouseButton(0)) yield break;
        ShowCardPreview(entry.GetComponent<Image>().sprite);
    }

    private void ShowCardPreview(Sprite sprite)
    {
        if (_cardPreviewImage == null || sprite == null) return;

        var rootCanvas = GetComponentInChildren<Canvas>();
        if (rootCanvas != null && _cardPreviewImage.transform.parent != rootCanvas.transform)
            _cardPreviewImage.transform.SetParent(rootCanvas.transform, false);

        _cardPreviewImage.transform.SetAsLastSibling();
        _cardPreviewImage.raycastTarget = false;
        _cardPreviewImage.sprite = sprite;
        _cardPreviewImage.preserveAspect = true;
        _cardPreviewImage.color = Color.white;

        var rt = _cardPreviewImage.rectTransform;
        rt.sizeDelta = new Vector2(360, 504);
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = new Vector2(40f, 0f);

        _cardPreviewImage.gameObject.SetActive(true);
    }

    private void HideCardPreview()
    {
        if (_previewRoutine != null) StopCoroutine(_previewRoutine);
        _previewRoutine = null;
        _previewSource = null;
        if (_cardPreviewImage != null)
            _cardPreviewImage.gameObject.SetActive(false);
    }

    private void BuildPassiveSlots(CharacterDef def)
    {
        if (_passiveSlotsContent == null || _passiveSlotPrefab == null) return;

        foreach (var obj in _passiveSlotObjects)
            Destroy(obj);
        _passiveSlotObjects.Clear();

        EnsureLayoutGroup(_passiveSlotsContent, layoutSpacing: 25f);

        var savedIndices = _selectedPassiveIndices != null
            ? new List<int>(_selectedPassiveIndices)
            : new List<int>();
        _selectedPassiveIndices = new List<int>();

        for (int slotIdx = 0; slotIdx < def.passiveSlots.Count; slotIdx++)
        {
            var slot = def.passiveSlots[slotIdx];
            var go = Instantiate(_passiveSlotPrefab, _passiveSlotsContent);
            _passiveSlotObjects.Add(go);

            var slotLabel = go.transform.Find("slot");
            if (slotLabel != null)
            {
                slotLabel.localScale = Vector3.one;
                var txt = slotLabel.GetComponent<TMP_Text>();
                if (txt != null) txt.text = slot.slotName;
            }

            string[] optionNames = { "op", "op (1)", "op (2)" };
            for (int optionIdx = 0; optionIdx < slot.options.Count && optionIdx < optionNames.Length; optionIdx++)
            {
                var option = slot.options[optionIdx];
                var optionContainer = go.transform.Find(optionNames[optionIdx]);
                if (optionContainer == null) continue;

                var descText = optionContainer.Find("descript");
                if (descText != null)
                {
                    var txt = descText.GetComponent<TMP_Text>();
                    if (txt != null) txt.text = option.description;
                }

                var btn = optionContainer.GetComponent<Button>();
                if (btn != null)
                {
                    int capturedSlotIdx = slotIdx;
                    int capturedOptionIdx = optionIdx;
                    btn.onClick.AddListener(() => SelectPassive(capturedSlotIdx, capturedOptionIdx, go));
                }
            }

            int sel = slotIdx < savedIndices.Count ? savedIndices[slotIdx] : 0;
            _selectedPassiveIndices.Add(sel);
            SelectPassive(slotIdx, sel, go);
        }
    }

    private static void AddSelectionBorder(Transform parent)
    {
        var frame = new GameObject("SelectionBorder", typeof(RectTransform)).GetComponent<RectTransform>();
        frame.SetParent(parent, false);
        frame.anchorMin = Vector2.zero;
        frame.anchorMax = Vector2.one;
        frame.offsetMin = frame.offsetMax = Vector2.zero;
        for (int i = 0; i < 4; i++)
        {
            var edge = new GameObject("Edge", typeof(Image)).GetComponent<Image>();
            edge.raycastTarget = false;
            edge.color = SelectedTint;
            var rt = edge.rectTransform;
            rt.SetParent(frame, false);
            bool horizontal = i < 2;
            float side = i % 2;
            rt.anchorMin = horizontal ? new Vector2(0, side) : new Vector2(side, 0);
            rt.anchorMax = horizontal ? new Vector2(1, side) : new Vector2(side, 1);
            rt.pivot = rt.anchorMin;
            rt.sizeDelta = horizontal ? new Vector2(0, 4) : new Vector2(4, 0);
            rt.anchoredPosition = Vector2.zero;
        }
    }

    private void SelectPassive(int slotIdx, int optionIdx, GameObject slotGo)
    {
        if (slotIdx >= _selectedPassiveIndices.Count) return;
        _selectedPassiveIndices[slotIdx] = optionIdx;

        string[] optionNames = { "op", "op (1)", "op (2)" };
        for (int i = 0; i < optionNames.Length; i++)
        {
            var optContainer = slotGo.transform.Find(optionNames[i]);
            if (optContainer == null) continue;
            var highlight = optContainer.Find("hl");
            if (highlight != null)
            {
                if (highlight.Find("SelectionBorder") == null) AddSelectionBorder(highlight);
                highlight.gameObject.SetActive(i == optionIdx);
            }
        }
    }

    private void ShowSaveConfirm()
    {
        if (_saveConfirmPanel != null)
        {
            _saveConfirmPanel.SetActive(true);
            if (_saveConfirmYesButton != null)
            {
                _saveConfirmYesButton.onClick.RemoveAllListeners();
                _saveConfirmYesButton.onClick.AddListener(() => { _saveConfirmPanel.SetActive(false); OnSaveConfig(); });
            }
            if (_saveConfirmNoButton != null)
            {
                _saveConfirmNoButton.onClick.RemoveAllListeners();
                _saveConfirmNoButton.onClick.AddListener(() => _saveConfirmPanel.SetActive(false));
            }
            return;
        }
        OnSaveConfig();
    }

    private void OnSaveConfig()
    {
        if (_currentConfig == null || string.IsNullOrEmpty(_currentConfig.characterId))
        {
            ShowHint("请先选择角色");
            return;
        }

        var def = CharacterLibrary.GetCharacter(_currentConfig.characterId);
        if (def == null) return;

        if (_pendingSave != null) return;
        var config = new IronConfig
        {
            characterId = def.characterId,
            selectedCardIds = new List<int>(),
            selectedPassiveIndices = new List<int>(_selectedPassiveIndices)
        };
        foreach (int idx in _selectedCardIndices)
        {
            if (idx >= 0 && idx < def.cardPoolCardIds.Count)
                config.selectedCardIds.Add(def.cardPoolCardIds[idx]);
        }

        if (config.selectedCardIds.Count != 3)
        {
            ShowHint("请选择3张角色牌");
            return;
        }

        if (_client != null && _client.IsConnected)
        {
            var saveData = new IronConfigSaveData
            {
                slotIndex = _currentSlotIndex,
                config = config
            };
            var msg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_IRON_CONFIG,
                data = JsonUtility.ToJson(saveData)
            };
            _pendingSave = saveData;
            _client.OnIronConfigsData += ConfirmSave;
            Invoke(nameof(SaveTimeout), 6f);
            ShowHint("正在保存配置…");
            _client.Send(JsonUtility.ToJson(msg));
            _client.SendConfigIndexSelect(_currentSlotIndex);
            // Legacy servers ACK rejected saves too. Read back the slot on the same connection.
            _client.Send(JsonUtility.ToJson(new NetworkMessage { type = NetworkMessage.TYPE_IRON_CONFIG_LOAD }));
        }
        else
        {
            ShowHint("未连接到服务器");
        }
    }

    private void ConfirmSave(IronConfigsData data)
    {
        var pending = _pendingSave;
        if (pending == null) return;
        EndSave();
        var slot = pending.slotIndex;
        if (data?.configs == null || data.configs.Count <= slot ||
            JsonUtility.ToJson(data.configs[slot]) != JsonUtility.ToJson(pending.config))
        {
            ShowHint("保存失败，请重试");
            return;
        }

        _allConfigs[slot] = data.configs[slot];
        if (_currentSlotIndex == slot && _currentCharacterId == pending.config.characterId)
            _currentConfig = pending.config;
        UpdateSlotLabels();
        ShowHint($"配置保存成功（栏位 {slot + 1}）");
    }

    private void EndSave()
    {
        CancelInvoke(nameof(SaveTimeout));
        if (_client != null) _client.OnIronConfigsData -= ConfirmSave;
        _pendingSave = null;
    }

    private void SaveTimeout()
    {
        EndSave();
        ShowHint("未收到保存确认，请重试");
    }

    private void ShowHint(string text)
    {
        if (_hintText == null)
        {
            var canvas = GetComponentInChildren<Canvas>();
            var panel = new GameObject("ConfigHint", typeof(Image)).GetComponent<Image>();
            panel.rectTransform.SetParent(canvas.transform, false);
            panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.88f);
            panel.rectTransform.sizeDelta = new Vector2(600f, 64f);
            panel.rectTransform.anchoredPosition = Vector2.zero;
            panel.color = new Color(0.06f, 0.06f, 0.09f, 0.96f);
            panel.raycastTarget = false;
            _hintPanel = panel.gameObject;
            _hintText = new GameObject("Message", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            _hintText.rectTransform.SetParent(panel.transform, false);
            _hintText.rectTransform.sizeDelta = panel.rectTransform.sizeDelta;
            if (_selectedCardsText != null) _hintText.font = _selectedCardsText.font;
            _hintText.fontSize = 28f;
            _hintText.alignment = TextAlignmentOptions.Center;
            _hintText.raycastTarget = false;
        }
        if (_hintPanel == null) _hintPanel = _hintText.gameObject;
        _hintPanel.transform.SetAsLastSibling();
        _hintPanel.SetActive(true);
        _hintText.text = text;
        CancelInvoke(nameof(ClearHint));
        Invoke(nameof(ClearHint), 3f);
    }

    private void ClearHint()
    {
        if (_hintPanel != null) _hintPanel.SetActive(false);
    }

    public IronConfig GetActiveConfig()
    {
        return _currentConfig;
    }

    private void ShowCardPanelWithSlide()
    {
        if (_configPanel != null) _configPanel.SetActive(false);
        if (_passPanel != null) _passPanel.SetActive(false);

        if (_panelCharacterNameText != null)
        {
            var def = CharacterLibrary.GetCharacter(_currentCharacterId);
            _panelCharacterNameText.text = def != null ? def.characterName : "";
        }

        PopulateSelectedCards();

        if (_cardPanel != null)
        {
            _showingCardPanel = true;
            UpdateSwitchButtons();
            var rt = _cardPanel.GetComponent<RectTransform>();
            if (rt != null)
            {
                _cardPanel.SetActive(true);
                float offScreenX = -rt.rect.width;
                rt.anchoredPosition = new Vector2(offScreenX, rt.anchoredPosition.y);
                StopSlideCoroutine();
                _slideCoroutine = StartCoroutine(UIAnimationHelper.SlideBannerIn(rt, 0f, _panelSlideDuration));
            }
            else
            {
                _cardPanel.SetActive(true);
            }
        }
    }

    private void SlideCardToPass()
    {
        if (_cardPanel == null || _passPanel == null) return;
        if (!_showingCardPanel) return;

        var cardRt = _cardPanel.GetComponent<RectTransform>();
        var passRt = _passPanel.GetComponent<RectTransform>();
        if (cardRt == null || passRt == null) return;

        float containerWidth = cardRt.rect.width;
        float offScreenLeft = -containerWidth;
        float offScreenRight = containerWidth;

        passRt.anchoredPosition = new Vector2(offScreenLeft, passRt.anchoredPosition.y);

        StopSlideCoroutine();
        _slideCoroutine = StartCoroutine(UIAnimationHelper.SlideTwoPanels(
            cardRt, offScreenRight,
            passRt, 0f,
            _panelSlideDuration,
            () => { _showingCardPanel = false; UpdateSwitchButtons(); }
        ));
    }

    private void SlidePassToCard()
    {
        if (_cardPanel == null || _passPanel == null) return;
        if (_showingCardPanel) return;

        var cardRt = _cardPanel.GetComponent<RectTransform>();
        var passRt = _passPanel.GetComponent<RectTransform>();
        if (cardRt == null || passRt == null) return;

        float containerWidth = passRt.rect.width;
        float offScreenLeft = -containerWidth;
        float offScreenRight = containerWidth;

        cardRt.anchoredPosition = new Vector2(offScreenRight, cardRt.anchoredPosition.y);

        StopSlideCoroutine();
        _slideCoroutine = StartCoroutine(UIAnimationHelper.SlideTwoPanels(
            passRt, offScreenLeft,
            cardRt, 0f,
            _panelSlideDuration,
            () => { _showingCardPanel = true; UpdateSwitchButtons(); }
        ));
    }

    private void StopSlideCoroutine()
    {
        if (_slideCoroutine != null)
        {
            StopCoroutine(_slideCoroutine);
            _slideCoroutine = null;
        }
    }

    private void UpdateSwitchButtons()
    {
        if (_cardToPassButton != null)
            _cardToPassButton.gameObject.SetActive(_showingCardPanel);
        if (_passToCardButton != null)
            _passToCardButton.gameObject.SetActive(!_showingCardPanel);
    }

    private void OnBackClick()
    {
        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(
                onComplete: () =>
                {
                },
                setupAction: DoBack);
        }
        else
        {
            DoBack();
        }
    }

    private void DoBack()
    {
        if (_mainPageController != null)
        {
            _mainPageController.gameObject.SetActive(true);
        }
        gameObject.SetActive(false);
    }
}
