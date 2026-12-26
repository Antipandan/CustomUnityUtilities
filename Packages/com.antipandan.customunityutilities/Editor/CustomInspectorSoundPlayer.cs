using System;
using UnityEditor;
using UnityEngine;
using Random = System.Random;

namespace CustomUtility.Editor
{
    [CustomEditor(typeof(SoundPlayer))]
    public sealed class CustomInspectorSoundPlayer : UnityEditor.Editor
    {
        private SerializedProperty extraPlayTimeProperty;
        private SerializedProperty volumeRangeProperty;
        private SerializedProperty audioSourceProperty;
        private SerializedProperty pitchRangeProperty;
        
        private readonly Random rand = new Random();
        private bool randomizeValues = false;
        private SoundPlayer player;

        /// <summary>
        /// Initializes the inspector editor and caches serialized properties for display.
        /// </summary>
        public void OnEnable()
        {
            player = (SoundPlayer)target;
            extraPlayTimeProperty = serializedObject.FindProperty("extraPlayTime");
            volumeRangeProperty = serializedObject.FindProperty("volumeRange");
            pitchRangeProperty = serializedObject.FindProperty("pitchRange");
            audioSourceProperty = serializedObject.FindProperty("source");
        }

        /// <summary>
        /// Renders the inspector UI for the <see cref="SoundPlayer"/> component.
        /// </summary>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            // https://discussions.unity.com/t/how-to-show-the-standard-script-line-with-a-custom-editor/170088/3
            // greyed out field that shows what it is
            using (new EditorGUI.DisabledScope(true))
            {
                MonoScript script = MonoScript.FromMonoBehaviour((MonoBehaviour)target);
                EditorGUILayout.ObjectField("Script", script, typeof(MonoScript), false);
            }
            // field to fill in audio source reference
            EditorGUILayout.ObjectField(audioSourceProperty);
            // slider for extra play time
            EditorGUILayout.BeginHorizontal();
                EditorGUILayout.PropertyField(extraPlayTimeProperty);
            EditorGUILayout.EndHorizontal();
            // foldout to randomize values
            randomizeValues = EditorGUILayout.BeginFoldoutHeaderGroup(randomizeValues, "Randomize Values");
            if (randomizeValues)
            {
                EditorGUILayout.PropertyField(volumeRangeProperty);
                EditorGUILayout.PropertyField(pitchRangeProperty);
                if (GUILayout.Button("Randomize Values")) player.RandomizeValues(rand);
                if (GUILayout.Button("Randomize Pitch")) player.RandomizePitch(rand);
                if (GUILayout.Button("Randomize Volume")) player.RandomizeVolume(rand);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            
            serializedObject.ApplyModifiedProperties();
        }
        
    }
}