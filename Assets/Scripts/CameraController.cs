using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Camera mainCamera;
    public Transform cameraRig; // empty parent that holds camera and follows target
    public float focusDistance = 1.5f;
    public float moveSpeed = 3f;
    private Coroutine focusCoroutine;

    private Transform defaultTarget;

    private void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    // Smoothly move camera rig to look at target transform (for death focus) and hold for duration
    public IEnumerator FocusOnAndShowDeath(Transform target, float duration)
    {
        if (target == null) yield break;

        Vector3 targetPos = target.position + Vector3.up * focusDistance;
        Vector3 start = cameraRig.position;
        float t = 0f;
        float dur = 0.6f;
        while (t < dur)
        {
            t += Time.deltaTime;
            cameraRig.position = Vector3.Lerp(start, targetPos, t / dur);
            cameraRig.LookAt(target.position + Vector3.up * 0.5f);
            yield return null;
        }

        // hold
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    // Return camera to player position by focusing on player's transform
    public void FocusOnPlayer(Transform playerTransform)
    {
        if (focusCoroutine != null) StopCoroutine(focusCoroutine);
        focusCoroutine = StartCoroutine(SmoothFollow(playerTransform));
    }

    private IEnumerator SmoothFollow(Transform player)
    {
        if (player == null) yield break;
        Vector3 desired = player.position + Vector3.up * 1.6f; // camera offset
        float t = 0f;
        while (t < 1f)
        {
            cameraRig.position = Vector3.Lerp(cameraRig.position, desired, Time.deltaTime * moveSpeed);
            cameraRig.LookAt(player.position + Vector3.up * 0.9f);
            t += Time.deltaTime;
            yield return null;
        }
    }
}