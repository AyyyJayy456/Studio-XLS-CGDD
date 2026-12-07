using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Chest : MonoBehaviour
{
    [SerializeField] private Transform lid;                       
    [SerializeField] private Vector3 openOffset = new(0f, 0.069f, 0.117f); 
    [SerializeField] private float openAngle = 70f;               
    [SerializeField] private float openDuration = 1.2f;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private GameObject eButton;                  
    [SerializeField] private GameObject pickupPrefab;                      
    [SerializeField] private float spawnHeight = 1.5f;
    [SerializeField] private float popHeight = 1f;                
    [SerializeField] private float popDuration = 0.5f;

    private Transform player;
    private bool opened;

    private void Awake()
    {
        if (lid == null) lid = FindChild(transform, "chestlid1");

        if (eButton != null) eButton.SetActive(false);
    }

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void Update()
    {
        if (opened || player == null) return;

        bool inRange = (player.position - transform.position).sqrMagnitude <= interactRange * interactRange;
        if (eButton != null && eButton.activeSelf != inRange) eButton.SetActive(inRange);

        if (inRange && !Spells.inPauseMenu &&
            Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Open();
        }
    }

    public void Open()
    {
        if (opened) return;
        opened = true;
        if (eButton != null) eButton.SetActive(false);
        StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {
        if (lid != null)
        {
            Vector3 startPos = lid.localPosition;
            Quaternion startRot = lid.localRotation;
            Vector3 endPos = startPos + openOffset;
            Quaternion endRot = startRot * Quaternion.Euler(openAngle, 0f, 0f);

            for (float t = 0f; t < openDuration; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / openDuration);
                lid.localPosition = Vector3.Lerp(startPos, endPos, k);
                lid.localRotation = Quaternion.Slerp(startRot, endRot, k);
                yield return null;
            }
            lid.localPosition = endPos;
            lid.localRotation = endRot;
        }

        SpawnPickup();
    }

    private void SpawnPickup()
    {
        if (pickupPrefab == null)
        {
            Debug.LogWarning($"{name}: no pickup prefab assigned on the Chest.");
            return;
        }

        Vector3 end = transform.position + Vector3.up * spawnHeight;
        Vector3 start = end - Vector3.up * popHeight;
        GameObject pickup = Instantiate(pickupPrefab, start, Quaternion.identity);
        StartCoroutine(Pop(pickup.transform, start, end));
    }

    private IEnumerator Pop(Transform pickup, Vector3 start, Vector3 end)
    {
        for (float t = 0f; t < popDuration && pickup != null; t += Time.deltaTime)
        {
            pickup.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t / popDuration));
            yield return null;
        }
        if (pickup != null) pickup.position = end;
    }

    private static Transform FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == childName) return child;
        }
        return null;
    }
}
