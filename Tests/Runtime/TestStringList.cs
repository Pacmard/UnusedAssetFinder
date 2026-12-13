using UnityEngine;

namespace Pacmard.UnusedAssetFinder.Tests
{
    /// <summary>
    /// Stands in for assets that name other assets as text (an Addressables group stores
    /// the GUIDs of its entries this way).
    /// </summary>
    public class TestStringList : ScriptableObject
    {
        public string[] values;
    }
}
