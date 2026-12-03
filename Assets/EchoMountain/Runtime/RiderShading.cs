using UnityEngine;

namespace EchoMountain.Riding
{
    internal static class RiderShading
    {
        internal static void Apply(Material material, Color color, bool toon)
        {
            Material template = toon ? Resources.Load<Material>("RiderToon") : null;
            if (template)
            {
                material.shader = template.shader;
                material.CopyPropertiesFromMaterial(template);
                material.SetColor("_BaseColor", color);
                material.SetColor("_Color", color);
                material.SetColor("_1st_ShadeColor", color * new Color(0.68f, 0.75f, 0.88f));
                material.SetColor("_2nd_ShadeColor", color * new Color(0.42f, 0.50f, 0.65f));
            }
            else
            {
                material.shader = Shader.Find("Universal Render Pipeline/Lit");
                material.color = color;
                material.SetFloat("_Smoothness", 0.12f);
            }
        }
    }
}
