using UnityEngine;

[CreateAssetMenu(fileName = "DrawCardEffect", menuName = "CardEffect/DrawCardEffect")]
public class DrawCardEffect : CardEffect
{
    public int defaultDrawAmount = 3;

    public override void Execute(Combatant caster, Combatant target)
    {
        Execute(caster, target, null);
    }

    public override void Execute(Combatant caster, Combatant target, CardDataSO sourceCard)
    {
        CardDeck cardDeck = FindFirstObjectByType<CardDeck>();
        if (cardDeck == null)
        {
            return;
        }

        int drawAmount = GetEffectValue(sourceCard, defaultDrawAmount);
        cardDeck.DrawCard(drawAmount);
    }
}
