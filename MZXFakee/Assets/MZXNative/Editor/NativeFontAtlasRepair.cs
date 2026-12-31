using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
namespace MZX.Native.EditorPort {
 public static partial class NativeRenderingSetup {
  [Serializable] class FontAtlasReport { public string[] repairedFonts; }
  public static string RepairDynamicFontAtlases() {
   Prepare();
   foreach(var guid in AssetDatabase.FindAssets("t:TMP_FontAsset",new[]{"Assets/MZXNative"}).Concat(AssetDatabase.FindAssets("t:TMP_SpriteAsset",new[]{"Assets/MZXNative"})).Distinct()){
    var path=AssetDatabase.GUIDToAssetPath(guid);var asset=AssetDatabase.LoadAssetAtPath<TMPro.TMP_Asset>(path);
    if(asset==null||!records.TryGetValue(path,out var record))continue;
    var raw=File.ReadAllText(Path.Combine(sourceRoot,record.source));
    var materialReference=Regex.Match(raw,@"(?m)^  (?:m_Material|material): \{fileID: [^,]+, guid: ([0-9a-f]{32}), type: \d+\}");
    if(materialReference.Success){
     var originalGuid=materialReference.Groups[1].Value;var mapped=originalToNew.TryGetValue(originalGuid,out var next)?next:originalGuid;
     var material=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(mapped));
     if(material==null)throw new InvalidOperationException("Missing original TMP material reference: "+path+" / "+originalGuid);
     asset.material=material;EditorUtility.SetDirty(asset);
    }
    if(asset is TMPro.TMP_SpriteAsset sprite){
     var textureReference=Regex.Match(raw,@"(?m)^  (?:m_SpriteSheet|spriteSheet): \{fileID: [^,]+, guid: ([0-9a-f]{32}), type: \d+\}");
     if(textureReference.Success){var originalGuid=textureReference.Groups[1].Value;var mapped=originalToNew.TryGetValue(originalGuid,out var next)?next:originalGuid;sprite.spriteSheet=AssetDatabase.LoadAssetAtPath<Texture>(AssetDatabase.GUIDToAssetPath(mapped));EditorUtility.SetDirty(sprite);}
    }
   }
   var repaired=new List<string>();
   foreach(var guid in AssetDatabase.FindAssets("t:TMP_FontAsset",new[]{"Assets/MZXNative"})){
    var path=AssetDatabase.GUIDToAssetPath(guid);var font=AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(path);
    if(font==null||font.atlasPopulationMode!=TMPro.AtlasPopulationMode.Dynamic)continue;
    if(font.atlasTextures!=null&&font.atlasTextures.Length>0&&font.atlasTextures[0]!=null){
     if(font.material!=null){font.material.SetTexture("_MainTex",font.atlasTextures[0]);EditorUtility.SetDirty(font.material);}continue;
    }
    if(font.glyphTable.Count!=0||font.characterTable.Count!=0)
     throw new InvalidOperationException("Missing populated dynamic atlas requires recovery from its original pixels: "+path);
    if(font.sourceFontFile==null)throw new InvalidOperationException("Missing original dynamic font source: "+path);
    if(font.material==null)throw new InvalidOperationException("Missing original font material: "+path);
    var atlas=new Texture2D(font.atlasWidth,font.atlasHeight,TextureFormat.Alpha8,false){name=font.name+" Atlas"};
    atlas.LoadRawTextureData(new byte[font.atlasWidth*font.atlasHeight]);atlas.Apply();
    AssetDatabase.AddObjectToAsset(atlas,font);
    var serialized=new SerializedObject(font);var array=serialized.FindProperty("m_AtlasTextures");
    array.arraySize=1;array.GetArrayElementAtIndex(0).objectReferenceValue=atlas;serialized.ApplyModifiedPropertiesWithoutUndo();
    font.material.SetTexture("_MainTex",atlas);EditorUtility.SetDirty(font.material);EditorUtility.SetDirty(font);repaired.Add(path);
   }
   AssetDatabase.SaveAssets();File.WriteAllText("Research/FullGamePort/native-dynamic-font-atlas-repair.json",JsonUtility.ToJson(new FontAtlasReport{repairedFonts=repaired.ToArray()},true));
   return "Restored empty dynamic atlases from original font sources: "+repaired.Count;
  }
 }
}
