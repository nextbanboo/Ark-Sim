using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleFactory : MonoBehaviour
{
    public PreviewCursor _walkCursor;
    public PreviewCursor _flyCursor;
    public Transform _enemyFolder;
    public Transform _characterFolder;
    public Transform _miscFolder;
    public Transform _projectileFolder;
    public Transform _effectFolder;
    public Transform _mapWidgetFolder;
    public Transform _cameraFolder;
    public const string CAMERA_WITH_POSTPROCESS = "CameraController";
    public const string CAMERA_WITHOUT_POSTPROCESS = "LegacyCameraController";
    public const string CAMERA_PREFAB_WITH_POSTPROCESS = "Camera";
    public const string TIMELINE_CONTROLLER_PATH = "AVG/Timeline/Prefab/PlayableDirector.prefab";

    public Transform projectileFolder
    {
        [Rva(0x9690e0)] get { return _projectileFolder; }
    }
    public Transform effectFolder
    {
        [Rva(0x968fe0)] get { return _effectFolder; }
    }
    public Transform characterFolder
    {
        [Rva(0x968f80)] get { return _characterFolder; }
    }
    public Transform mapWidgetFolder
    {
        [Rva(0x969040)] get { throw new NoImpl(0x969040); }
    }
    [Rva(0x9676e0)] public CameraController CreateCamera(bool needPostprocess) { throw new NoImpl(0x9676e0); }
    [Rva(0x967520)] public Camera CreateCameraWithoutController(Transform controllerOffset) { throw new NoImpl(0x967520); }
    [Rva(0x968150)] public PreviewCursor CreatePreviewCursor(MotionMode motionMode) { var obj=Torappu.ObjectPool.PoolManager.Allocate<PreviewCursor>(motionMode==0?_walkCursor:_flyCursor,Vector3.zero,Quaternion.identity);if(obj==null)return null;obj.transform.parentInternal=_miscFolder;obj.transform.localScale=Vector3.one;return obj; }
    [Rva(0x968930)] public Torappu.Battle.Timeline.TimelineController CreateTimeline() { throw new NoImpl(0x968930); }
    [Rva(0x967ca0)] public Enemy CreateEnemy(string enemyKey) { var obj=Torappu.ObjectPool.PoolManager.Allocate<Enemy>(ResourceRouter.GetEnemyPath(enemyKey));if(obj==null)return null;obj.transform.parentInternal=_enemyFolder;obj.transform.localScale=Vector3.one;return obj; }
    [Rva(0x9678c0)] public Character CreateCharacter(BattleCharacterData data) { var obj=Torappu.ObjectPool.PoolManager.Allocate<Character>(ResourceRouter.GetCharacterPath(data.GetPrefabKey()));if(obj==null)return null;obj.transform.parentInternal=_characterFolder;obj.transform.localScale=Vector3.one;return obj; }
    [Rva(0x968aa0)] public Character CreateToken(BattleCharacterData data) { var obj=Torappu.ObjectPool.PoolManager.Allocate<Character>(ResourceRouter.GetTokenPath(data.GetPrefabKey()));if(obj==null)return null;obj.transform.parentInternal=_characterFolder;obj.transform.localScale=Vector3.one;return obj; }
    [Rva(0x968c40)] public bool TouchCharacter(BattleCharacterData data, Action<Character> cb) { throw new NoImpl(0x968c40); }
    [Rva(0x968db0)] public bool TouchToken(BattleCharacterData data, Action<Character> cb) { throw new NoImpl(0x968db0); }
    [Rva(0x968380)] public Projectile CreateProjectile(string projectileKey) { var obj=Torappu.ObjectPool.PoolManager.Allocate<Projectile>(ResourceRouter.GetProjectilePath(projectileKey));if(obj==null)return null;obj.transform.parentInternal=_projectileFolder;obj.transform.localScale=Vector3.one;return obj; }
    [Rva(0x968510)] public BasicSkill CreateSkill(string skillKey) { var obj=Torappu.ObjectPool.PoolManager.Allocate<BasicSkill>(ResourceRouter.GetSkillPath(skillKey));return obj==null?null:obj; }
    [Rva(0x968600)] public UnitAnimator CreateSkin(SkinType skinType, string skinId, string charId, string tmpId) { if(string.IsNullOrEmpty(tmpId))tmpId=charId;var obj=Torappu.ObjectPool.PoolManager.Allocate<UnitAnimator>(ResourceRouter.GetSkinPath(skinType,skinId,tmpId));return obj==null?null:obj; }
    [Rva(0x967b50)] public Torappu.Battle.Effects.Effect CreateEffect(string effectKey) { var obj=Torappu.ObjectPool.PoolManager.Allocate<Effects.Effect>(ResourceRouter.GetEffectPath(effectKey));if(obj==null)return null;obj.effectKey=effectKey;obj.transform.parentInternal=_effectFolder;return obj; }
    [Rva(0x967460)] public Torappu.Battle.Effects.CameraEffect CreateCameraEffect(string effectKey) { throw new NoImpl(0x967460); }
    [Rva(0x967e30)] public GlobalBuff CreateGlobalBuff(string globalBuffKey) { throw new NoImpl(0x967e30); }
    [Rva(0x968020)] public GlobalEnvSystem CreateGlobalEnvSystem(string envSystemKey) { throw new NoImpl(0x968020); }
    [Rva(0x968730)] public Tile CreateTile(string tileKey, Transform container) { throw new NoImpl(0x968730); }
    [Rva(0x967260)] public BlockedEdge CreateBlockedEdge(string edgeKey, Transform container) { throw new NoImpl(0x967260); }
    [Rva(0x967a60)] public Ability CreateDynamicAbility(string abilityKey) { var ability = Torappu.ObjectPool.PoolManager.Allocate<Ability>(ResourceRouter.GetDynamicAbilityPath(abilityKey)); return ability == null ? null : ability; }
    [Rva(0x967030)] public Ability AttachEquipIfNot(string equipResKey, Transform parent, string equipKey, out string equipOriginName) { { equipOriginName = string.Empty; var old = parent.Find(equipKey); if (old != null) return old.GetComponent<Ability>(); var a = Torappu.ObjectPool.PoolManager.Allocate<Ability>(ResourceRouter.GetEquipPath(equipResKey)); if (a == null) return null; a.transform.parent = parent; Misc.Reset(a.transform); equipOriginName = a.name; a.name = equipKey; return a; } }
    [Rva(0x968f20)] public BattleFactory() { throw new NoImpl(0x968f20); }
}
