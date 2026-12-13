using UnityEngine;

namespace Pacmard.UnusedAssetFinder.Tests
{
    /// <summary>
    /// Component with the field shapes the scanner must follow: hidden, arrays, nested.
    /// Lives in a runtime assembly because Unity refuses to add editor-only scripts to objects.
    /// </summary>
    public class TestHolder : MonoBehaviour
    {
        [System.Serializable]
        public class Inner
        {
            public Texture tex;
        }

        [HideInInspector] public Texture hidden;
        public Texture[] texArray;
        public float[] big;
        public Inner[] nested;

        // References kept as text rather than as object references.
        public string guidRef;
        public string pathRef;
        public string jsonRef;
        public string folderRef;
        public string[] strings;
    }
}
