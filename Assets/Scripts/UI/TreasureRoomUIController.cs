using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class TreasureRoomUIController : MonoBehaviour
{
    private readonly List<TreasureBuffDefinition> buffPool = new()
    {
        new(TreasureBuffType.FirstTurnEnergyPlusThree, "起手爆发", "第一个玩家回合费用 +3"),
        new(TreasureBuffType.FromThirdTurnEnergyPlusOne, "稳定补给", "从第三个玩家回合开始，玩家回合费用 +1"),
        new(TreasureBuffType.CardsPerTurnPlusOne, "更多选择", "每回合抽牌数 +1"),
        new(TreasureBuffType.PlayerTurnStartBlockSeven, "守护姿态", "每个玩家回合开始前获得 7 点格挡"),
        new(TreasureBuffType.FirstTurnEnergyMinusOneThenPlusOne, "蓄势待发", "第一个玩家回合费用 -1，之后每回合费用 +1"),
        new(TreasureBuffType.FirstTurnEnemyWeakThree, "先发制敌", "第一个玩家回合开始时给予怪物 3 层虚弱"),
    };

    public UIDocument uiDocument;
    public string activeSceneName = "Treasure";
    public string rootName = "TreasurePanel";
    public string mainPanelName = "TreasureMainPanel";
    public string chooseBuffButtonName = "ChooseBuffButton";
    public string returnMapButtonName = "ReturnMapButton";
    public string choicePanelName = "BuffChoicePanel";
    public string optionOneName = "BuffOptionOne";
    public string optionTwoName = "BuffOptionTwo";
    public string optionOneTitleName = "BuffOptionOneTitle";
    public string optionOneDescriptionName = "BuffOptionOneDescription";
    public string optionTwoTitleName = "BuffOptionTwoTitle";
    public string optionTwoDescriptionName = "BuffOptionTwoDescription";
    public string okButtonName = "ConfirmBuffButton";

    public Color normalBorderColor = new(0.34f, 0.26f, 0.18f, 1f);
    public Color selectedBorderColor = new(1f, 0.82f, 0.24f, 1f);

    private VisualElement root;
    private VisualElement mainPanel;
    private VisualElement choicePanel;
    private Button chooseBuffButton;
    private Button returnMapButton;
    private Button optionOne;
    private Button optionTwo;
    private Label optionOneTitle;
    private Label optionOneDescription;
    private Label optionTwoTitle;
    private Label optionTwoDescription;
    private Button okButton;
    private TreasureBuffDefinition[] currentChoices = Array.Empty<TreasureBuffDefinition>();
    private int selectedChoiceIndex = -1;
    private bool hasChosenBuff;
    private string lastSceneName;

    private void Awake()
    {
        ResolveReferences();
        CacheElements();
        SetVisible(false);
    }

    private void OnEnable()
    {
        ResolveReferences();
        CacheElements();
        RegisterCallbacks();
        RefreshForActiveScene();
    }

    private void OnDisable()
    {
        UnregisterCallbacks();
    }

    private void Update()
    {
        RefreshForActiveScene();
    }

    private void ResolveReferences()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }
    }

    private void CacheElements()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
        {
            return;
        }

        root = uiDocument.rootVisualElement.Q<VisualElement>(rootName) ?? uiDocument.rootVisualElement;
        mainPanel = uiDocument.rootVisualElement.Q<VisualElement>(mainPanelName);
        choicePanel = uiDocument.rootVisualElement.Q<VisualElement>(choicePanelName);
        chooseBuffButton = uiDocument.rootVisualElement.Q<Button>(chooseBuffButtonName);
        returnMapButton = uiDocument.rootVisualElement.Q<Button>(returnMapButtonName);
        optionOne = uiDocument.rootVisualElement.Q<Button>(optionOneName);
        optionTwo = uiDocument.rootVisualElement.Q<Button>(optionTwoName);
        optionOneTitle = uiDocument.rootVisualElement.Q<Label>(optionOneTitleName);
        optionOneDescription = uiDocument.rootVisualElement.Q<Label>(optionOneDescriptionName);
        optionTwoTitle = uiDocument.rootVisualElement.Q<Label>(optionTwoTitleName);
        optionTwoDescription = uiDocument.rootVisualElement.Q<Label>(optionTwoDescriptionName);
        okButton = uiDocument.rootVisualElement.Q<Button>(okButtonName);
    }

    private void RegisterCallbacks()
    {
        UnregisterCallbacks();

        if (chooseBuffButton != null)
        {
            chooseBuffButton.clicked += OpenChoices;
        }

        if (returnMapButton != null)
        {
            returnMapButton.clicked += ReturnToMap;
        }

        if (optionOne != null)
        {
            optionOne.clicked += SelectFirstChoice;
        }

        if (optionTwo != null)
        {
            optionTwo.clicked += SelectSecondChoice;
        }

        if (okButton != null)
        {
            okButton.clicked += ConfirmChoice;
        }
    }

    private void UnregisterCallbacks()
    {
        if (chooseBuffButton != null)
        {
            chooseBuffButton.clicked -= OpenChoices;
        }

        if (returnMapButton != null)
        {
            returnMapButton.clicked -= ReturnToMap;
        }

        if (optionOne != null)
        {
            optionOne.clicked -= SelectFirstChoice;
        }

        if (optionTwo != null)
        {
            optionTwo.clicked -= SelectSecondChoice;
        }

        if (okButton != null)
        {
            okButton.clicked -= ConfirmChoice;
        }
    }

    private void RefreshForActiveScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        bool active = sceneName == activeSceneName;

        if (active && lastSceneName != sceneName)
        {
            hasChosenBuff = false;
            selectedChoiceIndex = -1;
            DisableLegacyBackButtons();
            ShowMainPanel();
        }

        lastSceneName = sceneName;
        SetVisible(active);
        RefreshMainButtons();
    }

    private void OpenChoices()
    {
        currentChoices = RollChoices();
        selectedChoiceIndex = -1;
        ApplyChoiceText();
        SetChoicePanelVisible(true);
        SetMainPanelVisible(false);
        RefreshSelection();
    }

    private TreasureBuffDefinition[] RollChoices()
    {
        PlayerRunState runState = ResolvePlayerRunState();
        List<TreasureBuffDefinition> availableBuffs = new();

        foreach (TreasureBuffDefinition buff in buffPool)
        {
            if (!runState.HasBuff(buff.Type))
            {
                availableBuffs.Add(buff);
            }
        }

        if (availableBuffs.Count <= 0)
        {
            availableBuffs.AddRange(buffPool);
        }

        int firstIndex = UnityEngine.Random.Range(0, availableBuffs.Count);
        TreasureBuffDefinition first = availableBuffs[firstIndex];
        availableBuffs.RemoveAt(firstIndex);

        TreasureBuffDefinition second = first;
        if (availableBuffs.Count > 0)
        {
            second = availableBuffs[UnityEngine.Random.Range(0, availableBuffs.Count)];
        }

        return new[] { first, second };
    }

    private void ApplyChoiceText()
    {
        if (currentChoices.Length < 2)
        {
            return;
        }

        if (optionOneTitle != null)
        {
            optionOneTitle.text = currentChoices[0].Name;
        }

        if (optionOneDescription != null)
        {
            optionOneDescription.text = currentChoices[0].Description;
        }

        if (optionTwoTitle != null)
        {
            optionTwoTitle.text = currentChoices[1].Name;
        }

        if (optionTwoDescription != null)
        {
            optionTwoDescription.text = currentChoices[1].Description;
        }
    }

    private void SelectFirstChoice()
    {
        SelectChoice(0);
    }

    private void SelectSecondChoice()
    {
        SelectChoice(1);
    }

    private void SelectChoice(int index)
    {
        selectedChoiceIndex = index;
        RefreshSelection();
    }

    private void ConfirmChoice()
    {
        if (selectedChoiceIndex < 0 || selectedChoiceIndex >= currentChoices.Length)
        {
            return;
        }

        ResolvePlayerRunState().AddBuff(currentChoices[selectedChoiceIndex].Type);
        hasChosenBuff = true;
        ShowMainPanel();
    }

    private PlayerRunState ResolvePlayerRunState()
    {
        PlayerRunState runState = FindFirstObjectByType<PlayerRunState>();
        if (runState != null)
        {
            return runState;
        }

        GameObject stateObject = new("Player Run State");
        return stateObject.AddComponent<PlayerRunState>();
    }

    private void ShowMainPanel()
    {
        SetChoicePanelVisible(false);
        SetMainPanelVisible(true);
        RefreshMainButtons();
    }

    private void RefreshMainButtons()
    {
        if (chooseBuffButton != null)
        {
            chooseBuffButton.style.display = hasChosenBuff ? DisplayStyle.None : DisplayStyle.Flex;
        }
    }

    private void RefreshSelection()
    {
        SetOptionSelected(optionOne, selectedChoiceIndex == 0);
        SetOptionSelected(optionTwo, selectedChoiceIndex == 1);

        if (okButton != null)
        {
            okButton.SetEnabled(selectedChoiceIndex >= 0);
        }
    }

    private void SetOptionSelected(Button option, bool selected)
    {
        if (option == null)
        {
            return;
        }

        Color borderColor = selected ? selectedBorderColor : normalBorderColor;
        float borderWidth = selected ? 8f : 3f;
        option.style.borderTopColor = borderColor;
        option.style.borderRightColor = borderColor;
        option.style.borderBottomColor = borderColor;
        option.style.borderLeftColor = borderColor;
        option.style.borderTopWidth = borderWidth;
        option.style.borderRightWidth = borderWidth;
        option.style.borderBottomWidth = borderWidth;
        option.style.borderLeftWidth = borderWidth;
    }

    private void SetVisible(bool visible)
    {
        if (uiDocument != null && uiDocument.rootVisualElement != null)
        {
            uiDocument.rootVisualElement.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void SetMainPanelVisible(bool visible)
    {
        if (mainPanel != null)
        {
            mainPanel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void SetChoicePanelVisible(bool visible)
    {
        if (choicePanel != null)
        {
            choicePanel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void ReturnToMap()
    {
        SetVisible(false);
        SceneLoadManager sceneLoadManager = FindFirstObjectByType<SceneLoadManager>();
        sceneLoadManager?.LoadMap();
    }

    private void DisableLegacyBackButtons()
    {
        FinishRoom[] finishRooms = FindObjectsByType<FinishRoom>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (FinishRoom finishRoom in finishRooms)
        {
            if (finishRoom != null && finishRoom.gameObject.scene == SceneManager.GetActiveScene())
            {
                finishRoom.gameObject.SetActive(false);
            }
        }
    }

    private readonly struct TreasureBuffDefinition
    {
        public TreasureBuffDefinition(TreasureBuffType type, string name, string description)
        {
            Type = type;
            Name = name;
            Description = description;
        }

        public TreasureBuffType Type { get; }
        public string Name { get; }
        public string Description { get; }
    }
}
