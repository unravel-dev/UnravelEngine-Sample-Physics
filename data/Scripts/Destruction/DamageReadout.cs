using Unravel.Core;

namespace PhysicsSample
{
    /// <summary>
    /// Writes on the text of its entity what a destructible's damage amounts to: the share of the bonds between its
    /// pieces that broke (<see cref="DestructibleComponent.brokenBondFraction"/>) and how many pieces lie broken off
    /// (<see cref="DestructibleComponent.detachedPieceCount"/>).
    /// </summary>
    public class DamageReadout : ScriptComponent
    {
        [Tooltip("The entity with the Destructible component.")]
        public Entity target;

        [Tooltip("What the text calls the object, for example \"wall\".")]
        public string objectName = "wall";

        private TextComponent text;
        private DestructibleComponent destructible;
        private string shown;

        public override void OnStart()
        {
            text = owner.GetComponent<TextComponent>();
            destructible = target ? target.GetComponent<DestructibleComponent>() : null;
        }

        public override void OnUpdate()
        {
            if (text == null || destructible == null)
            {
                return;
            }
            string now = destructible.isIntact
                ? "The " + objectName + " is whole."
                : Mathf.RoundToInt(destructible.brokenBondFraction * 100.0f) + "% of the " + objectName +
                  "'s bonds are broken. " + destructible.detachedPieceCount + " of its " + destructible.pieceCount +
                  " pieces lie broken off.";
            if (now != shown)
            {
                text.text = now;
                shown = now;
            }
        }
    }
}
