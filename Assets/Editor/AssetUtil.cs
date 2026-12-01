using System.IO;
using UnityEditor;
using UnityEngine;

namespace ChickenShooter.EditorTools
{
    static class AssetUtil
    {
        public static Sprite Sprite(string name)
        {
            string path = $"Assets/Art/{name}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        public static AudioClip Audio(string name)
        {
            string path = $"Assets/Audio/{name}.wav";
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            bool music = name.StartsWith("music");
            settings.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        public static void Folder(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            AssetDatabase.Refresh();
        }

        // Keeps the existing asset (and its references) when it is generated again.
        public static T Data<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        // Assigns private [SerializeField] fields.
        public static void Set(Object target, string field, object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null) throw new System.ArgumentException($"{target.GetType().Name} has no field {field}");

            switch (value)
            {
                case Object reference: property.objectReferenceValue = reference; break;
                case Object[] references:
                    property.arraySize = references.Length;
                    for (int i = 0; i < references.Length; i++)
                        property.GetArrayElementAtIndex(i).objectReferenceValue = references[i];
                    break;
                case int number: property.intValue = number; break;
                case float number: property.floatValue = number; break;
                case bool flag: property.boolValue = flag; break;
                case string text: property.stringValue = text; break;
                case Vector2 vector: property.vector2Value = vector; break;
                default: throw new System.ArgumentException($"Unsupported value for {field}");
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
