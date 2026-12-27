using UnityEditor;
using UnityEngine;

namespace Steppe.Editor
{
    // Import once so runtime drawing only changes UVs, including in the menu.
    sealed class HeroTextureImporter : AssetPostprocessor
    {
        bool Hero => assetPath.StartsWith("Assets/Resources/Art/Hero",System.StringComparison.Ordinal);
        void OnPreprocessTexture()
        {
            if (!Hero) return;
            var settings=(TextureImporter)assetImporter;
            settings.textureType=TextureImporterType.Default;
            settings.npotScale=TextureImporterNPOTScale.None;
            settings.mipmapEnabled=false;
            settings.alphaIsTransparency=true;
            settings.textureCompression=TextureImporterCompression.Uncompressed;
        }
        void OnPostprocessTexture(Texture2D texture)
        {
            if (!Hero) return;
            var pixels=texture.GetPixels32();
            for(int i=0;i<pixels.Length;i++) pixels[i].a=HeroAtlas.Coverage(pixels[i].a);
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }
    }
}
