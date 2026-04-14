using UnityEngine;

[ExecuteInEditMode]
public class IndividualTiling : MonoBehaviour
{
    public Vector2 tiling = new Vector2(1, 1);
    public Vector2 offset = new Vector2(0, 0);

    private Renderer rend;
    private MaterialPropertyBlock block;

    void OnValidate() // Runs whenever you change a value in the Inspector
    {
        UpdateTiling();
    }

    void Start()
    {
        UpdateTiling();
    }

    void UpdateTiling()
    {
        if (rend == null) rend = GetComponent<Renderer>();
        if (block == null) block = new MaterialPropertyBlock();

        rend.GetPropertyBlock(block);

        // For URP Lit, the property is _BaseMap_ST
        // Vector4(TilingX, TilingY, OffsetX, OffsetY)
        block.SetVector("_BaseMap_ST", new Vector4(tiling.x, tiling.y, offset.x, offset.y));

        rend.SetPropertyBlock(block);
    }
}