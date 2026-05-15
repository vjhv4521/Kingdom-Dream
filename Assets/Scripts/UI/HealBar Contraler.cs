using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class HealBarContraler : MonoBehaviour
{
    [Header("References")]
    public Combatant combatant;
    public UIDocument uiDocument;
    public Camera targetCamera;

    [Header("Element Names")]
    public string healthBarName = "HealthBar";
    public string containerName = "HealthBarContainer";
    public string defendCountName = "DefendCount";
    public string strengthElementName = "Strength";
    public string strengthFallbackElementName = "BUFF";
    public string strengthCountName = "StrengthCount";
    public string poisonElementName = "poison";
    public string poisonCountName = "poisonCount";
    public string weakElementName = "weak";
    public string weakCountName = "weakCount";
    public string vulnerableElementName = "Vulnerbale";
    public string vulnerableCountName = "VulnerableCount";

    [Header("Position")]
    public Vector2 screenOffset = new(0f, 18f);
    public Vector2 barSize = new(300f, 34f);
    public Vector2 minimumBarSize = new(480f, 48f);
    public Vector2 statusOffset = new(0f, 44f);
    public float statusIconSpacing = 8f;
    public float fallbackWidth = 480f;
    public bool hideWhenBehindCamera = true;
    public bool hideWhenDead = true;

    [Header("Display")]
    public int healthTextFontSize = 20;

    [Header("Animation")]
    public float healthChangeDuration = 0.35f;
    [Range(0f, 1f)]
    public float highHealthThreshold = 0.65f;
    [Range(0f, 1f)]
    public float lowHealthThreshold = 0.3f;

    [Header("Debug")]
    public bool pinToScreenForDebug;
    public Vector2 debugScreenPosition = new(100f, 100f);
    public bool logMissingReferences = true;
    public bool logRuntimeState;

    private ProgressBar healthBar;
    private VisualElement healthBarContainer;
    private Label defendCountLabel;
    private VisualElement strengthElement;
    private Label strengthCountLabel;
    private VisualElement poisonElement;
    private Label poisonCountLabel;
    private VisualElement weakElement;
    private Label weakCountLabel;
    private VisualElement vulnerableElement;
    private Label vulnerableCountLabel;
    private VisualElement statusContainer;
    private readonly List<VisualElement> activeStatusOrder = new();
    private VisualElement root;
    private Bounds visualBounds;
    private Combatant anchoredCombatant;
    private Vector3 anchorWorldOffset;
    private bool hasAnchorOffset;
    private float displayedHealth;
    private bool hasInitializedHealth;
    private bool hasLoggedMissingHealthBar;
    private bool hasLoggedRuntimeState;
    private bool visible = true;

    private void Awake()
    {
        ResolveReferences();
    }

    private void Start()
    {
        ResolveReferences();
        CacheElements();
        CacheAnchorOffset();
        UpdateHealthBar();
        UpdatePosition();
    }

    private void LateUpdate()
    {
        ResolveReferences();

        if (healthBar == null)
        {
            CacheElements();
        }

        if (combatant != anchoredCombatant)
        {
            hasAnchorOffset = false;
            CacheAnchorOffset();
        }

        UpdateHealthBar();
        UpdatePosition();
    }

    private void ResolveReferences()
    {
        if (combatant == null)
        {
            combatant = GetComponent<Combatant>();
        }

        if (combatant == null)
        {
            combatant = GetComponentInParent<Combatant>();
        }

        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void CacheElements()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
        {
            if (logMissingReferences)
            {
                Debug.LogWarning($"{nameof(HealBarContraler)} needs a UIDocument on {name}.", this);
            }

            return;
        }

        root = uiDocument.rootVisualElement;
        root.style.position = Position.Absolute;
        root.style.left = 0f;
        root.style.top = 0f;
        root.style.right = 0f;
        root.style.bottom = 0f;

        healthBar = root.Q<ProgressBar>(healthBarName);
        if (healthBar == null)
        {
            healthBar = root.Q<ProgressBar>();
        }

        healthBarContainer = root.Q<VisualElement>(containerName);
        if (healthBarContainer == null && healthBar != null)
        {
            healthBarContainer = new VisualElement { name = containerName };
            healthBarContainer.style.position = Position.Absolute;
            healthBarContainer.pickingMode = PickingMode.Ignore;
            root.Add(healthBarContainer);
            healthBar.RemoveFromHierarchy();
            healthBarContainer.Add(healthBar);
        }

        defendCountLabel = root.Q<Label>(defendCountName);
        strengthElement = root.Q<VisualElement>(strengthElementName) ?? root.Q<VisualElement>(strengthFallbackElementName);
        strengthCountLabel = root.Q<Label>(strengthCountName);
        poisonElement = root.Q<VisualElement>(poisonElementName);
        poisonCountLabel = root.Q<Label>(poisonCountName);
        weakElement = root.Q<VisualElement>(weakElementName);
        weakCountLabel = root.Q<Label>(weakCountName);
        vulnerableElement = root.Q<VisualElement>(vulnerableElementName) ?? root.Q<VisualElement>("Vulnerable");
        vulnerableCountLabel = root.Q<Label>(vulnerableCountName);

        EnsureStatusContainer();
        MoveElementIntoStatusContainer(strengthElement);
        MoveElementIntoStatusContainer(poisonElement);
        MoveElementIntoStatusContainer(weakElement);
        MoveElementIntoStatusContainer(vulnerableElement);

        if (strengthCountLabel == null && strengthElement != null)
        {
            strengthCountLabel = strengthElement.Q<Label>();
        }

        if (poisonCountLabel == null && poisonElement != null)
        {
            poisonCountLabel = poisonElement.Q<Label>();
        }

        if (weakCountLabel == null && weakElement != null)
        {
            weakCountLabel = weakElement.Q<Label>();
        }

        if (vulnerableCountLabel == null && vulnerableElement != null)
        {
            vulnerableCountLabel = vulnerableElement.Q<Label>();
        }

        if (healthBar != null)
        {
            if (healthBar.parent != null)
            {
                root.style.flexGrow = 1f;
            }

            healthBar.style.position = Position.Absolute;
            healthBar.style.left = 0f;
            healthBar.style.top = 0f;
            Vector2 effectiveBarSize = GetEffectiveBarSize();
            healthBar.style.width = effectiveBarSize.x;
            healthBar.style.height = effectiveBarSize.y;
            healthBar.style.fontSize = healthTextFontSize;
            healthBar.style.opacity = 1f;
            healthBar.style.visibility = Visibility.Visible;
            healthBar.pickingMode = PickingMode.Ignore;
            healthBar.style.display = DisplayStyle.Flex;
            InitializeDisplayedHealth();
            return;
        }

        if (logMissingReferences && !hasLoggedMissingHealthBar)
        {
            hasLoggedMissingHealthBar = true;
            Debug.LogWarning($"{nameof(HealBarContraler)} could not find any ProgressBar in {uiDocument.name}.", this);
        }
    }

    private void MoveElementIntoContainer(VisualElement element)
    {
        if (element == null || healthBarContainer == null || element.parent == healthBarContainer)
        {
            return;
        }

        element.RemoveFromHierarchy();
        healthBarContainer.Add(element);
    }

    private void UpdateHealthBar()
    {
        if (!visible || combatant == null || healthBar == null)
        {
            return;
        }

        InitializeDisplayedHealth();

        float targetHealth = Mathf.Clamp(combatant.currentHealth, 0, combatant.maxHealth);
        float maxHealth = Mathf.Max(1, combatant.maxHealth);
        float changeSpeed = healthChangeDuration <= 0f ? maxHealth : maxHealth / healthChangeDuration;
        displayedHealth = Mathf.MoveTowards(displayedHealth, targetHealth, changeSpeed * Time.deltaTime);

        if (hideWhenDead && combatant.currentHealth <= 0 && displayedHealth <= 0.01f)
        {
            healthBar.style.display = DisplayStyle.None;
            return;
        }

        healthBar.lowValue = 0f;
        healthBar.highValue = maxHealth;
        healthBar.value = displayedHealth;
        healthBar.title = $"{combatant.currentHealth}/{combatant.maxHealth}";
        UpdateDefendCount();
        UpdateStatuses();
        UpdateHealthColor(targetHealth / maxHealth);

        if (logRuntimeState && !hasLoggedRuntimeState)
        {
            hasLoggedRuntimeState = true;
            Debug.Log($"{nameof(HealBarContraler)} found '{healthBarName}'. value={healthBar.value}, rootSize={root?.resolvedStyle.width}x{root?.resolvedStyle.height}, barSize={healthBar.resolvedStyle.width}x{healthBar.resolvedStyle.height}", this);
        }
    }

    private void UpdateDefendCount()
    {
        if (defendCountLabel == null)
        {
            return;
        }

        int block = combatant != null ? combatant.block : 0;
        defendCountLabel.text = block.ToString();
    }

    private void UpdateStatuses()
    {
        UpdateStatusElement(strengthElement, combatant != null && combatant.strength > 0);
        UpdateStatusElement(poisonElement, combatant != null && combatant.poison > 0);
        UpdateStatusElement(weakElement, combatant != null && combatant.weak > 0);
        UpdateStatusElement(vulnerableElement, combatant != null && combatant.vulnerable > 0);
        ArrangeActiveStatuses();

        if (strengthCountLabel != null)
        {
            strengthCountLabel.text = combatant != null ? combatant.strength.ToString() : "0";
        }

        if (poisonCountLabel != null)
        {
            poisonCountLabel.text = combatant != null ? combatant.poison.ToString() : "0";
        }

        if (weakCountLabel != null)
        {
            weakCountLabel.text = combatant != null ? combatant.weak.ToString() : "0";
        }

        if (vulnerableCountLabel != null)
        {
            vulnerableCountLabel.text = combatant != null ? combatant.vulnerable.ToString() : "0";
        }
    }

    private void UpdateStatusElement(VisualElement element, bool visible)
    {
        if (element == null)
        {
            return;
        }

        element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        element.style.position = Position.Relative;
        element.style.left = 0f;
        element.style.top = 0f;
        element.style.marginRight = statusIconSpacing;

        if (visible && !activeStatusOrder.Contains(element))
        {
            activeStatusOrder.Add(element);
        }
        else if (!visible)
        {
            activeStatusOrder.Remove(element);
        }
    }

    private void InitializeDisplayedHealth()
    {
        if (hasInitializedHealth || combatant == null)
        {
            return;
        }

        displayedHealth = Mathf.Clamp(combatant.currentHealth, 0, combatant.maxHealth);
        hasInitializedHealth = true;
    }

    private void UpdateHealthColor(float healthRatio)
    {
        bool isHigh = healthRatio > highHealthThreshold;
        bool isMid = healthRatio <= highHealthThreshold && healthRatio > lowHealthThreshold;
        bool isLow = healthRatio <= lowHealthThreshold;

        healthBar.EnableInClassList("health-high", isHigh);
        healthBar.EnableInClassList("health-mid", isMid);
        healthBar.EnableInClassList("health-low", isLow);
    }

    private void UpdatePosition()
    {
        if (!visible || healthBar == null || healthBarContainer == null || targetCamera == null || root == null)
        {
            return;
        }

        if (hideWhenDead && combatant != null && combatant.currentHealth <= 0)
        {
            healthBarContainer.style.display = DisplayStyle.None;
            return;
        }

        CacheAnchorOffset();

        Transform targetTransform = combatant != null ? combatant.transform : transform;
        Vector3 worldPosition = targetTransform.position + anchorWorldOffset;
        Vector3 screenPosition = targetCamera.WorldToScreenPoint(worldPosition);
        bool isVisible = screenPosition.z >= 0f;

        if (hideWhenBehindCamera && !isVisible)
        {
            healthBarContainer.style.display = DisplayStyle.None;
            return;
        }

        healthBarContainer.style.display = DisplayStyle.Flex;
        healthBar.style.display = DisplayStyle.Flex;

        if (pinToScreenForDebug)
        {
            healthBarContainer.style.left = debugScreenPosition.x;
            healthBarContainer.style.top = debugScreenPosition.y;
            return;
        }

        float rootWidth = root.resolvedStyle.width > 0f ? root.resolvedStyle.width : Screen.width;
        float rootHeight = root.resolvedStyle.height > 0f ? root.resolvedStyle.height : Screen.height;
        Vector2 panelPosition = new(
            screenPosition.x / Screen.width * rootWidth,
            (1f - screenPosition.y / Screen.height) * rootHeight);

        float panelX = panelPosition.x + screenOffset.x;
        float panelY = panelPosition.y + screenOffset.y;
        float width = GetEffectiveBarSize().x;

        healthBarContainer.style.left = panelX - width * 0.5f;
        healthBarContainer.style.top = panelY;
    }

    public void SetVisible(bool isVisible)
    {
        visible = isVisible;

        if (healthBarContainer != null)
        {
            healthBarContainer.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        if (healthBar != null)
        {
            healthBar.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void CalculateVisualBounds()
    {
        Transform targetTransform = combatant != null ? combatant.transform : transform;
        Renderer[] renderers = targetTransform.GetComponentsInChildren<Renderer>(true);
        bool hasBounds = false;
        visualBounds = new Bounds(targetTransform.position, Vector3.one);

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null)
            {
                continue;
            }

            if (!hasBounds)
            {
                visualBounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                visualBounds.Encapsulate(renderer.bounds);
            }
        }
    }

    private void CacheAnchorOffset()
    {
        if (combatant == null || hasAnchorOffset)
        {
            return;
        }

        CalculateVisualBounds();
        Transform targetTransform = combatant.transform;
        Vector3 anchorWorldPosition = new(visualBounds.center.x, visualBounds.min.y, targetTransform.position.z);
        anchorWorldOffset = anchorWorldPosition - targetTransform.position;
        anchoredCombatant = combatant;
        hasAnchorOffset = true;
    }

    private void EnsureStatusContainer()
    {
        if (healthBarContainer == null)
        {
            return;
        }

        statusContainer = healthBarContainer.Q<VisualElement>("StatusContainer");
        if (statusContainer == null)
        {
            statusContainer = new VisualElement { name = "StatusContainer" };
            healthBarContainer.Add(statusContainer);
        }

        statusContainer.style.position = Position.Absolute;
        statusContainer.style.left = statusOffset.x;
        statusContainer.style.top = Mathf.Max(statusOffset.y, GetEffectiveBarSize().y + 8f);
        statusContainer.style.flexDirection = FlexDirection.Row;
        statusContainer.style.alignItems = Align.Center;
        statusContainer.style.display = DisplayStyle.Flex;
        statusContainer.pickingMode = PickingMode.Ignore;
    }

    private Vector2 GetEffectiveBarSize()
    {
        float width = Mathf.Max(barSize.x, minimumBarSize.x, fallbackWidth);
        float height = Mathf.Max(barSize.y, minimumBarSize.y);
        return new Vector2(width, height);
    }

    private void MoveElementIntoStatusContainer(VisualElement element)
    {
        if (element == null || statusContainer == null || element.parent == statusContainer)
        {
            return;
        }

        element.RemoveFromHierarchy();
        statusContainer.Add(element);
    }

    private void ArrangeActiveStatuses()
    {
        if (statusContainer == null)
        {
            return;
        }

        for (int i = 0; i < activeStatusOrder.Count; i++)
        {
            VisualElement element = activeStatusOrder[i];
            if (element != null && element.parent == statusContainer)
            {
                element.BringToFront();
            }
        }
    }
}
