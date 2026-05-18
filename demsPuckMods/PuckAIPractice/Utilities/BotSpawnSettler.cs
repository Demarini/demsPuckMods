using UnityEngine;

namespace PuckAIPractice.Utilities
{
    // Briefly disables physics + AI for a freshly spawned bot so the body
    // doesn't get launched by spawn-time collider overlap with nearby static
    // geometry (net frames, faceoff colliders). Without this, the first
    // FixedUpdate after spawn resolves the overlap with a large separation
    // impulse and the body rockets / pops up into the air.
    //
    // Lifecycle:
    //   - Begin sets Rigidbody.isKinematic = true and disables the AI.
    //   - Update ticks the timer down.
    //   - When the timer expires: Rigidbody.isKinematic = false, AI enabled,
    //     this component destroys itself.
    //
    // Only runs on the FIRST spawn through a spawner. Gauntlet recycling
    // bypasses the spawner (uses PlayerBody.Server_Teleport directly on an
    // already-stable body) so recycled bots are unaffected — that's
    // intentional.
    public class BotSpawnSettler : MonoBehaviour
    {
        private Rigidbody _rb;
        private MonoBehaviour _ai;
        private float _remaining;
        private bool _started;

        public void Begin(Rigidbody rb, MonoBehaviour aiToPause, float seconds)
        {
            _rb = rb;
            _ai = aiToPause;
            _remaining = seconds;
            _started = true;
            if (_rb != null) _rb.isKinematic = true;
            if (_ai != null) _ai.enabled = false;
        }

        void Update()
        {
            if (!_started) return;
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f)
            {
                if (_rb != null) _rb.isKinematic = false;
                if (_ai != null) _ai.enabled = true;
                Destroy(this);
            }
        }
    }
}
