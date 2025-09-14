#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace UltEvents.CustomUtilities
{
    [CustomEditor(typeof(UltEventHolderWithButton))]
    [CanEditMultipleObjects]
    public class UltEventButtonEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            UltEventHolderWithButton ultEventButton = (UltEventHolderWithButton)target;
            if (GUILayout.Button("Cast Event"))
                ultEventButton.Invoke();
        }
    }
}
#endif