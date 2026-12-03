using UnityEngine;

// Pilote le laser existant et prolonge le trait tant qu'il vise la même surface.
public class PencilDrawer : MonoBehaviour
{
    [Min(0f)] public float drawingDistance = 0.05f;
    public LineRenderer laser;
    [SerializeField] private Renderer pencilTip;

    private readonly RaycastHit[] hits = new RaycastHit[16];
    private CupTexturePainter previousPainter;
    private CupTexturePainter.Contact previousContact;
    private Vector3 previousLocalOrigin;
    private Vector3 previousLocalDirection;
    private Color? ink;

    private void OnEnable()
    {
        if (laser == null)
            return;

        laser.positionCount = 2;
        laser.useWorldSpace = true;
        laser.startWidth = laser.endWidth = 0.0012f;
    }

    private void LateUpdate()
    {
        if (laser == null || !laser.enabled || !laser.gameObject.activeInHierarchy)
        {
            previousPainter = null;
            return;
        }

        // L'origine et l'axe du rayon sont aussi ceux du segment affiché.
        Ray ray = new Ray(laser.transform.position, laser.transform.up);
        Vector3 end = ray.GetPoint(drawingDistance);
        if (FindFirstHit(ray, out RaycastHit hit))
        {
            end = hit.point;
            if (CupTexturePainter.TryGetContact(hit, out var painter, out var contact))
            {
                ContinueStroke(painter, contact, ray);
            }
            else
            {
                previousPainter = null;
                if (hit.collider.TryGetComponent(out PaletteColor palette))
                {
                    Color visibleColor = new Color(palette.color.r, palette.color.g, palette.color.b, 1f);
                    if (ink != visibleColor)
                    {
                        ink = visibleColor;
                        laser.startColor = laser.endColor = visibleColor;
                        if (pencilTip != null)
                            pencilTip.material.color = visibleColor;
                    }
                }
            }
        }
        else
        {
            previousPainter = null;
        }

        laser.SetPosition(0, ray.origin);
        laser.SetPosition(1, end);
    }

    private void OnDisable()
    {
        previousPainter = null;
        if (laser != null)
            laser.positionCount = 0;
    }

    // PhysX renvoie les impacts dans un ordre indéfini. Si le tampon est plein,
    // on relance la requête pour être sûr d'avoir aussi l'impact le plus proche.
    private bool FindFirstHit(Ray ray, out RaycastHit first)
    {
        int count = Physics.RaycastNonAlloc(ray, hits, drawingDistance, ~0, QueryTriggerInteraction.Ignore);
        RaycastHit[] candidates = hits;
        if (count == hits.Length)
        {
            candidates = Physics.RaycastAll(ray, drawingDistance, ~0, QueryTriggerInteraction.Ignore);
            count = candidates.Length;
        }

        first = default;
        float nearest = float.PositiveInfinity;
        for (int i = 0; i < count; i++)
        {
            RaycastHit candidate = candidates[i];
            Collider collider = candidate.collider;
            if (candidate.distance >= nearest || collider.transform.IsChildOf(transform))
                continue;

            // La boîte invisible à la racine sert à saisir la tasse. Seules les
            // surfaces de dessin sont interrogeables sur le calque Ignore Raycast.
            if ((collider is BoxCollider && collider.TryGetComponent<CupState>(out _))
                || (collider.gameObject.layer == CupTexturePainter.QueryLayer
                    && !CupTexturePainter.IsDrawingCollider(collider)))
                continue;

            nearest = candidate.distance;
            first = candidate;
        }

        return first.collider != null;
    }

    // Les rayons intermédiaires suivent la tasse si elle bouge et coupent le
    // trait dès qu'un obstacle, une autre surface ou un autre matériau apparaît.
    private void ContinueStroke(CupTexturePainter painter, CupTexturePainter.Contact contact, Ray ray)
    {
        Transform surface = painter.transform;
        CupTexturePainter.Contact? last = null;
        if (previousPainter == painter && previousContact.MaterialIndex == contact.MaterialIndex)
        {
            Vector3 start = surface.TransformPoint(previousLocalOrigin);
            Vector3 startDirection = surface.TransformDirection(previousLocalDirection);
            // Le point visé peut se déplacer même si la pointe reste au même endroit.
            float translation = Vector3.Distance(start, ray.origin);
            float rotation = Vector3.Angle(startDirection, ray.direction) * Mathf.Deg2Rad * drawingDistance;
            int steps = Mathf.Clamp(Mathf.CeilToInt((translation + rotation) / 0.0007f), 1, 64);
            last = previousContact;
            for (int i = 1; i < steps; i++)
            {
                float t = (float)i / steps;
                Ray sample = new Ray(Vector3.Lerp(start, ray.origin, t),
                    Vector3.Slerp(startDirection, ray.direction, t));
                if (FindFirstHit(sample, out var hit) && CupTexturePainter.TryGetContact(hit, out var samplePainter,
                        out var sampleContact) && samplePainter == painter
                    && sampleContact.MaterialIndex == contact.MaterialIndex)
                {
                    painter.PaintLine(last, sampleContact, ink);
                    last = sampleContact;
                }
                else
                {
                    last = null;
                }
            }
        }

        painter.PaintLine(last, contact, ink);
        painter.ApplyStroke();
        previousPainter = painter;
        previousContact = contact;
        previousLocalOrigin = surface.InverseTransformPoint(ray.origin);
        previousLocalDirection = surface.InverseTransformDirection(ray.direction);
    }
}
