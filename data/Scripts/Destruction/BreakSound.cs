using Unravel.Core;

namespace PhysicsSample
{
    /// <summary>
    /// Plays a sound where a part breaks off this destructible, louder for heavier parts:
    /// <see cref="ScriptComponent.OnBreak"/> reaches the destructible's own entity.
    /// </summary>
    public class BreakSound : ScriptComponent
    {
        public AudioClip[] clips;

        [Tooltip("Mass in kilograms of a part that breaks off at full volume; lighter parts are quieter.")]
        public float loudMass = 40.0f;

        public override void OnBreak(DestructibleBreak destructibleBreak)
        {
            if (clips == null || clips.Length == 0)
            {
                return;
            }
            float volume = Mathf.Clamp(destructibleBreak.mass / Mathf.Max(loudMass, 0.001f), 0.2f, 1.0f);
            Audio.PlayOneShot(clips[Random.Range(0, clips.Length)],
                              destructibleBreak.position,
                              volume,
                              Random.Range(0.85f, 1.15f));
        }
    }
}
