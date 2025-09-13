using Sirenix.OdinInspector;
using UnityEngine;

namespace AbilitySystem.Model
{
    [CreateAssetMenu(fileName = "AbilityData", menuName = "AbilitySystem/AbilityData")]
    public class AbilityData : ScriptableObject
    {
        [VerticalGroup("row1/left")] public AnimationClip animationClip;
        [VerticalGroup("row1/left"), ReadOnly] public int animationClipHash;
        [VerticalGroup("row1/left")] public float duration;
        [PreviewField(50, ObjectFieldAlignment.Right), HideLabel]
        [HorizontalGroup("row1", 50), VerticalGroup("row1/right")] public Sprite icon;

        void OnValidate()
        {
            animationClipHash = Animator.StringToHash(animationClip.name);
        }
    }
}
