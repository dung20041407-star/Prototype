using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.Collections.Generic;
#endif

[CreateAssetMenu(menuName = "Items/Equipment Animation Set")]
public sealed class EquipmentAnimationSet : ScriptableObject
{
    [Serializable]
    private sealed class Track
    {
        public AnimationClip body;
        public AnimationClip overlay;
        [HideInInspector] public AnimationClip bakedOverlay;
        [HideInInspector] public AnimationClip bakedBody;
        [HideInInspector] public Sprite[] poses;
        [HideInInspector] public Sprite[] sprites;
        [HideInInspector] public float[] times;
    }

    [SerializeField] private Track[] tracks = Array.Empty<Track>();
    [SerializeField, HideInInspector] private bool hasFrames;
    public bool HasFrames => hasFrames;

    // Always follow the rendered pose. Time only disambiguates repeated poses.
    public bool TryFrame(AnimationClip clip, Sprite pose, float seconds, out Sprite sprite)
    {
        sprite = null;
        foreach (var t in tracks)
        {
            if (t.body != clip || !t.overlay || t.overlay != t.bakedOverlay || t.body != t.bakedBody)
                continue;
            int match = -1;
            for (int i = 0; i < t.poses.Length; i++)
                if (t.poses[i] == pose && (match < 0 || t.times[i] <= seconds))
                    match = i;
            if (match < 0) return false;
            sprite = t.sprites[match];
            return true;
        }
        return false;
    }

#if UNITY_EDITOR
    private static List<ObjectReferenceKeyframe> Keys(AnimationClip clip)
    {
        var keys = new List<ObjectReferenceKeyframe>();
        foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
        {
            if (binding.type != typeof(SpriteRenderer) || binding.propertyName != "m_Sprite") continue;
            if (keys.Count > 0) throw new InvalidOperationException($"{clip.name}: use one SpriteRenderer track.");
            foreach (var key in AnimationUtility.GetObjectReferenceCurve(clip, binding))
            {
                if (keys.Count > 0 && keys[keys.Count - 1].time == key.time)
                    keys.RemoveAt(keys.Count - 1);
                keys.Add(key);
            }
        }
        if (keys.Count == 0) throw new InvalidOperationException($"{clip.name}: missing sprite keys.");
        return keys;
    }

    public void Bake()
    {
        var result = new List<Track>();
        var seen = new HashSet<AnimationClip>();
        foreach (var source in tracks)
        {
            var t = new Track { body = source.body, overlay = source.overlay };
            result.Add(t);
            if (!t.overlay) continue;
            if (!t.body || !seen.Add(t.body))
                throw new InvalidOperationException($"{name}: missing or duplicate body clip for {t.overlay.name}.");
            var poses = Keys(t.body);
            var art = Keys(t.overlay);
            if (art.Count != poses.Count)
                throw new InvalidOperationException($"{t.overlay.name}: expected {poses.Count} sprite keys for {t.body.name}, got {art.Count}.");
            t.poses = poses.ConvertAll(k => k.value as Sprite).ToArray();
            t.sprites = art.ConvertAll(k => k.value as Sprite).ToArray();
            t.times = poses.ConvertAll(k => k.time).ToArray();
            t.bakedBody = t.body;
            t.bakedOverlay = t.overlay;
        }
        Undo.RecordObject(this, "Bake equipment sprites");
        tracks = result.ToArray();
        hasFrames = seen.Count > 0;
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssetIfDirty(this);
    }

    [CustomEditor(typeof(EquipmentAnimationSet))]
    private sealed class Inspector : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var entries = serializedObject.FindProperty("tracks");
            entries.arraySize = Mathf.Max(0, EditorGUILayout.DelayedIntField("Clip count", entries.arraySize));
            for (int i = 0; i < entries.arraySize; i++)
            {
                var entry = entries.GetArrayElementAtIndex(i);
                var body = entry.FindPropertyRelative("body");
                var overlay = entry.FindPropertyRelative("overlay");
                var clip = body.objectReferenceValue as AnimationClip;
                entry.isExpanded = EditorGUILayout.Foldout(entry.isExpanded,
                    clip ? clip.name : $"Clip {i + 1}", true);
                if (!entry.isExpanded) continue;
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(body);
                EditorGUILayout.PropertyField(overlay);
                if (clip)
                {
                    try { EditorGUILayout.LabelField("Required sprite keys", Keys(clip).Count.ToString()); }
                    catch (InvalidOperationException e) { EditorGUILayout.HelpBox(e.Message, MessageType.Warning); }
                }
                EditorGUI.indentLevel--;
            }
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.HelpBox("Assign one overlay sprite key per body key, in order. Match pivot and pixels per unit. Bake again after editing either clip. Empty tracks hide the gear.", MessageType.Info);
            if (GUILayout.Button("Bake Equipment Frames"))
            {
                var asset = (EquipmentAnimationSet)target;
                try { asset.Bake(); Debug.Log($"Baked {asset.name}", asset); }
                catch (InvalidOperationException e) { Debug.LogError(e.Message, asset); }
            }
        }
    }
#endif
}
