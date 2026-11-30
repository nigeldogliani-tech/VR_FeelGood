using UnityEngine;

public class MilkPouring : MonoBehaviour
{
    [Header("Milk References")]
    public Transform spoutPoint;
    public LineRenderer milkStream;
    public Material milkMaterial;

    [Header("VR Grab")]
    public InteractableObject interactableObject;

    [Header("Pour Settings")]
    public float pourAngle = 50f;
    public float pourLength = 0.5f;
    public int segments = 20;

    [Header("Milk Thickness")]
    public float streamThickness = 0.025f;

    [Header("Milk Flow")]
    public float textureScrollSpeed = 1.5f;

    [Header("Coffee Detection")]
    public float detectionRadius = 0.05f;
    public float milkAmountPerSecond = 0.15f;

    private Material runtimeMaterial;
    private Texture2D milkTexture;

    void Start()
    {
        SetupStream();
        CreateMilkTexture();

        milkStream.enabled = false;

        if (interactableObject == null)
            interactableObject = GetComponent<InteractableObject>();
    }

    void OnValidate()
    {
        SetupStream();
    }

    void SetupStream()
    {
        if (milkStream == null)
            return;

        milkStream.positionCount = segments;
        milkStream.useWorldSpace = true;
        milkStream.numCapVertices = 8;
        milkStream.numCornerVertices = 8;

        milkStream.widthCurve = AnimationCurve.Constant(0f, 1f, 1f);
        milkStream.widthMultiplier = streamThickness;
        milkStream.textureMode = LineTextureMode.Tile;
    }

    void CreateMilkTexture()
    {
        if (milkStream == null || milkMaterial == null)
            return;

        runtimeMaterial = new Material(milkMaterial);
        milkTexture = new Texture2D(128, 128);

        milkTexture.wrapMode = TextureWrapMode.Repeat;
        milkTexture.filterMode = FilterMode.Bilinear;

        for (int x = 0; x < 128; x++)
        {
            for (int y = 0; y < 128; y++)
            {
                float noise = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);

                float brightness = Mathf.Lerp(0.85f, 1f, noise);

                milkTexture.SetPixel(x, y, new Color(
                    brightness, brightness, brightness, 1f));
            }
        }

        milkTexture.Apply();

        runtimeMaterial.mainTexture = milkTexture;
        runtimeMaterial.mainTextureScale = new Vector2(1f, 3f);

        milkStream.material = runtimeMaterial;
    }

    void Update()
    {
        if (milkStream == null || spoutPoint == null)
            return;

        // Milk only pours while the pot is grabbed
        if (interactableObject == null || !interactableObject.IsGrabbed)
        {
            milkStream.enabled = false;
            return;
        }

        if (runtimeMaterial != null)
        {
            runtimeMaterial.mainTextureOffset +=
                new Vector2(0f, -textureScrollSpeed * Time.deltaTime);
        }

        float angle = Vector3.Angle(transform.up, Vector3.up);

        if (angle > pourAngle)
        {
            milkStream.enabled = true;

            Vector3 start = spoutPoint.position;

            Vector3 end = start + Vector3.down * pourLength;

            Vector3 middle = (start + end) / 2f
                + Vector3.down * 0.12f;

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)(segments - 1);

                Vector3 point =
                    Mathf.Pow(1 - t, 2) * start +
                    2 * (1 - t) * t * middle +
                    Mathf.Pow(t, 2) * end;

                milkStream.SetPosition(i, point);
            }

            DetectCoffee(end);
        }
        else
        {
            milkStream.enabled = false;
        }
    }

    void DetectCoffee(Vector3 end)
    {
        Collider[] hits = Physics.OverlapSphere(
            end,
            detectionRadius,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider hit in hits)
        {
            CoffeeColorChanger coffee =
                hit.GetComponentInParent<CoffeeColorChanger>();

            if (coffee != null)
            {
                coffee.AddMilk(milkAmountPerSecond * Time.deltaTime);
            }
        }
    }

    void OnDestroy()
    {
        if (runtimeMaterial != null)
            Destroy(runtimeMaterial);

        if (milkTexture != null)
            Destroy(milkTexture);
    }
}
