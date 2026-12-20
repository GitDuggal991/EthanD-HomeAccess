using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public Transform holdPoint;
    public float pickupRange = 3f;
    public float throwForce = 2f;

    [Header("Inventory Settings")]
    public int maxSlots = 5;
    public List<GameObject> inventory = new List<GameObject>();
    public int currentSlot = 0;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. Pick up (Left Click)
        if (Input.GetMouseButtonDown(0))
        {
            TryPickUp();
        }

        // 2. Drop (Q)
        if (Input.GetKeyDown(KeyCode.Q))
        {
            DropItem();
        }

        // 3. Scroll or Number Keys
        HandleSlotSwitching();
    }

    void TryPickUp()
    {
        if (inventory.Count >= maxSlots) return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupRange))
        {
            if (hit.collider.CompareTag("Item"))
            {
                GameObject target = hit.rigidbody != null ? hit.rigidbody.gameObject : hit.collider.gameObject;
                PickUpItem(target);
            }
        }
    }

    void PickUpItem(GameObject item)
    {
        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        foreach (Collider col in item.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        item.transform.SetParent(holdPoint);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;

        inventory.Add(item);
        SelectSlot(inventory.Count - 1);
    }

    void DropItem()
    {
        if (inventory.Count == 0) return;

        GameObject itemToDrop = inventory[currentSlot];
        inventory.RemoveAt(currentSlot);

        itemToDrop.transform.SetParent(null);

        foreach (Collider col in itemToDrop.GetComponentsInChildren<Collider>())
        {
            col.enabled = true;
        }

        Rigidbody rb = itemToDrop.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.AddForce(playerCamera.transform.forward * throwForce, ForceMode.Impulse);
        }

        if (inventory.Count > 0)
        {
            SelectSlot(Mathf.Clamp(currentSlot, 0, inventory.Count - 1));
        }
        else
        {
            currentSlot = 0;
        }
    }

    void HandleSlotSwitching()
    {
        if (inventory.Count <= 1) return;

        for (int i = 0; i < maxSlots; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) && i < inventory.Count)
            {
                SelectSlot(i);
            }
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            SelectSlot((currentSlot + 1) % inventory.Count);
        }
        else if (scroll < 0f)
        {
            SelectSlot((currentSlot - 1 + inventory.Count) % inventory.Count);
        }
    }

    void SelectSlot(int slotIndex)
    {
        currentSlot = slotIndex;

        for (int i = 0; i < inventory.Count; i++)
        {
            inventory[i].SetActive(i == currentSlot);
        }
    }
}
