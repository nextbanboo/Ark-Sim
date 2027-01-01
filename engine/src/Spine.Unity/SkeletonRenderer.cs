using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class SkeletonRenderer : MonoBehaviour, ISkeletonComponent, IHasSkeletonDataAsset
{
    public Vector3? fixedBoundsCenter;
    public bool reverseMesh;
    public bool skipUnityLateUpdateForBatchedMesh;
    public SkeletonDataAsset skeletonDataAsset;
    public string initialSkinName;
    public bool initialFlipX;
    public bool initialFlipY;
    public UpdateMode updateMode;
    public UpdateMode updateWhenInvisible;
    public string[] separatorSlotNames;
    public List<Slot> separatorSlots;
    public float zSpacing;
    public bool useClipping;
    public bool immutableTriangles;
    public bool pmaVertexColors;
    public bool clearStateOnDisable;
    public bool tintBlack;
    public bool singleSubmesh;
    public bool fixDrawOrder;
    public bool addNormals;
    public bool calculateTangents;
    public SpriteMaskInteraction maskInteraction;
    public SpriteMaskInteractionMaterials maskMaterials;
    public static int STENCIL_COMP_PARAM_ID;
    public const UnityEngine.Rendering.CompareFunction STENCIL_COMP_MASKINTERACTION_NONE = (UnityEngine.Rendering.CompareFunction)(8);
    public const UnityEngine.Rendering.CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_INSIDE = (UnityEngine.Rendering.CompareFunction)(4);
    public const UnityEngine.Rendering.CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_OUTSIDE = (UnityEngine.Rendering.CompareFunction)(5);
    public bool disableRenderingOnOverride;
    public InstructionDelegate generateMeshOverride;
    public MeshGeneratorDelegate OnPostProcessVertices;
    public Dictionary<Material, Material> customMaterialOverride;
    public Dictionary<Slot, Material> customSlotMaterials;
    public SkeletonRendererInstruction currentInstructions;
    public MeshGenerator meshGenerator;
    public MeshRendererBuffers rendererBuffers;
    public MeshRenderer meshRenderer;
    public MeshFilter meshFilter;
    public bool valid;
    public Skeleton skeleton;
    public SkeletonRendererDelegate OnRebuild;
    public SkeletonRendererDelegate OnMeshAndMaterialsUpdated;
    public MaterialPropertyBlock reusedPropertyBlock;
    public static int SUBMESH_DUMMY_PARAM_ID;
    public InstructionDelegate GenerateMeshOverride;

    public bool ReverseMesh
    {
        [Rva(0x726c30)] get { return reverseMesh; }
        [Rva(0xb02540)] set { throw new NoImpl(0xb02540); }
    }
    public UpdateMode UpdateMode
    {
        [Rva(0x1818f90)] get { return updateMode; }
        [Rva(0x2ba7cf0)] set { throw new NoImpl(0x2ba7cf0); }
    }
    public Dictionary<Material, Material> CustomMaterialOverride
    {
        [Rva(0x155be60)] get { return customMaterialOverride; }
    }
    public Dictionary<Slot, Material> CustomSlotMaterials
    {
        [Rva(0x53c990)] get { return customSlotMaterials; }
    }
    public Skeleton Skeleton
    {
        [Rva(0x6474b80)] get { Initialize(false, false); return skeleton; }
    }
    public SkeletonDataAsset SkeletonDataAsset
    {
        [Rva(0x522390)] get { return skeletonDataAsset; }
    }
    [Rva(0x6473d60)] public void TORAPPU_cacheFixedBoundsCenter(bool isInit) { throw new NoImpl(0x6473d60); }
    public static T NewSpineGameObject<T>(SkeletonDataAsset skeletonDataAsset, bool quiet) where T : SkeletonRenderer { throw new NoImpl(0x0); }
    public static T AddSpineComponent<T>(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet) where T : SkeletonRenderer { throw new NoImpl(0x0); }
    [Rva(0x6473d10)] public void SetMeshSettings(MeshGenerator.Settings settings) { throw new NoImpl(0x6473d10); }
    [Rva(0x6472140)] public virtual void Awake() { Initialize(false, false); updateMode = updateWhenInvisible; }
    [Rva(0x6473940)] public void OnDisable() { if (clearStateOnDisable && valid) ClearState(); }
    [Rva(0x6473910)] public void OnDestroy() { throw new NoImpl(0x6473910); }
    [Rva(0x64725d0)] public virtual void ClearState() { throw new NoImpl(0x64725d0); }
    [Rva(0x6472690)] public void EnsureMeshGeneratorCapacity(int minimumVertexCount) { throw new NoImpl(0x6472690); }
    [Rva(0x6472dd0)] public virtual void Initialize(bool overwrite, bool quiet) {
        if (valid && !overwrite) return; skeleton = null; valid = false; if (skeletonDataAsset == null) return; var data = skeletonDataAsset.GetSkeletonData(false); if (data == null) return;
        valid = true; meshFilter = GetComponent<MeshFilter>(); meshRenderer = GetComponent<MeshRenderer>(); skeleton = new Skeleton(data) { scaleX = initialFlipX ? -1f : 1f, scaleY = initialFlipY ? -1f : 1f };
        if (!string.IsNullOrEmpty(initialSkinName) && !string.Equals(initialSkinName, "default", StringComparison.Ordinal)) skeleton.SetSkin(initialSkinName);
        LateUpdate(); OnRebuild?.Invoke(this);
    }
    [Rva(0x6473180)] public virtual void LateUpdate() { /* mesh generation: visual */ }
    [Rva(0x6472190)] public bool BeginMeshUpdate(out MeshRendererBuffers.SmartMesh smartMesh, out bool updateTriangles) { throw new NoImpl(0x6472190); }
    [Rva(0x6472510)] public void BuildMeshBuffers(bool updateTriangles) { throw new NoImpl(0x6472510); }
    [Rva(0x6474120)] public void UploadMesh(MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles) { throw new NoImpl(0x6474120); }
    [Rva(0xb02510)] public void SetBatchedMeshUpdateEnabled(bool enabled) { throw new NoImpl(0xb02510); }
    [Rva(0x64738c0)] public void OnBecameVisible() { throw new NoImpl(0x64738c0); }
    [Rva(0x64738b0)] public void OnBecameInvisible() { throw new NoImpl(0x64738b0); }
    [Rva(0x6473ee0)] public bool Torappu_GetEnable() { return meshRenderer != null && meshRenderer.enabled; }
    [Rva(0x6474030)] public void Torappu_OnBecameVisible() { var old=updateMode;updateMode=(UpdateMode)3;if((int)old!=3)LateUpdate();if(meshRenderer==null)DLog.LogError(string.Format("[Torappu_OnBecameVisible] meshRenderer is null, name: {0}",name));else meshRenderer.enabled=true; }
    [Rva(0x6473f70)] public void Torappu_OnBecameInvisible() { if(meshRenderer==null){DLog.LogError(string.Format("[Torappu_OnBecameInvisible] meshRenderer is null, name: {0}",name));return;}meshRenderer.enabled=false;updateMode=(UpdateMode)2; }
    [Rva(0x6472ac0)] public void FindAndApplySeparatorSlots(string startsWith, bool clearExistingSeparators, bool updateStringArray) { throw new NoImpl(0x6472ac0); }
    [Rva(0x64726d0)] public void FindAndApplySeparatorSlots(Func<string, bool> slotNamePredicate, bool clearExistingSeparators, bool updateStringArray) { throw new NoImpl(0x64726d0); }
    [Rva(0x6473990)] public void ReapplySeparatorSlotNames() { throw new NoImpl(0x6473990); }
    [Rva(0x6471eb0)] public void AssignSpriteMaskMaterials() { throw new NoImpl(0x6471eb0); }
    [Rva(0x6472d70)] public bool InitSpriteMaskMaterialsInsideMask() { throw new NoImpl(0x6472d70); }
    [Rva(0x6472da0)] public bool InitSpriteMaskMaterialsOutsideMask() { throw new NoImpl(0x6472da0); }
    [Rva(0x6472bd0)] public bool InitSpriteMaskMaterialsForMaskType(UnityEngine.Rendering.CompareFunction maskFunction, ref Material[] materialsToFill) { throw new NoImpl(0x6472bd0); }
    [Rva(0x6473ab0)] public void SetMaterialSettingsToFixDrawOrder() { throw new NoImpl(0x6473ab0); }
    [Rva(0x64744e0)] public SkeletonRenderer() { throw new NoImpl(0x64744e0); }
    static SkeletonRenderer() { } // .cctor 0x6474460: static data is imported from original memory

    public partial class SpriteMaskInteractionMaterials
    {
        public Material[] materialsMaskDisabled;
        public Material[] materialsInsideMask;
        public Material[] materialsOutsideMask;

        public bool AnyMaterialCreated
        {
            [Rva(0x648c430)] get { throw new NoImpl(0x648c430); }
        }
        [Rva(0x648c3a0)] public SpriteMaskInteractionMaterials() { throw new NoImpl(0x648c3a0); }
    }

    public delegate void InstructionDelegate(SkeletonRendererInstruction instruction);

    public delegate void SkeletonRendererDelegate(SkeletonRenderer skeletonRenderer);
}
