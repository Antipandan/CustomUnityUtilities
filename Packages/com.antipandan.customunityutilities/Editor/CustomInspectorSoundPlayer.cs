using System;
using UnityEditor;
using UnityEngine;
using Random = System.Random;

namespace CustomUtility.Editor
{
    [CustomEditor(typeof(SoundPlayer))]
    public sealed class CustomInspectorSoundPlayer : UnityEditor.Editor
    {
        private bool randomizeValues = false;
        private SoundPlayer player;
        private Random rand = new Random();
        private SerializedProperty volumeRangeProperty;
        private SerializedProperty pitchRangeProperty;
        private SerializedProperty audioSourceProperty;
        private SerializedProperty extraPlayTimeProperty;
        

        private void OnEnable()
        {
            player = (SoundPlayer)target;
            volumeRangeProperty = serializedObject.FindProperty("volumeRange");
            pitchRangeProperty = serializedObject.FindProperty("pitchRange");
            audioSourceProperty = serializedObject.FindProperty("source");
            extraPlayTimeProperty = serializedObject.FindProperty("extraPlayTime");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            // https://discussions.unity.com/t/how-to-show-the-standard-script-line-with-a-custom-editor/170088/3
            using (new EditorGUI.DisabledScope(true))
            {
                MonoScript script = MonoScript.FromMonoBehaviour((MonoBehaviour)target);
                EditorGUILayout.ObjectField("Script", script, typeof(MonoScript), false);
            }
            EditorGUILayout.ObjectField(audioSourceProperty);
            EditorGUILayout.BeginHorizontal();
                EditorGUILayout.PropertyField(extraPlayTimeProperty);
            EditorGUILayout.EndHorizontal();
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