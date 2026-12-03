using System.Collections.Generic;
using UnityEngine;

// Prépare une texture par matériau de la tasse et y applique les traits du crayon.
public class CupTexturePainter : MonoBehaviour
{
    [Header("Texture")]
    [Min(2)] public int textureSize = 1024;

    [Header("Brush")]
    [Min(1)] public int brushSize = 10;
    public Color brushColor = Color.black;

    [Header("Surface")]
    [Tooltip("Facultatif. Le collider doit suivre le même mesh et la même pose que le Renderer.")]
    [SerializeField] private MeshCollider drawingCollider;

    internal const int QueryLayer = 2; // Calque Unity Ignore Raycast.
    private static readonly Dictionary<Collider, CupTexturePainter> Surfaces = new();
    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");

    private MeshRenderer surfaceRenderer;
    private Mesh mesh;
    private int[] triangleEnds;
    private GameObject querySurface;
    private Material[] materials;
    private Texture2D[] textures;
    private bool[] dirtyTextures;
    private MaterialPropertyBlock properties;

    internal readonly struct Contact
    {
        public readonly Vector2 UV;
        public readonly int MaterialIndex;

        public Contact(Vector2 uv, int materialIndex)
        {
            UV = uv;
            MaterialIndex = materialIndex;
        }
    }

    private void Awake()
    {
        surfaceRenderer = GetComponent<MeshRenderer>();
        mesh = GetComponent<MeshFilter>()?.sharedMesh;
        if (surfaceRenderer == null || mesh == null || !mesh.isReadable)
        {
            Debug.LogWarning("Cup painting needs a renderer and a readable mesh on this surface.", this);
            return;
        }

        var uv = mesh.uv;
        if (uv.Length != mesh.vertexCount)
        {
            Debug.LogWarning("Cup painting needs UV0 coordinates on this mesh.", this);
            return;
        }

        properties = new MaterialPropertyBlock();
        materials = surfaceRenderer.sharedMaterials;
        textures = new Texture2D[materials.Length];
        dirtyTextures = new bool[materials.Length];
        // Unity numérote les triangles dans l'ordre des sous-maillages du mesh.
        triangleEnds = new int[mesh.subMeshCount];
        int triangleCount = 0;
        for (int i = 0; i < triangleEnds.Length; i++)
        {
            triangleCount += (int)mesh.GetIndexCount(i) / 3;
            triangleEnds[i] = triangleCount;
        }
    }

    private void Start()
    {
        if (triangleEnds == null)
            return;

        if (drawingCollider == null && TryGetComponent(out MeshCollider existing)
            && existing.enabled && !existing.convex && !existing.isTrigger && existing.sharedMesh == mesh)
            drawingCollider = existing;

        if (drawingCollider == null)
        {
            // Le Rigidbody cinématique autorise le mesh concave sous la tasse dynamique.
            // Créé après l'initialisation XR, ce collider sert uniquement aux rayons de dessin.
            querySurface = new GameObject("Drawing Surface") { layer = QueryLayer };
            querySurface.transform.SetParent(transform, false);
            querySurface.AddComponent<Rigidbody>().isKinematic = true;
            drawingCollider = querySurface.AddComponent<MeshCollider>();
            drawingCollider.excludeLayers = ~0;
            drawingCollider.layerOverridePriority = int.MaxValue;
            drawingCollider.sharedMesh = mesh;
        }

        if (!drawingCollider.convex && !drawingCollider.isTrigger && drawingCollider.sharedMesh == mesh
            && Surfaces.TryAdd(drawingCollider, this))
            return;

        Debug.LogWarning("Le collider de dessin doit être unique, non convexe et utiliser le mesh du Renderer.", this);
    }

    private void OnDestroy()
    {
        if (drawingCollider != null && Surfaces.TryGetValue(drawingCollider, out var owner) && owner == this)
            Surfaces.Remove(drawingCollider);
        if (querySurface != null)
            Destroy(querySurface);
        if (textures == null)
            return;
        foreach (var texture in textures)
            Destroy(texture);
    }

    internal static bool IsDrawingCollider(Collider collider)
    {
        return Surfaces.ContainsKey(collider);
    }

    // Le lien explicite entre collider et peintre évite de sélectionner un autre
    // Renderer si la tasse contient plusieurs branches ou matériaux.
    internal static bool TryGetContact(RaycastHit hit, out CupTexturePainter painter, out Contact contact)
    {
        contact = default;
        if (!Surfaces.TryGetValue(hit.collider, out painter) || !painter.isActiveAndEnabled
            || !painter.surfaceRenderer.enabled || hit.triangleIndex < 0)
            return false;

        int slot = 0;
        while (slot < painter.triangleEnds.Length && hit.triangleIndex >= painter.triangleEnds[slot])
            slot++;

        if (slot >= painter.triangleEnds.Length || slot >= painter.materials.Length)
            return false;

        Material material = painter.materials[slot];
        if (material == null || (!material.HasProperty(BaseMap) && !material.HasProperty(MainTex)))
            return false;

        contact = new Contact(hit.textureCoord, slot);
        return true;
    }

    public void PaintAt(Vector2 uv)
    {
        PaintLine(null, new Contact(uv, 0), null);
        ApplyStroke();
    }

    public void PaintLine(Vector2 startUV, Vector2 endUV)
    {
        PaintLine(new Contact(startUV, 0), new Contact(endUV, 0), null, stopAtUVSeams: false);
        ApplyStroke();
    }

    // Un premier impact dépose un point. Les impacts suivants interpolent les pixels du même matériau.
    internal void PaintLine(Contact? previous, Contact current, Color? ink, bool stopAtUVSeams = true)
    {
        int slot = current.MaterialIndex;
        if (materials == null || slot >= materials.Length || materials[slot] == null)
            return;

        Material material = materials[slot];
        int map = material.HasProperty(BaseMap) ? BaseMap : MainTex;
        if (!material.HasProperty(map))
            return;

        var texture = textures[slot];
        if (texture == null)
            texture = CreateTexture(slot, material, map);

        Vector2 scale = material.GetTextureScale(map);
        Vector2 offset = material.GetTextureOffset(map);
        Vector2 end = ToPixel(texture, Vector2.Scale(current.UV, scale) + offset);
        if (previous.HasValue && previous.Value.MaterialIndex == slot)
        {
            Vector2 start = ToPixel(texture, Vector2.Scale(previous.Value.UV, scale) + offset);
            if (start == end)
                return;

            float distance = Vector2.Distance(start, end);
            // Deux points voisins sur le mesh peuvent être éloignés dans la texture à une couture UV.
            if (!stopAtUVSeams || distance <= Mathf.Max(brushSize * 4f, texture.width / 32f))
            {
                int steps = Mathf.CeilToInt(distance / Mathf.Max(1f, brushSize * 0.5f));
                for (int i = 0; i < steps; i++)
                    Stamp(texture, Vector2.Lerp(start, end, (float)i / steps), ink ?? brushColor);
            }
        }

        Stamp(texture, end, ink ?? brushColor);
        dirtyTextures[slot] = true;
    }

    // Publie une fois par image les textures qui ont reçu au moins un point.
    internal void ApplyStroke()
    {
        if (dirtyTextures == null)
            return;

        for (int i = 0; i < dirtyTextures.Length; i++)
        {
            if (!dirtyTextures[i])
                continue;
            textures[i].Apply(false);
            dirtyTextures[i] = false;
        }
    }

    // Chaque tasse reçoit une copie de sa texture pour préserver le matériau partagé.
    private Texture2D CreateTexture(int slot, Material material, int map)
    {
        int size = Mathf.Max(2, textureSize);
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Texture source = material.GetTexture(map);
        if (source != null)
        {
            var previousTarget = RenderTexture.active;
            var target = RenderTexture.GetTemporary(size, size);
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, size, size), 0, 0, false);
            }
            finally
            {
                RenderTexture.active = previousTarget;
                RenderTexture.ReleaseTemporary(target);
            }
            texture.wrapModeU = source.wrapModeU;
            texture.wrapModeV = source.wrapModeV;
        }
        else
        {
            var pixels = new Color32[size * size];
            System.Array.Fill(pixels, new Color32(255, 255, 255, 255));
            texture.SetPixels32(pixels);
        }

        textures[slot] = texture;
        dirtyTextures[slot] = true;
        surfaceRenderer.GetPropertyBlock(properties, slot);
        properties.SetTexture(map, texture);
        surfaceRenderer.SetPropertyBlock(properties, slot);
        return texture;
    }

    private static Vector2 ToPixel(Texture2D texture, Vector2 uv)
    {
        return new Vector2(
            WrapUV(uv.x, texture.wrapModeU) * (texture.width - 1),
            WrapUV(uv.y, texture.wrapModeV) * (texture.height - 1));
    }

    private static float WrapUV(float value, TextureWrapMode wrap)
    {
        switch (wrap)
        {
            case TextureWrapMode.Repeat: return Mathf.Repeat(value, 1f);
            case TextureWrapMode.Mirror: return Mathf.PingPong(value, 1f);
            case TextureWrapMode.MirrorOnce: return Mathf.Clamp01(Mathf.Abs(value));
            default: return Mathf.Clamp01(value);
        }
    }

    // La couverture partielle des pixels adoucit le bord du trait et préserve le geste sous-pixel.
    private void Stamp(Texture2D texture, Vector2 center, Color color)
    {
        int radius = Mathf.Max(1, brushSize);
        int minX = Mathf.Max(0, Mathf.FloorToInt(center.x - radius - .5f));
        int maxX = Mathf.Min(texture.width - 1, Mathf.CeilToInt(center.x + radius + .5f));
        int minY = Mathf.Max(0, Mathf.FloorToInt(center.y - radius - .5f));
        int maxY = Mathf.Min(texture.height - 1, Mathf.CeilToInt(center.y + radius + .5f));
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                float dx = x - center.x;
                float dy = y - center.y;
                float couverture = Mathf.Clamp01(radius + .5f - Mathf.Sqrt(dx * dx + dy * dy));
                if (couverture >= 1f)
                    texture.SetPixel(x, y, color);
                else if (couverture > 0f)
                    texture.SetPixel(x, y, Color.Lerp(texture.GetPixel(x, y), color, couverture));
            }
        }
    }
}
