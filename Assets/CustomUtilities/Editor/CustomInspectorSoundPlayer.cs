using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Random = System.Random;

namespace CustomUtility.Editor
{
    [CustomEditor(typeof(SoundPlayer))]
    public sealed class CustomInspectorSoundPlayer : UnityEditor.Editor
    {
        private bool randomizeValues = false;
        private SoundPlayer player;
        private Random rand = new Random();
        SerializedProperty volumeRangeProperty;
        SerializedProperty pitchRangeProperty;
        SerializedProperty audioSourceProperty;
        SerializedProperty extraPlayTimeProperty;
        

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

        private float ClampExtraPlayTime(float value)
        {
            return Mathf.Clamp(value, 0f, 9999999f);
        }
        
    }
}