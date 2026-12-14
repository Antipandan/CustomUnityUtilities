using CustomUtility.CopyComponent;
using UnityEngine;

namespace CustomUtility
{
    public interface IObjectBuilder<out T> where T : MonoBehaviour
    {
        public T BuilderObject { get; }

        #region Transform
        
        public T WithParent(Transform parent = null, bool worldPositionStays = true)
        {
            BuilderObject.transform.SetParent(parent, worldPositionStays);
            return BuilderObject;
        }

        public T WithTransform(Transform sourceTransform)
        {
            BuilderObject.transform.CopyTransform(sourceTransform);
            return BuilderObject;
        }

        public T WithPosition(Vector3 position)
        {
            BuilderObject.transform.position = position;
            return BuilderObject;
        }

        public T WithLocalPosition(Vector3 localPosition)
        {
            BuilderObject.transform.localPosition = localPosition;
            return BuilderObject;
        }

        public T WithRotation(Quaternion rotation)
        {
            BuilderObject.transform.rotation = rotation;
            return BuilderObject;
        }

        public T WithRotation(Vector3 eulerAngles)
        {
            BuilderObject.transform.localEulerAngles = eulerAngles;
            return BuilderObject;
        }

        public T WithLocalRotation(Quaternion localRotation)
        {
            BuilderObject.transform.localRotation = localRotation;
            return BuilderObject;
        }

        public T WithLocalScale(Vector3 scale)
        {
            BuilderObject.transform.localScale = scale;
            return BuilderObject;
        }

        #endregion
        
        #region Object

        public T WithName(string name)
        {
            BuilderObject.gameObject.name = name;
            return BuilderObject;
        }

        public T WithHideFlags(HideFlags flags)
        {
            BuilderObject.gameObject.hideFlags = flags;
            return BuilderObject;
        }

        #endregion

        #region Component

        public T WithTag(string tag)
        {
            BuilderObject.gameObject.tag = tag;
            return BuilderObject;
        }

        #endregion
        
        #region Behaviour

        public T WithIsActiveAndEnabled(bool isActiveAndEnabled = true)
        {
            BuilderObject.gameObject.SetActive(isActiveAndEnabled);
            return BuilderObject;
        }
        
        #endregion
        
        #region MonoBehaviour

        public T WithRunInEditMode(bool runInEditMode = true)
        {
            BuilderObject.runInEditMode = runInEditMode;
            return BuilderObject;
        }

        public T WithUseGUILayout(bool useGUILayout = true)
        {
            BuilderObject.useGUILayout = useGUILayout;
            return BuilderObject;
        }
        
        #endregion

        #region GameObject

        public T WithComponent<TComponent>() where TComponent : Component
        {
            BuilderObject.gameObject.AddComponent<TComponent>();
            return BuilderObject;
        }

        public T WithStatic(bool isStatic = false)
        {
            BuilderObject.gameObject.isStatic = isStatic;
            return BuilderObject;
        }

        public T AddLayer(string layerName)
        {
            BuilderObject.gameObject.layer = LayerMask.NameToLayer(layerName);
            return BuilderObject;
        }

        public T AddLayer(LayerMask layerMask)
        {
            BuilderObject.gameObject.layer = BuilderObject.gameObject.layer.AddLayer(layerMask);
            return BuilderObject;
        }

        public T AddLayer(int mask)
        {
            BuilderObject.gameObject.layer = BuilderObject.gameObject.layer.AddLayer(mask);
            return BuilderObject;
        }

        public T RemoveLayer(LayerMask removalMask)
        {
            BuilderObject.gameObject.layer = BuilderObject.gameObject.layer.RemoveLayer(removalMask);
            return BuilderObject;
        }

        public T RemoveLayer(int mask)
        {
            BuilderObject.gameObject.layer = BuilderObject.gameObject.layer.RemoveLayer(mask);
            return BuilderObject;
        }

        #endregion
        
    }
}