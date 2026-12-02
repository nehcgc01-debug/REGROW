using UnityEngine;

namespace Regrow
{
    // Wind volumes use the built-in Ignore Raycast layer to keep them out of ground
    // and climbing queries. Only marked volumes can activate a wind form.
    public class WindCurrent : MonoBehaviour
    {
        public const int Layer = 2;

        public static bool Contains(Vector2 position, Vector2 size)
        {
            var zone = Physics2D.OverlapBox(position, size, 0, 1 << Layer);
            return zone && zone.TryGetComponent<WindCurrent>(out _);
        }
    }
}
