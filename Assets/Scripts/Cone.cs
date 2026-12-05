using System.Collections.Generic;
using UnityEngine;

public static class Cone
{
    public static Collider[] OverlapCone(
        Vector3 origin, 
        Vector3 direction, 
        float radius, 
        float coneAngle, 
        int layerMask = Physics.DefaultRaycastLayers, 
        QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
    {
        // 1. Get all colliders within the spherical range
        Collider[] hits = Physics.OverlapSphere(origin, radius, layerMask, queryTriggerInteraction);
        List<Collider> validHits = new List<Collider>();

        float halfAngle = coneAngle * 0.5f;
        Vector3 normalizedDir = direction.normalized;

        // 2. Filter colliders by angle
        foreach (Collider hit in hits)
        {
            // Use ClosestPoint to catch large colliders whose edges enter the cone
            Vector3 closestPoint = hit.ClosestPoint(origin);
            Vector3 dirToTarget = (closestPoint - origin).normalized;

            // If origin is inside the collider, ClosestPoint equals origin (dirToTarget is zero)
            if (dirToTarget == Vector3.zero || Vector3.Angle(normalizedDir, dirToTarget) <= halfAngle)
            {
                validHits.Add(hit);
            }
        }

        return validHits.ToArray();
    }
}
