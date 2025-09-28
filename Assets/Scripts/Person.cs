using System.Collections;
using UnityEngine;

public class Person : MonoBehaviour
{
    public int personId = 1; // 1..8 (8 = player)
    public bool IsAlive = true;

    [Header("Optional: walking visuals")]
    public Animator animator; // optional: assign an animator for walk/death states

    private Vector3 startingPosition;

    private void Start()
    {
        startingPosition = transform.position;
    }

    // Smooth walk to a position (visual only). We don't use NavMesh here for simplicity.
    public IEnumerator WalkTo(Vector3 target, float duration)
    {
        if (!IsAlive) yield break;
        if (animator) animator.SetBool("isWalking", true);

        Vector3 start = transform.position;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target, t / duration);
            yield return null;
        }
        transform.position = target;

        if (animator) animator.SetBool("isWalking", false);
    }

    // Instant teleport
    public void TeleportTo(Vector3 pos)
    {
        if (!IsAlive) return;
        transform.position = pos;
    }

    // Small offset so people don't all stack exactly on top of each other
    public Vector3 GetTeleportOffset()
    {
        float radius = 0.5f;
        int seed = personId;
        float angle = (seed * 47.0f) % 360;
        return new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
    }

    // Non-graphic "death" coroutine: play animation or fade then deactivate
    public IEnumerator Die()
    {
        if (!IsAlive) yield break;
        IsAlive = false;

        if (animator)
        {
            animator.SetTrigger("die");
        }

        // optional simple fade-out (if you have a renderer)
        float t = 0f;
        float duration = 0.8f;
        Renderer r = GetComponentInChildren<Renderer>();
        Material mat = null;
        Color initial = Color.white;
        if (r != null)
        {
            mat = r.material;
            if (mat.HasProperty("_Color"))
                initial = mat.color;
        }

        while (t < duration)
        {
            t += Time.deltaTime;
            if (mat != null && mat.HasProperty("_Color"))
            {
                Color c = initial;
                c.a = Mathf.Lerp(1f, 0f, t / duration);
                mat.color = c;
            }
            yield return null;
        }

        // disable object
        gameObject.SetActive(false);
    }
}