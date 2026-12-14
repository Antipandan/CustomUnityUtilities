using CustomUtility;
using UnityEngine;
public class SoundManager : SingletonObjectPool<SoundPlayer>
{
    protected override void CopyItems(SoundPlayer target, SoundPlayer source)
    {
        source.CopyComponent(target);
    }
}