using UnityEngine;

namespace Project
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
    public sealed class WorldSignageView : MonoBehaviour
    {
        private static readonly int FontAtlasId = Shader.PropertyToID("_MainTex");

        private TextMesh _text;
        private MeshRenderer _renderer;
        private MaterialPropertyBlock _properties;

        private void OnEnable()
        {
            _text = GetComponent<TextMesh>();
            _renderer = GetComponent<MeshRenderer>();
            _properties ??= new MaterialPropertyBlock();

            Font.textureRebuilt += RefreshAtlas;
            RefreshAtlas(_text.font);
        }

        private void OnDisable()
        {
            Font.textureRebuilt -= RefreshAtlas;
        }

        private void RefreshAtlas(Font font)
        {
            if (font == null || font != _text.font || font.material.mainTexture == null)
            {
                return;
            }

            _renderer.GetPropertyBlock(_properties);
            _properties.SetTexture(FontAtlasId, font.material.mainTexture);
            _renderer.SetPropertyBlock(_properties);
        }
    }
}
