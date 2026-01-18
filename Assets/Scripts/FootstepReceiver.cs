using UnityEngine;

public class FootstepReceiver : MonoBehaviour
{
    // Az AnimationEvent ezt fogja hívni
    private void OnFootstep(AnimationEvent animationEvent)
    {
        // Ha szeretnél, itt adhatsz le footstep soundot, particle effectet, stb.
        // Debug.Log("Footstep event triggered!");
    }

    private void OnLand(AnimationEvent animationEvent)
    {
        // Ha kell, ide is írhatsz logikát
    }
}
