using UnityEngine;
namespace Office_Destruction
{
    // Marker on an ordinary destructible prop, so every existing weapon can destroy a story server.
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "OfficeRampage", null, "OfficeStoryServer")]
    public sealed class OfficeStoryServer : MonoBehaviour
    {
        public int index;
    }
}
