using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class AdjustPivot
{
    //This script has written by ai to fix some pivot problems in sprite sheets. It will set the pivot of all selected sprites to a custom value.

    [MenuItem("Tools/Pivotu Ortaya Al")]
    static void Ayarla()
    {
        var factory = new SpriteDataProviderFactories();
        factory.Init();

        foreach (var tex in Selection.GetFiltered<Texture2D>(SelectionMode.Assets))
        {
            var data = factory.GetSpriteEditorDataProviderFromObject(tex);
            data.InitSpriteEditorDataProvider();

            var rects = data.GetSpriteRects();
            foreach (var r in rects)
            {
                r.alignment = SpriteAlignment.Custom;
                r.pivot = new Vector2(0.4961632f, 0.519549f);
            }

            data.SetSpriteRects(rects);
            data.Apply();
            ((AssetImporter)data.targetObject).SaveAndReimport();
        }
    }
}