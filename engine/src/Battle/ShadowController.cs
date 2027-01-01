using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ShadowController : MonoBehaviour
{
    public bool _autoAttachToGround;
    public float _attachOffset;
    public bool _simplyUseTileHeight;
    public bool _enableAdvanced;
    public bool _alwaysUseSpineOffset;
    public SpriteRenderer _sprite;
    public Transform _graphic;
    public FaceSwitcher _faceSwitcher;
    public Spine.Unity.BoneFollower _boneToFollow;
    public bool _specialInit;
    public bool _simpleFollow;
    public DG.Tweening.Ease _easeType;
    public Tile m_currentTile;
    public Entity m_owner;
    public float m_defaultAlpha;
    public float m_curHeight;
    public float m_attachOffset;
    public bool m_isInitialized;
    public CharacterAnimator m_characterAnimator;
    public DG.Tweening.Tween m_scaleTween;

    public bool EnableAdvanced
    {
        [Rva(0xb80970)] [Visual] get { return default; }
    }
    [Rva(0xb800b0)] [Visual] public void Reset(Entity owner) { }
    [Rva(0xb806c0)] [Visual] public void _InitIfNot() { }
    [Rva(0xb7fc80)] [Visual] public void OnUpdate() { }
    [Rva(0xb7fb10)] [Visual] public void MakeScaleTween(float scale, float duration) { }
    [Rva(0xb80220)] [Visual] public void _AttachToGround() { }
    [Rva(0xb7fc20)] [Visual] public void OnDestroy() { }
    [Rva(0xb80640)] [Visual] public void _FinishTweenIfNotNull() { }
    [Rva(0xb80900)] [Visual] public ShadowController() { }
}
