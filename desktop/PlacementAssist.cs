using UnityEngine;
using TowerDefense.Towers.Placement;

namespace TowerDefense.UI.HUD
{
    public partial class GameUI
    {
        // Probe increasingly large rings in screen space so the tolerance scales
        // with resolution. Always prefer a direct hit. No extra colliders.
        static readonly Vector2[] Directions = BuildDirections();
        static Vector2[] BuildDirections()
        {
            var result = new Vector2[16];
            for (int i=0; i<result.Length; i++) {
                float angle = i * Mathf.PI * 2 / result.Length;
                result[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }
            return result;
        }

        bool TryAssist(UIPointer pointer)
        {
            if (TryBuildRay(pointer.ray)) return true;
            Vector2 center = pointer.pointer.currentPosition;
            float step = Screen.height * .018f;
            for (int ring=1; ring<=3; ring++) {
                foreach (var dir in Directions) {
                    Vector2 point = center + dir * (step*ring);
                    if (m_Camera.pixelRect.Contains(point) &&
                        TryBuildRay(m_Camera.ScreenPointToRay(point))) return true;
                }
            }
            return false;
        }

        bool TryBuildRay(Ray ray)
        {
            RaycastHit hit;
            if (!Physics.Raycast(ray,out hit,float.MaxValue,placementAreaMask)) return false;
            var area = hit.collider.GetComponent<IPlacementArea>();
            if (area == null) return false;
            var size = m_CurrentTower.controller.dimensions;
            if (area.Fits(area.WorldToGrid(hit.point,size),size) != TowerFitStatus.Fits) return false;
            // The same validated ghost drives both the preview and the purchase.
            MoveGhostWithRaycastHit(hit);
            return true;
        }
    }
}
