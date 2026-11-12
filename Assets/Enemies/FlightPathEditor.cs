#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FlightPath))]
public class FlightPathEditor : Editor
{
    //Tool sempre scritto da gemini, questo per editare la curva di FlightPath.cs nell'editor e renderla visibile
    //Questo script aggiunge le maniglie di trascinamento nella finestra Scene
    //permette di aggiungere nuovi punti tenendo premuto Shift + Click sinistro. 
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        FlightPath path = (FlightPath)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Aggiungi Punto"))
        {
            Undo.RecordObject(path, "Aggiungi Punto");
            Vector3 lastPos = path.points.Count > 0 ? path.points[path.points.Count - 1] : Vector3.zero;
            path.points.Add(lastPos + Vector3.right);
            EditorUtility.SetDirty(path);
        }

        if (GUILayout.Button("Rimuovi Ultimo Punto") && path.points.Count > 2)
        {
            Undo.RecordObject(path, "Rimuovi Punto");
            path.points.RemoveAt(path.points.Count - 1);
            EditorUtility.SetDirty(path);
        }
    }

    private void OnSceneGUI()
    {
        FlightPath path = (FlightPath)target;
        Event e = Event.current;

        // Shift + Click sinistro nella vista Scena per disegnare punti direttamente a schermo
        if (e.type == EventType.MouseDown && e.button == 0 && e.shift)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (Mathf.Abs(ray.direction.z) > 0.0001f)
            {
                float t = (path.transform.position.z - ray.origin.z) / ray.direction.z;
                Vector3 worldPos = ray.origin + ray.direction * t;

                Undo.RecordObject(path, "Disegna Punto Percorso");
                path.points.Add(path.transform.InverseTransformPoint(worldPos));
                EditorUtility.SetDirty(path);
                e.Use();
            }
        }

        // Maniglie per spostare ogni singolo nodo della curva
        for (int i = 0; i < path.points.Count; i++)
        {
            EditorGUI.BeginChangeCheck();
            Vector3 worldPoint = path.transform.TransformPoint(path.points[i]);
            
            Handles.Label(worldPoint + Vector3.up * 0.25f, $"P{i}");
            Vector3 newWorldPoint = Handles.PositionHandle(worldPoint, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(path, "Sposta Punto Percorso");
                path.points[i] = path.transform.InverseTransformPoint(newWorldPoint);
                EditorUtility.SetDirty(path);
            }
        }
    }
}
#endif