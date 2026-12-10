using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class InteractableObject : XRGrabInteractable
{
    [Header("Object Settings")]
    public string itemID;
    public bool isFinalDrink;

    public bool IsGrabbed => isSelected;
    public bool IsSnapped { get; private set; }

    private Rigidbody rb;

    // Références aux deux types de Slots
    private Slot currentSlot;
    private SlotSecondaire currentSlotSecondaire;
    public Slot CurrentSlot => currentSlot;

    private Transform currentSnapPoint;

    private Vector3 localPosition;
    private Quaternion localRotation;

    protected override void Awake()
    {
        base.Awake();

        rb = GetComponent<Rigidbody>();

        selectEntered.AddListener(_ => OnGrabbed());
        selectExited.AddListener(_ => OnReleased());
    }

    private void OnGrabbed()
    {
        if (currentSlot != null)
        {
            currentSlot.ClearSlot(this);
            currentSlot = null;
        }

        if (currentSlotSecondaire != null)
        {
            currentSlotSecondaire.ClearSlot(this);
            currentSlotSecondaire = null;
        }

        IsSnapped = false;
        currentSnapPoint = null;

        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.None;
    }

    public void ReleaseSlot()
    {
        IsSnapped = false;
        currentSnapPoint = null;

        var slot = currentSlot;
        var slotSecondaire = currentSlotSecondaire;

        currentSlot = null;
        currentSlotSecondaire = null;

        if (slot != null)
            slot.ClearSlot(this);

        if (slotSecondaire != null)
            slotSecondaire.ClearSlot(this);
    }

    private void OnReleased()
    {
        if (IsSnapped)
            return;

        rb.isKinematic = false;
    }

    private void LateUpdate()
    {
        if (!IsSnapped || currentSnapPoint == null)
            return;

        transform.position = currentSnapPoint.position
            + currentSnapPoint.rotation * localPosition;

        transform.rotation = currentSnapPoint.rotation * localRotation;
    }

    // Placement dans un Slot classique
    public void SnapToSlot(Transform snapPoint, Slot slot, SlotType slotType)
    {
        currentSlot = slot;
        currentSlotSecondaire = null;

        SnapToSlotInternal(snapPoint, slotType == SlotType.FreePlacement);
    }

    // Placement dans un Slot secondaire
    public void SnapToSlot(Transform snapPoint, SlotSecondaire slot, SlotSecondaireType slotType)
    {
        currentSlotSecondaire = slot;
        currentSlot = null;

        SnapToSlotInternal(snapPoint, slotType == SlotSecondaireType.FreePlacement);
    }

    // Fonction commune aux deux types de Slots
    private void SnapToSlotInternal(Transform snapPoint, bool freePlacement)
    {
        if (IsGrabbed || IsSnapped)
            return;

        if (snapPoint == null || rb == null)
            return;

        IsSnapped = true;

        Vector3 savedPosition = transform.position;
        float savedYRotation = transform.eulerAngles.y;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        if (freePlacement)
        {
            transform.position = new Vector3(
                savedPosition.x,
                snapPoint.position.y,
                savedPosition.z
            );

            transform.rotation = Quaternion.Euler(0f, savedYRotation, 0f);
        }
        else
        {
            transform.position = snapPoint.position;
            transform.rotation = Quaternion.Euler(0f, savedYRotation, 0f);
        }

        Physics.SyncTransforms();

        Collider[] objectColliders = GetComponentsInChildren<Collider>();

        float lowestPoint = float.PositiveInfinity;

        foreach (Collider objectCollider in objectColliders)
        {
            if (!objectCollider.enabled)
                continue;

            lowestPoint = Mathf.Min(lowestPoint, objectCollider.bounds.min.y);
        }

        if (!float.IsPositiveInfinity(lowestPoint))
        {
            float heightCorrection = snapPoint.position.y - lowestPoint;
            transform.position += Vector3.up * heightCorrection;
        }

        currentSnapPoint = snapPoint;

        localPosition = Quaternion.Inverse(snapPoint.rotation)
            * (transform.position - snapPoint.position);

        localRotation = Quaternion.Inverse(snapPoint.rotation)
            * transform.rotation;
    }
}