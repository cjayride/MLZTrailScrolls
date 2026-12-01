using System.Collections;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal sealed class TrailRecipeCostRetry : MonoBehaviour
    {
        internal static void Start(Plugin plugin)
        {
            plugin.gameObject.AddComponent<TrailRecipeCostRetry>();
        }

        private void Start()
        {
            StartCoroutine(RetryApply());
        }

        private IEnumerator RetryApply()
        {
            for (int i = 0; i < 30; i++)
            {
                yield return new WaitForSeconds(3f);
                if (ObjectDB.instance != null)
                {
                    TrailRecipeCosts.Apply(ObjectDB.instance);
                    TrailScrollPrefabs.Fix(ObjectDB.instance);
                }
            }
        }
    }
}