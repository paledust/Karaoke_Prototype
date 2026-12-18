using System.Collections.Generic;
using UnityEngine;

namespace Simple_HUD
{
    public class HUD_IconComponent : MonoBehaviour, IHUDComponent
    {
        [SerializeField] private GameObject iconPrefab;
        private List<HUD_Icon> listIcons;

        public void Init()
        {
            listIcons = new List<HUD_Icon>();
        }
        public void CleanUp()
        {
            foreach(var icon in listIcons)
            {
                if(icon != null)
                {
                    Destroy(icon);
                }
            }
            listIcons.Clear();
        }
        public HUD_Icon PopIconAtWorldPos(Vector3 worldPos, GameObject parent, Sprite icon)
        {
            Vector2 scrPos = HUDManager.Instance.WorldToHUDPoint(worldPos);
            HUD_Icon hud_icon = HUDManager.Instance.PopHUDElement<HUD_Icon>(scrPos, iconPrefab);
            hud_icon.Init(icon, parent);
            listIcons.Add(hud_icon);
            return hud_icon;
        }
        public HUD_Icon PopIconAtWorldPos(Vector3 worldPos, GameObject parent, HUD_Icon iconPrefab)
        {
            Vector2 scrPos = HUDManager.Instance.WorldToHUDPoint(worldPos);
            HUD_Icon hud_icon = HUDManager.Instance.PopHUDElement<HUD_Icon>(scrPos, iconPrefab.gameObject);
            hud_icon.Init(null, parent);
            listIcons.Add(hud_icon);
            return hud_icon;
        }
    }
}
