using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    /// <summary>
    /// One complete firearm: grip / trigger / fire modes / slide cycle / pump / charging handle /
    /// magazine / shell loading / ejection / recoil / hitscan. Mesh and parts are built by GunModels.
    /// </summary>
    public partial class GunController : MonoBehaviour
    {
        public void UpdateDisplay()
        {
            displayDirty = false;
            string s = BuildDisplay();
            if (displayText != null && s != lastDisplay)
            {
                displayText.text = s;
                lastDisplay = s;
            }
        }
    }
}
