using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [Header("Animation")]
    public float _defaultFadeTime = 0.1f;
    public string _currentAnim;
    public Animator _animator;
    public void PlayAnim(string stateName, float fade = -1f)
    {
        if (_currentAnim == stateName) return;
        _currentAnim = stateName;

        float f = fade < 0f ? _defaultFadeTime : fade;
        if (f <= 0f) _animator.Play(stateName, 0);
        else _animator.CrossFadeInFixedTime(stateName, f, 0);
    }
}
