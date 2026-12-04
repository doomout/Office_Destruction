using UnityEngine;
namespace Office_Destruction
{
    [CreateAssetMenu(menuName="Office_Destruction/Character Catalog")]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "OfficeRampage", null, "OfficeCharacterCatalog")]
    public sealed class OfficeCharacterCatalog : ScriptableObject
    {
        public GameObject[] male,female;
    }
}
