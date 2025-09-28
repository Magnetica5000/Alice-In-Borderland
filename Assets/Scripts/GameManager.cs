using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Persoane")]
    public List<Person> people;
    private List<Person> sacrifiablePeople;

    [Header("Camere & uși")]
    public int currentRoom = 1;
    public HashSet<int> deathRooms = new HashSet<int> { 8, 9 };

    [Header("Referințe")]
    public CameraController cameraController;
    public UIManager uiManager;

    [Header("Sunete & efecte")]
    public AudioSource audioSource;
    public AudioClip deathSound;
    public AudioClip teleportSound;
    public GameObject teleportEffectPrefab;

    [Header("Timpi")]
    public float walkToDoorTime = 1f;
    public float deathShowTime = 2f;
    public float teleportDelay = 0.2f;

    private bool busy = false;

    private void Awake()
    {
        if (Instance != null)
            Destroy(gameObject);
        Instance = this;
    }

    private void Start()
    {
        sacrifiablePeople = new List<Person>();
        foreach (var p in people)
            if (p.personId >= 1 && p.personId <= 7 && p.IsAlive)
                sacrifiablePeople.Add(p);

        uiManager.UpdateRemaining(sacrifiablePeople.Count);
    }

    public void OnDoorChosen(Door door)
    {
        if (busy || door == null) return;
        StartCoroutine(HandleDoorChoice(door));
    }

    private IEnumerator HandleDoorChoice(Door door)
    {
        busy = true;

        if (sacrifiablePeople.Count == 0)
        {
            Debug.LogWarning("Nu mai sunt persoane de sacrificat!");
            
            busy = false;
            yield break;
        }

        int idx = Random.Range(0, sacrifiablePeople.Count);
        Person chosen = sacrifiablePeople[idx];

        yield return StartCoroutine(chosen.WalkTo(door.doorFrontPosition.position, walkToDoorTime));
        yield return new WaitForSeconds(teleportDelay);

        int targetRoom = door.roomNumber;
        bool isDeath = deathRooms.Contains(targetRoom);

        if (isDeath)
        {
            if (audioSource && deathSound) audioSource.PlayOneShot(deathSound);

            chosen.TeleportTo(door.roomTeleportPoint.position);

            yield return StartCoroutine(cameraController.FocusOnAndShowDeath(chosen.transform, deathShowTime));
            yield return StartCoroutine(chosen.Die());

            sacrifiablePeople.Remove(chosen);
            uiManager.UpdateRemaining(sacrifiablePeople.Count);

            Person player = GetPlayer();
            if (player) cameraController.FocusOnPlayer(player.transform);
        }
        else
        {
            if (audioSource && teleportSound) audioSource.PlayOneShot(teleportSound);

            foreach (var p in people)
                if (p.IsAlive)
                    p.TeleportTo(door.roomTeleportPoint.position + p.GetTeleportOffset());

            currentRoom = targetRoom;
        }

        Person playerNow = GetPlayer();
        if (!isDeath && playerNow && currentRoom == 7)
        {
            StartCoroutine(WinSequence());
            yield break;
        }

        busy = false;
    }

    private IEnumerator WinSequence()
    {
        busy = true;
        yield return new WaitForSeconds(0.3f);
        uiManager.ShowWin();
    }

    public Person GetPlayer()
    {
        foreach (var p in people)
            if (p.personId == 8) return p;
        return null;
    }
}