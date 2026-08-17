using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class UI_MaskInverter : Image
{
    public override Material materialForRendering
    {
        get
        {
            Material result = new Material(base.materialForRendering);

            // Change Stencil Comparison to "NotEqual" to invert the masking effect
            result.SetInt("_StencilComp", (int)CompareFunction.NotEqual);
            return result;
        }
    }
}
