using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(StaminaSystem))]
[CanEditMultipleObjects]
public class StaminaSystemEditor : Editor
{
    StaminaSystem staminaSystem;
    GameObject gameObject;

    SerializedProperty currentStamina;
    SerializedProperty maximumStamina;
    SerializedProperty drainRate;
    SerializedProperty regenRate;
    SerializedProperty regenDelay;
    SerializedProperty hasSmoothAnimation;
    SerializedProperty animationDuration;
    SerializedProperty staminaBarPrefabToSpawn;

    void OnEnable()
    {
        staminaSystem = target as StaminaSystem;
        gameObject = staminaSystem.gameObject;

        currentStamina          = serializedObject.FindProperty("CurrentStamina");
        maximumStamina          = serializedObject.FindProperty("MaximumStamina");
        drainRate               = serializedObject.FindProperty("DrainRate");
        regenRate               = serializedObject.FindProperty("RegenRate");
        regenDelay              = serializedObject.FindProperty("RegenDelay");
        hasSmoothAnimation      = serializedObject.FindProperty("HasSmoothAnimation");
        animationDuration       = serializedObject.FindProperty("AnimationDuration");
        staminaBarPrefabToSpawn = serializedObject.FindProperty("StaminaBarPrefabToSpawn");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Stamina", EditorStyles.boldLabel);
        using (new GUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.PropertyField(maximumStamina);
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(currentStamina);
            if (EditorGUI.EndChangeCheck())
                currentStamina.floatValue = Mathf.Clamp(currentStamina.floatValue, 0, maximumStamina.floatValue);
        }

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Drain & Regen", EditorStyles.boldLabel);
        using (new GUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.PropertyField(drainRate);
            EditorGUILayout.PropertyField(regenRate);
            EditorGUILayout.PropertyField(regenDelay);
        }

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Smooth Animation When Stamina Changes", EditorStyles.boldLabel);
        using (new GUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.PropertyField(hasSmoothAnimation, new GUIContent("Has Smooth Animation"));
            if (hasSmoothAnimation.boolValue)
                animationDuration.floatValue = EditorGUILayout.Slider("Animation Duration", animationDuration.floatValue, 0f, 2f);
        }

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Add Stamina Bar Object To The Scene", EditorStyles.boldLabel);
        using (new GUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.PropertyField(staminaBarPrefabToSpawn);

            if (GUILayout.Button("Add Stamina Bar"))
            {
                GameObject spawned = Utilities.Instance.Prefab.Instantiate(staminaSystem.StaminaBarPrefabToSpawn);
                spawned.transform.position = gameObject.transform.position;
                spawned.transform.rotation = gameObject.transform.rotation;
                spawned.transform.SetParent(gameObject.transform);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}
