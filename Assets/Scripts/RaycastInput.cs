using UnityEngine;

public class RaycastInput : MonoBehaviour
{
    public LayerMask LayerMask;
    public LayerMask LayerMaskDoor;
    public Camera cam;
    private bool ok;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            RaycastHit hit;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f, LayerMask))
            {
                Debug.Log(hit.collider.name);
                if (hit.transform.gameObject.layer != LayerMask.NameToLayer("Door"))
                    return;
                Door door = hit.collider.GetComponent<Door>();
                Debug.Log("yes");
                if (door != null)
                {
                    if (door.gameObject.tag == "good") // Sau: if (door.IsGoodDoor())
                    {
                        ok = true;

                    }
                    else
                    {
                        ok = false;

                    }

                    GameManager.Instance.OnDoorChosen( door);
                }
            }
        }
    }
}