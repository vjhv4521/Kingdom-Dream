using UnityEngine;
using UnityEngine.UIElements;

public class EnemyIntentUIController : MonoBehaviour
{
    [Header("References")]
    public Combatant enemy;
    public EnemyActionController actionController;
    public UIDocument uiDocument;
    public Camera targetCamera;

    [Header("Sprites")]
    public Sprite attackIcon;
    public Sprite debuffIcon;
    public Sprite buffIcon;

    [Header("Element Names")]
    public string containerName = "EnemyIntentContainer";
    public string iconName = "IntentIcon";
    public string valueLabelName = "IntentValue";

    [Header("Position")]
    public Vector2 screenOffset = new(0f, -36f);
    public Vector2 size = new(92f, 46f);
    public bool hideWhenBehindCamera = true;
    public bool hideWhenDead = true;

    private VisualElement root;
    private VisualElement container;
    private VisualElement iconElement;
    private Label valueLabel;
    private Bounds visualBounds;

    private void Awake()
    {
        ResolveReferences();
        CacheElements();
    }

    private void Start()
    {
        ResolveReferences();
        CacheElements();
        Refresh();
        UpdatePosition();
    }

    private void LateUpdate()
    {
        ResolveReferences();

        if (container == null)
        {
            CacheElements();
        }

        Refresh();
        UpdatePosition();
    }

    private void ResolveReferences()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        if (enemy == null)
        {
            enemy = GetComponent<Combatant>() ?? GetComponentInParent<Combatant>();
        }

        if (enemy == null)
        {
            Combatant[] combatants = FindObjectsByType<Combatant>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (Combatant combatant in combatants)
            {
                if (combatant != null && !combatant.isPlayer)
                {
                    enemy = combatant;
                    break;
                }
            }
        }

        if (actionController == null && enemy != null)
        {
            actionController = enemy.GetComponent<EnemyActionController>();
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
            return;
        }

        root = uiDocument.rootVisualElement;
        root.style.position = Position.Absolute;
        root.style.left = 0f;
        root.style.top = 0f;
        root.style.right = 0f;
        root.style.bottom = 0f;

        container = root.Q<VisualElement>(containerName);
        iconElement = root.Q<VisualElement>(iconName);
        valueLabel = root.Q<Label>(valueLabelName);

        if (container != null)
        {
            container.pickingMode = PickingMode.Ignore;
            container.style.position = Position.Absolute;
            container.style.width = size.x;
            container.style.height = size.y;
        }
    }

    private void Refresh()
    {
        if (container == null)
        {
            return;
        }

        EnemyAction action = actionController != null ? actionController.GetCurrentAction() : null;
        if (enemy == null || action == null || action.intentType == EnemyIntentType.None || (hideWhenDead && enemy.IsDead))
        {
            container.style.display = DisplayStyle.None;
            return;
        }

        container.style.display = DisplayStyle.Flex;

        Sprite icon = action.intentIcon != null ? action.intentIcon : GetFallbackIcon(action.intentType);
        if (iconElement != null)
        {
            iconElement.style.backgroundImage = icon != null ? new StyleBackground(icon) : StyleKeyword.None;
        }

        if (valueLabel == null)
        {
            return;
        }

        if (action.intentType == EnemyIntentType.Attack)
        {
            valueLabel.text = action.GetIntentValue(enemy, FindPlayer()).ToString();
            valueLabel.style.display = DisplayStyle.Flex;
        }
        else
        {
            valueLabel.text = string.Empty;
            valueLabel.style.display = DisplayStyle.None;
        }
    }

    private Sprite GetFallbackIcon(EnemyIntentType intentType)
    {
        return intentType switch
        {
            EnemyIntentType.Attack => attackIcon,
            EnemyIntentType.Debuff => debuffIcon,
            EnemyIntentType.Buff => buffIcon,
            _ => null,
        };
    }

    private Combatant FindPlayer()
    {
        Combatant[] combatants = FindObjectsByType<Combatant>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (Combatant combatant in combatants)
        {
            if (combatant != null && combatant.isPlayer)
            {
                return combatant;
            }
        }

        return null;
    }

    private void UpdatePosition()
    {
        if (container == null || root == null || enemy == null || targetCamera == null)
        {
            return;
        }

        if (hideWhenDead && enemy.IsDead)
        {
            container.style.display = DisplayStyle.None;
            return;
        }

        CalculateVisualBounds();
        Vector3 worldPosition = new(visualBounds.center.x, visualBounds.max.y, enemy.transform.position.z);
        Vector3 screenPosition = targetCamera.WorldToScreenPoint(worldPosition);
        bool isVisible = screenPosition.z >= 0f;

        if (hideWhenBehindCamera && !isVisible)
        {
            container.style.display = DisplayStyle.None;
            return;
        }

        float rootWidth = root.resolvedStyle.width > 0f ? root.resolvedStyle.width : Screen.width;
        float rootHeight = root.resolvedStyle.height > 0f ? root.resolvedStyle.height : Screen.height;
        Vector2 panelPosition = new(
            screenPosition.x / Screen.width * rootWidth,
            (1f - screenPosition.y / Screen.height) * rootHeight);

        container.style.left = panelPosition.x - size.x * 0.5f + screenOffset.x;
        container.style.top = panelPosition.y - size.y + screenOffset.y;
    }

    private void CalculateVisualBounds()
    {
        Renderer[] renderers = enemy.GetComponentsInChildren<Renderer>(true);
        bool hasBounds = false;
        visualBounds = new Bounds(enemy.transform.position, Vector3.one);

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || renderer.GetComponentInParent<Combatant>() != enemy)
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
}
