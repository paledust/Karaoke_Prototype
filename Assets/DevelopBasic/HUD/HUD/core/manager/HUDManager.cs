using UnityEngine;
using System.Collections.Generic;
using System;

namespace Simple_HUD
{
    public class HUD_Param{}
    public class HUDManager : Singleton<HUDManager>
    {
        [Header("配置")]
        [SerializeField] private Canvas hudCanvas;

        private Camera worldCam;
        private readonly Dictionary<Type, IHUDComponent> dictHUDComponents = new Dictionary<Type, IHUDComponent>();

        protected override void Awake()
        {
            //初始化HUD组件
            dictHUDComponents.Clear();
            var hudComponents = GetComponents<IHUDComponent>();
            for (int i = 0; i < hudComponents.Length; i++)
            {
                IHUDComponent component = hudComponents[i];
                Type type = component.GetType();
                if (dictHUDComponents.ContainsKey(type))
                    continue;

                dictHUDComponents.Add(type, component);
                component.Init();
            }
            worldCam = Camera.main;

            base.Awake();
        }

        protected override void OnDestroy()
        {
            CleanupHUDComponents();
            dictHUDComponents.Clear();
            worldCam = null;

            base.OnDestroy();
        }
        void CleanupHUDComponents()
        {
            foreach (var component in dictHUDComponents.Values)
            {
                if (component is UnityEngine.Object unityObject && unityObject == null)
                    continue;

                component.CleanUp();
            }
        }
        
        public Vector2 WorldToHUDPoint(Vector3 worldPosition)
        {
            Vector3 screenPos = worldCam.WorldToScreenPoint(worldPosition);
            RectTransform canvasRect = hudCanvas.GetComponent<RectTransform>();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPos,
                hudCanvas.renderMode == RenderMode.ScreenSpaceOverlay?null:hudCanvas.worldCamera,
                out Vector2 localPoint
            );
            return localPoint;
        } 

        public T GetHUDComponent<T>() where T : class, IHUDComponent
        {
            Type type = typeof(T);
            if (dictHUDComponents.TryGetValue(type, out var component))
                return component as T;
            return default;
        }

        public bool TryGetHUDComponent<T>(out T hudComponent) where T : class, IHUDComponent
        {
            hudComponent = null;
            Type type = typeof(T);
            if (!dictHUDComponents.TryGetValue(type, out var component))
                return false;

            hudComponent = component as T;
            return hudComponent != null;
        }

        public T PopHUDElement<T>(Vector2 pos, GameObject prefab) where T : IHUD
        {
            if (hudCanvas == null || prefab == null)
            {
                return default;
            }

            Transform parent = hudCanvas.transform;
            GameObject uiObj;

            uiObj = Instantiate(prefab, parent);
            uiObj.transform.localPosition = pos;
            uiObj.transform.SetAsLastSibling();
            return uiObj.GetComponent<T>();
        }
    }
}