using UnityEngine;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;

[System.Serializable] 
public class Clip {
    public AnimationClip idle;
    public AnimationClip walk;
    public AnimationClip changeUp;
    public AnimationClip holdUp;
    public AnimationClip changeDown;
    public AnimationClip changeUpMove;
    public AnimationClip holdUpMove;
    public AnimationClip stopUpMove;
}

public enum ClipName {
    Idle,
    Walk,
    ChangeUp,
    HoldUp,
    ChangeDown,
    ChangeUpMove,
    HoldUpMove,
    StopUpMove
}

public class AnimationControl : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Clip clip;

    [SerializeField]
    private ClipName clipNumber;

    private Dictionary<ClipName, AnimationClip> animationClips;

    void Start()
    {
        animationClips = new Dictionary<ClipName, AnimationClip>
        {
            {ClipName.Idle,         clip.idle},
            {ClipName.Walk,         clip.walk},
            {ClipName.ChangeUp,     clip.changeUp},
            {ClipName.HoldUp,       clip.holdUp},
            {ClipName.ChangeDown,   clip.changeDown},
            {ClipName.ChangeUpMove, clip.changeUpMove},
            {ClipName.HoldUpMove,   clip.holdUpMove},
            {ClipName.StopUpMove,   clip.stopUpMove}
        };
    }

    void FixedUpdate()
    {
        animator.Play(animationClips[clipNumber].name);
    }
}
