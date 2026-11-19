using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // On the first map's ground group in a saved scene: what fills the ground between the towers (low buildings, parks,
    // car parks, trees) is built when the scene starts, not kept in the scene file. It is several thousand faces of
    // plain shapes made from dice with a fixed seed, the same every time, and written into a scene it added well over
    // a megabyte of text to each of the two that every regeneration rewrote.
    public sealed class ConstructionDropGround : MonoBehaviour
    {
        private void Awake(){if(transform.childCount==0)ConstructionDropGreybox.FillGround(transform);}
    }
}
