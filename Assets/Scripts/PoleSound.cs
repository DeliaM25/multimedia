using UnityEngine;

// The pole in a level that goes on: it plays its sound once and lets the player walk to the door.
public class PoleSound : MonoBehaviour
{
    [SerializeField] private AudioClip poleClip;

    private bool played;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (played || !other.CompareTag("Player")) return;

        played = true;
        AudioManager.Instance.PlaySfx(poleClip);
    }
}
