using Unravel.Core;

namespace PhysicsSample
{
    /// <summary>
    /// Pressed (with the physics tool or E), it fires its ball: the ball is put at the muzzle and leaves along the
    /// muzzle's forward axis. A destructible the ball strikes takes the hit by the ball's mass and speed and breaks where
    /// it lands.
    /// </summary>
    public class Cannon : ScriptComponent
    {
        [Tooltip("The ball the cannon fires, a dynamic body.")]
        public Entity ball;

        [Tooltip("Where the ball leaves from. It flies along this entity's forward axis.")]
        public Entity muzzle;

        [Tooltip("Speed the ball leaves the muzzle with, in meters per second.")]
        public float speed = 26.0f;

        public AudioClip fireSound;

        public override void OnStart()
        {
            var button = owner.GetComponent<Interactable>();
            if (button != null)
            {
                button.pressed += _ => Fire();
            }
        }

        /// <summary>Puts the ball at the muzzle and fires it, wherever it lay.</summary>
        public void Fire()
        {
            var body = ball ? ball.GetComponent<PhysicsComponent>() : null;
            if (body == null || !muzzle)
            {
                return;
            }
            ball.transform.position = muzzle.transform.position;
            ball.transform.rotation = muzzle.transform.rotation;
            body.velocity = muzzle.transform.forward * speed;
            body.angularVelocity = Vector3.zero;
            body.WakeUp();
            var source = owner.GetComponent<AudioSourceComponent>();
            if (source != null && fireSound != null)
            {
                source.clip = fireSound;
                source.Play();
            }
        }
    }
}
