using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // A box in the scene (the transform's position, rotation and scale) a player is out for entering. Not a collider:
    // nothing hits it, sees it or stands on it.
    public sealed class ReviewKillZone : MonoBehaviour
    {
        public bool Contains(Vector3 point)
        {
            var local=transform.InverseTransformPoint(point);
            return Mathf.Abs(local.x)<=.5f&&Mathf.Abs(local.y)<=.5f&&Mathf.Abs(local.z)<=.5f;
        }
        private void OnDrawGizmos()
        {
            Gizmos.matrix=transform.localToWorldMatrix;Gizmos.color=new Color(1f,.2f,.15f,.18f);Gizmos.DrawCube(Vector3.zero,Vector3.one);
            Gizmos.color=new Color(1f,.2f,.15f,.9f);Gizmos.DrawWireCube(Vector3.zero,Vector3.one);
        }
    }
}
