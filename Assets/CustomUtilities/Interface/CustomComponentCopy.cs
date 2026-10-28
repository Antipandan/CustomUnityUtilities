using UnityEditorInternal;
using UnityEngine;

namespace CustomUtility.Interface
{
    public abstract class CustomComponentCopy<TComponent> where TComponent : Component
    {
        public virtual void CustomCopy()
        {
            
        }
        
        public virtual void CopyTo(TComponent source, GameObject destination)
        {
            if (source == null || destination == null || !destination.TryGetComponent(source.GetType(), out _)) return;
#if UNITY_EDITOR
            
            ComponentUtility.CopyComponent(source);
            ComponentUtility.PasteComponentAsNew(destination);
#endif
            return;
        }

        public virtual void CopyTo(TComponent source, TComponent destination)
        {
            if (source == null || destination == null) return;
#if UNITY_EDITOR
            ComponentUtility.CopyComponent(source);
            ComponentUtility.PasteComponentValues(destination);
#endif
            return;
        }
    }
}