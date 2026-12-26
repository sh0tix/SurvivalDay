using Unity.Netcode;
using UnityEngine;

public class Backpack : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject backpackUI;

    [Header("Interaction")]
    [SerializeField] private KeyCode openKey = KeyCode.E;
    [SerializeField] private float openDistance = 3f;

    private bool isOpen;

    void Start()
    {
        isOpen = false;
        if (backpackUI != null)
        {
            backpackUI.SetActive(false);
        }
    }

    void Update()
    {
        PlayerMove localMove = GetLocalPlayerMove();
        if (localMove == null)
            return;

        float distance = Vector3.Distance(transform.position, localMove.transform.position);

        if (Input.GetKeyDown(openKey) && distance <= openDistance)
        {
            SetOpen(!isOpen, localMove);
        }
        else if (isOpen && (Input.GetKeyDown(KeyCode.Escape) || distance > openDistance + 0.5f))
        {
            SetOpen(false, localMove);
        }
    }

    private void SetOpen(bool state, PlayerMove localMove)
    {
        isOpen = state;

        if (backpackUI != null)
        {
            backpackUI.SetActive(isOpen);
        }

        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;

        if (localMove != null)
        {
            localMove.enabled = !isOpen;
        }
    }

    private PlayerMove GetLocalPlayerMove()
    {
        NetworkManager nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsClient || nm.LocalClient == null)
            return null;

        NetworkObject playerObj = nm.LocalClient.PlayerObject;
        if (playerObj == null || !playerObj.IsSpawned)
            return null;

        return playerObj.GetComponent<PlayerMove>();
    }
}