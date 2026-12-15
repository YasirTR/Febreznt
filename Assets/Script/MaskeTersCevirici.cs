using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class MaskeTersCevirici : Image
{
  

    public override Material GetModifiedMaterial(Material baseMaterial)
    {
        Material mat = base.GetModifiedMaterial(baseMaterial);

        // Bu materyalin Stencil (Þablon) ayarlarýný deðiþtiriyoruz
        // Unity'nin maskeleme sistemine "Beni gördüðün yeri çizme" diyoruz.
        mat.SetInt("_StencilComp", (int)CompareFunction.NotEqual);
        return mat;
    }
}