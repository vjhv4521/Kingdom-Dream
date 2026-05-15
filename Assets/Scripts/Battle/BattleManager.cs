using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class BattleManager : MonoBehaviour
{
    public CardDeck cardDeck;
    public Combatant player;
    public Combatant enemy;
    public ObjectEventSO loadMapEvent;
    public PlayerRunState playerRunState;

    [Header("Battle Settings")]
    public bool startBattleOnStart;
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;
    public int maxEnergy = 3;
    public int cardsPerTurn = 5;
    public int enemyBaseDamage = 6;
    public float enemyTurnDuration = 0.8f;
    public float minEnemyActionDuration = 1.8f;
    public float returnToMapDelay = 0.35f;
    public bool alignPlayerHeightWithEnemy = true;
    public float playerHeightOffsetFromEnemy = 0f;

    [Header("Fallback Card Values")]
    public int defaultAttackDamage = 9;
    public int defaultBlock = 6;
    public int defaultHeal = 4;
    public int defaultStrength = 3;
    public int defaultPoison = 4;
    public int defaultDraw = 3;

    [Header("UI")]
    public Canvas targetCanvas;
    public TMP_Text energyText;
    public TMP_Text turnText;
    public TMP_Text enemyIntentText;
    public Button endTurnButton;
    public GameplayPanelController gameplayPanel;
    public CardUpgradeRewardUI cardUpgradeRewardUI;
    public GameWinPanelController gameWinPanelController;
    public GameOverUIController gameOverUIController;

    [Header("Rewards")]
    public int upgradeRewardCount;

    public BattleState battleState = BattleState.None;
    public int currentEnergy;
    public int CurrentTurnMaxEnergy => currentTurnMaxEnergy > 0 ? currentTurnMaxEnergy : maxEnergy;

    private bool battleStarted;
    private bool isReturningToMap;
    private EnemyActionController enemyActionController;
    private int playerTurnNumber;
    private int currentTurnMaxEnergy;

    private int EnemyDamage => (enemy != null ? enemy.GetBaseDamage(enemyBaseDamage) + enemy.strength : enemyBaseDamage);

    private void Awake()
    {
        SetPlayerVisible(false);
    }

    private void Start()
    {
        ResolveGameplayPanel();
        SetBattleUIVisible(false);

        if (startBattleOnStart)
        {
            StartBattle();
        }
    }

    public void StartBattle()
    {
        CancelInvoke(nameof(ReturnToMap));
        battleStarted = true;
        isReturningToMap = false;
        player = ResolvePlayer();
        enemy = FindEnemyInActiveScene();
        ResolvePlayerRunState();
        ResolveGameplayPanel();
        SetPlayerVisible(true);
        AlignPlayerHeightWithEnemy();
        BindPlayerHealthBar();
        SetBattleUIVisible(true);
        SetHealthBarsVisible(true);

        if (cardDeck == null)
        {
            cardDeck = FindFirstObjectByType<CardDeck>();
        }

        if (player == null || enemy == null || cardDeck == null)
        {
            Debug.LogError("BattleManager needs player, enemy, and cardDeck references.");
            return;
        }

        playerRunState?.ApplyTo(player);
        player.ResetForBattle();
        enemy.ResetForBattle();
        ResolveEnemyActionController();
        enemyActionController?.ResetActions();
        cardDeck.battleManager = this;
        gameplayPanel?.Bind(this, cardDeck);
        cardDeck.InitializeCardDeck();
        playerTurnNumber = 0;
        currentTurnMaxEnergy = maxEnergy;

        BeginPlayerTurn();
    }

    public void BeginPlayerTurn()
    {
        if (!battleStarted)
        {
            return;
        }

        if (battleState == BattleState.Won || battleState == BattleState.Lost)
        {
            return;
        }

        battleState = BattleState.PlayerTurn;
        playerTurnNumber++;
        currentTurnMaxEnergy = GetPlayerTurnEnergy();
        currentEnergy = currentTurnMaxEnergy;
        player.ClearBlock();
        player.ResolvePoison();
        CheckBattleResult();
        if (battleState != BattleState.PlayerTurn)
        {
            return;
        }

        ApplyPlayerTurnStartBuffs();
        cardDeck.DrawCard(GetPlayerTurnDrawAmount());
        UpdateUI();
    }

    public void EndPlayerTurn()
    {
        if (!battleStarted)
        {
            return;
        }

        if (battleState != BattleState.PlayerTurn)
        {
            return;
        }

        enemy?.ResolvePoison();
        CheckBattleResult();
        if (battleState != BattleState.PlayerTurn)
        {
            return;
        }

        cardDeck.DiscardHand();
        player.TickTurnDebuffs();
        BeginEnemyTurn();
    }

    public bool TryPlayCard(CardDataSO cardData)
    {
        return TryPlayCard(cardData, null);
    }

    public bool TryPlayCard(CardDataSO cardData, Combatant target)
    {
        if (!battleStarted)
        {
            return false;
        }

        if (battleState != BattleState.PlayerTurn || cardData == null)
        {
            return false;
        }

        if (currentEnergy < cardData.CardCost)
        {
            Debug.Log("Not enough energy.");
            return false;
        }

        currentEnergy -= cardData.CardCost;
        PlayPlayerCardAnimation(cardData);
        ResolveCard(cardData, target);
        SavePlayerRunState();
        CheckBattleResult();
        UpdateUI();

        return battleState == BattleState.PlayerTurn || battleState == BattleState.Won;
    }

    private void ResolveCard(CardDataSO cardData, Combatant target)
    {
        if (cardData.CardEffects != null && cardData.CardEffects.Count > 0)
        {
            Combatant resolvedTarget = target != null ? target : enemy;
            foreach (CardEffect cardEffect in cardData.CardEffects)
            {
                cardEffect?.Execute(player, resolvedTarget, cardData);
            }

            return;
        }

        int value = GetCardValue(cardData);

        switch (cardData.CardEffectType)
        {
            case CardEffectType.Damage:
                (target != null ? target : enemy).TakeDamage(player.GetCardDamage(value));
                break;
            case CardEffectType.Block:
                player.AddBlock(player.GetCardBlock(value));
                break;
            case CardEffectType.Heal:
                player.Heal(value);
                break;
            case CardEffectType.Strength:
                player.AddStrength(value);
                break;
            case CardEffectType.Poison:
                (target != null ? target : enemy).AddPoison(value);
                break;
            case CardEffectType.Draw:
                cardDeck.DrawCard(value);
                break;
        }
    }

    private void PlayPlayerCardAnimation(CardDataSO cardData)
    {
        if (player == null || cardData == null)
        {
            return;
        }

        switch (cardData.CardType)
        {
            case CardType.Attack:
                player.PlayAttackAnimation();
                break;
            case CardType.Defense:
            case CardType.Skill:
            case CardType.Abilities:
                player.PlaySkillAnimation();
                break;
        }
    }

    private int GetCardValue(CardDataSO cardData)
    {
        if (cardData.EffectValue > 0)
        {
            return cardData.EffectValue;
        }

        return cardData.CardEffectType switch
        {
            CardEffectType.Damage => defaultAttackDamage,
            CardEffectType.Block => defaultBlock,
            CardEffectType.Heal => defaultHeal,
            CardEffectType.Strength => defaultStrength,
            CardEffectType.Poison => defaultPoison,
            CardEffectType.Draw => defaultDraw,
            _ => 0,
        };
    }

    private void BeginEnemyTurn()
    {
        battleState = BattleState.EnemyTurn;
        UpdateUI();

        if (enemyActionController != null)
        {
            enemyActionController.ExecuteCurrentAction(this, player);
        }
        else
        {
            player.TakeDamage(EnemyDamage);
        }

        SavePlayerRunState();
        CheckBattleResult();

        if (battleState == BattleState.EnemyTurn)
        {
            enemy?.TickTurnDebuffs();
            Invoke(nameof(BeginPlayerTurn), Mathf.Max(enemyTurnDuration, minEnemyActionDuration));
        }
    }

    private void CheckBattleResult()
    {
        if (enemy.IsDead)
        {
            battleState = BattleState.Won;
            EndBattle();
            Debug.Log("Battle won.");
        }
        else if (player.IsDead)
        {
            battleState = BattleState.Lost;
            EndBattle();
            Debug.Log("Battle lost.");
        }
    }

    public void EndBattle()
    {
        if (isReturningToMap)
        {
            return;
        }

        isReturningToMap = true;
        CancelInvoke(nameof(BeginPlayerTurn));
        battleStarted = false;
        SavePlayerRunState();
        cardDeck?.EndBattle();
        UpdateUI();

        if (battleState == BattleState.Won)
        {
            ShowGameWinPanel();
        }
        else
        {
            ShowGameOverPanel();
        }
    }

    public void StopBattleWithoutMapReturn()
    {
        CancelInvoke(nameof(ReturnToMap));
        CancelInvoke(nameof(BeginPlayerTurn));
        isReturningToMap = false;
        battleStarted = false;
        battleState = BattleState.None;
        cardDeck?.EndBattle();
        SetBattleUIVisible(false);
        SetHealthBarsVisible(false);
        SetPlayerVisible(false);
    }

    private void ReturnToMap()
    {
        SetBattleUIVisible(false);
        SetPlayerVisible(false);

        if (loadMapEvent != null)
        {
            loadMapEvent.RaiseEvent(null, this);
        }
        else
        {
            Debug.LogWarning("BattleManager has no loadMapEvent assigned. Cannot return to map automatically.");
        }
    }

    private void ShowUpgradeReward()
    {
        SetBattleUIVisible(false);
        SetHealthBarsVisible(false);
        ResolveUpgradeRewardUI();

        if (cardUpgradeRewardUI == null)
        {
            Invoke(nameof(ReturnToMap), returnToMapDelay);
            return;
        }

        cardUpgradeRewardUI.Open(upgradeRewardCount, ReturnToMap);
    }

    private void ShowGameWinPanel()
    {
        SetBattleUIVisible(false);
        SetHealthBarsVisible(false);
        ResolveGameWinPanel();

        if (gameWinPanelController == null)
        {
            if (upgradeRewardCount > 0)
            {
                ShowUpgradeReward();
            }
            else
            {
                Invoke(nameof(ReturnToMap), returnToMapDelay);
            }

            return;
        }

        gameWinPanelController.Open(upgradeRewardCount, ReturnToMap);
    }

    private void ShowGameOverPanel()
    {
        SetBattleUIVisible(false);
        SetHealthBarsVisible(false);
        ResolveGameOverPanel();

        if (gameOverUIController == null)
        {
            Debug.LogWarning("Could not create GameOver UI. Returning to map as fallback.");
            Invoke(nameof(ReturnToMap), returnToMapDelay);
            return;
        }

        gameOverUIController.Open();
    }

    private void UpdateUI()
    {
        if (energyText != null)
        {
            energyText.text = $"{currentEnergy}/{CurrentTurnMaxEnergy}";
        }

        if (turnText != null)
        {
            turnText.text = battleState.ToString();
        }

        if (enemyIntentText != null)
        {
            enemyIntentText.text = battleState == BattleState.Won ? "" : GetEnemyIntentText();
        }

        if (enemy != null)
        {
            if (battleState == BattleState.Won || battleState == BattleState.Lost || battleState == BattleState.None)
            {
                enemy.ClearIntent();
            }
            else
            {
                enemy.SetIntent(GetEnemyIntentText());
            }
        }

        if (endTurnButton != null)
        {
            endTurnButton.interactable = battleState == BattleState.PlayerTurn;
        }

        gameplayPanel?.Refresh();
        player?.UpdateUI();
        enemy?.UpdateUI();
    }

    private void SetBattleUIVisible(bool visible)
    {
        SetTextVisible(energyText, visible);
        SetTextVisible(turnText, visible);
        SetTextVisible(enemyIntentText, visible);

        if (endTurnButton != null)
        {
            endTurnButton.gameObject.SetActive(visible);
        }

        ResolveGameplayPanel();
        gameplayPanel?.SetVisible(visible);
    }

    private void SetHealthBarsVisible(bool visible)
    {
        HealBarContraler[] healthBars = FindObjectsByType<HealBarContraler>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (HealBarContraler healthBar in healthBars)
        {
            healthBar.SetVisible(visible);
        }
    }

    private void SetTextVisible(TMP_Text text, bool visible)
    {
        if (text != null)
        {
            text.gameObject.SetActive(visible);
        }
    }

    private void SetPlayerVisible(bool visible)
    {
        if (player != null)
        {
            player.gameObject.SetActive(visible);
        }
    }

    private void AlignPlayerHeightWithEnemy()
    {
        if (!alignPlayerHeightWithEnemy || player == null || enemy == null)
        {
            return;
        }

        player.AlignVisualBottomTo(enemy.GetVisualBottomY() + playerHeightOffsetFromEnemy);
    }

    private void BindPlayerHealthBar()
    {
        if (player == null)
        {
            return;
        }

        HealBarContraler healthBar = player.GetComponent<HealBarContraler>();
        if (healthBar == null)
        {
            healthBar = FindFirstObjectByType<HealBarContraler>();
        }

        if (healthBar == null)
        {
            return;
        }

        healthBar.combatant = player;
        if (healthBar.targetCamera == null)
        {
            healthBar.targetCamera = Camera.main;
        }
    }

    private void ResolveGameplayPanel()
    {
        if (gameplayPanel != null)
        {
            gameplayPanel.Bind(this, cardDeck);
            return;
        }

        UIDocument[] documents = FindObjectsByType<UIDocument>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (UIDocument document in documents)
        {
            if (document == null || document.gameObject.name != "Gameplay Panel")
            {
                continue;
            }

            gameplayPanel = document.GetComponent<GameplayPanelController>();
            if (gameplayPanel == null)
            {
                gameplayPanel = document.gameObject.AddComponent<GameplayPanelController>();
            }

            gameplayPanel.Bind(this, cardDeck);
            return;
        }
    }

    private Combatant FindEnemyInActiveScene()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        GameObject[] rootObjects = activeScene.GetRootGameObjects();

        foreach (GameObject rootObject in rootObjects)
        {
            Combatant[] combatants = rootObject.GetComponentsInChildren<Combatant>(true);
            foreach (Combatant combatant in combatants)
            {
                if (combatant != null && combatant != player && !combatant.isPlayer)
                {
                    return combatant;
                }
            }
        }

        return enemy;
    }

    private void ResolveEnemyActionController()
    {
        enemyActionController = enemy != null ? enemy.GetComponent<EnemyActionController>() : null;
    }

    private string GetEnemyIntentText()
    {
        if (enemyActionController != null)
        {
            string intentText = enemyActionController.GetCurrentIntentText(player);
            if (!string.IsNullOrEmpty(intentText))
            {
                return intentText;
            }
        }

        return $"Enemy: {EnemyDamage}";
    }

    private Combatant ResolvePlayer()
    {
        Combatant scenePlayer = FindPlayerInActiveScene();
        if (scenePlayer != null)
        {
            return scenePlayer;
        }

        if (player != null)
        {
            return player;
        }

        if (playerPrefab != null)
        {
            Vector3 spawnPosition = playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.zero;
            Quaternion spawnRotation = playerSpawnPoint != null ? playerSpawnPoint.rotation : Quaternion.identity;
            GameObject playerObject = Instantiate(playerPrefab, spawnPosition, spawnRotation);
            Combatant spawnedPlayer = playerObject.GetComponent<Combatant>();
            if (spawnedPlayer != null)
            {
                spawnedPlayer.isPlayer = true;
            }

            return spawnedPlayer;
        }

        return null;
    }

    private void ResolvePlayerRunState()
    {
        if (playerRunState == null)
        {
            playerRunState = FindFirstObjectByType<PlayerRunState>();
        }

        if (playerRunState == null)
        {
            GameObject stateObject = new("Player Run State");
            playerRunState = stateObject.AddComponent<PlayerRunState>();
        }
    }

    private int GetPlayerTurnEnergy()
    {
        int energy = maxEnergy;

        if (playerTurnNumber == 1 && HasRunBuff(TreasureBuffType.FirstTurnEnergyPlusThree))
        {
            energy += 3;
        }

        if (playerTurnNumber >= 3 && HasRunBuff(TreasureBuffType.FromThirdTurnEnergyPlusOne))
        {
            energy += 1;
        }

        if (HasRunBuff(TreasureBuffType.FirstTurnEnergyMinusOneThenPlusOne))
        {
            energy += playerTurnNumber == 1 ? -1 : 1;
        }

        return Mathf.Max(0, energy);
    }

    private int GetPlayerTurnDrawAmount()
    {
        int drawAmount = cardsPerTurn;
        if (HasRunBuff(TreasureBuffType.CardsPerTurnPlusOne))
        {
            drawAmount += 1;
        }

        return Mathf.Max(0, drawAmount);
    }

    private void ApplyPlayerTurnStartBuffs()
    {
        if (HasRunBuff(TreasureBuffType.PlayerTurnStartBlockSeven))
        {
            player.AddBlock(7);
        }

        if (playerTurnNumber == 1 && enemy != null && HasRunBuff(TreasureBuffType.FirstTurnEnemyWeakThree))
        {
            enemy.AddWeak(3);
            enemy.PlayDebuffVFX();
        }
    }

    private bool HasRunBuff(TreasureBuffType buffType)
    {
        ResolvePlayerRunState();
        return playerRunState != null && playerRunState.HasBuff(buffType);
    }

    private void SavePlayerRunState()
    {
        if (player == null || !player.isPlayer)
        {
            return;
        }

        ResolvePlayerRunState();
        playerRunState.SaveFrom(player);
    }

    private Combatant FindPlayerInActiveScene()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        GameObject[] rootObjects = activeScene.GetRootGameObjects();

        foreach (GameObject rootObject in rootObjects)
        {
            Combatant[] combatants = rootObject.GetComponentsInChildren<Combatant>(true);
            foreach (Combatant combatant in combatants)
            {
                if (combatant != null && combatant.isPlayer)
                {
                    return combatant;
                }
            }
        }

        return null;
    }

    private void ResolveUpgradeRewardUI()
    {
        if (cardUpgradeRewardUI == null)
        {
            cardUpgradeRewardUI = FindFirstObjectByType<CardUpgradeRewardUI>(FindObjectsInactive.Include);
        }
    }

    private void ResolveGameWinPanel()
    {
        if (gameWinPanelController == null)
        {
            gameWinPanelController = FindFirstObjectByType<GameWinPanelController>(FindObjectsInactive.Include);
        }
    }

    private void ResolveGameOverPanel()
    {
        if (gameOverUIController == null)
        {
            gameOverUIController = FindFirstObjectByType<GameOverUIController>(FindObjectsInactive.Include);
        }

        if (gameOverUIController != null)
        {
            return;
        }

        GameObject gameOverObject = new("GameOver UI");
        gameOverUIController = gameOverObject.AddComponent<GameOverUIController>();
    }
}
