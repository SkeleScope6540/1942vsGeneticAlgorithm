using System.Collections.Generic;
using UnityEngine;

public class FlightPath : MonoBehaviour
{
    //Codice scritto da Gemini per far volare in traiettoria più fluida gli aerei nemici, basato sulle spline di Catmull-Rom
    //Crea questo script e assegnalo a un GameObject vuoto nella scena (es. PercorsoCerchio)
    //Calcola la curva e garantisce che i punti siano equidistanti, evitando che i nemici accelerino o rallentino nelle curve strette.
    public List<Vector3> points = new List<Vector3>()
    {
        new Vector3(-3, 2, 0),
        new Vector3(0, 4, 0),
        new Vector3(3, 2, 0),
        new Vector3(0, 0, 0)
    };

    [Tooltip("Se attivo, collega l'ultimo punto al primo creando un cerchio/anello continuo.")]
    public bool isLoop = true;
    public bool drawLine = true;
    public Color gizmoColor = Color.cyan;

    // Restituisce una lista di punti equidistanti in coordinate globali (World Space)
    public List<Vector3> GetEvenlySpacedPoints(float spacing = 0.2f, int resolution = 30)
    {
        List<Vector3> spacedPoints = new List<Vector3>();
        if (points.Count < 2) return spacedPoints;

        Vector3 previousPoint = transform.TransformPoint(points[0]);
        spacedPoints.Add(previousPoint);
        float distanceSinceLastPoint = 0f;

        int segmentCount = isLoop ? points.Count : points.Count - 1;

        for (int i = 0; i < segmentCount; i++)
        {
            for (int step = 1; step <= resolution; step++)
            {
                float t = step / (float)resolution;
                Vector3 currentPoint = transform.TransformPoint(GetPointOnSegment(i, t));
                distanceSinceLastPoint += Vector3.Distance(previousPoint, currentPoint);

                while (distanceSinceLastPoint >= spacing)
                {
                    float overshoot = distanceSinceLastPoint - spacing;
                    Vector3 newSpacedPoint = currentPoint + (previousPoint - currentPoint).normalized * overshoot;
                    spacedPoints.Add(newSpacedPoint);
                    distanceSinceLastPoint = overshoot;
                    previousPoint = newSpacedPoint;
                }
                previousPoint = currentPoint;
            }
        }

        return spacedPoints;
    }

    // Calcolo interpolazione Catmull-Rom
    public Vector3 GetPointOnSegment(int segmentIndex, float t)
    {
        int count = points.Count;
        Vector3 p0, p1, p2, p3;

        if (isLoop)
        {
            p0 = points[(segmentIndex - 1 + count) % count];
            p1 = points[segmentIndex % count];
            p2 = points[(segmentIndex + 1) % count];
            p3 = points[(segmentIndex + 2) % count];
        }
        else
        {
            p1 = points[segmentIndex];
            p2 = points[segmentIndex + 1];
            p0 = segmentIndex == 0 ? p1 + (p1 - p2) : points[segmentIndex - 1];
            p3 = segmentIndex + 2 >= count ? p2 + (p2 - p1) : points[segmentIndex + 2];
        }

        float t2 = t * t;
        float t3 = t2 * t;

        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
        );
    }

    // Disegna l'anteprima della linea nell'Editor
    private void OnDrawGizmos()
    {
        if (points == null || points.Count < 2) return;

        Gizmos.color = drawLine?gizmoColor:Color.clear;
        int segmentCount = isLoop ? points.Count : points.Count - 1;
        int resolution = 20;

        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 prev = transform.TransformPoint(GetPointOnSegment(i, 0));
            for (int step = 1; step <= resolution; step++)
            {
                Vector3 next = transform.TransformPoint(GetPointOnSegment(i, step / (float)resolution));
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }
    }
}