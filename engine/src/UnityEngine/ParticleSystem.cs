using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class ParticleSystem : Component
{
    public float startDelay
    {
        [Rva(0x6f34230)] [Visual] get { return default; }
        [Rva(0x6f34a80)] [Visual] set { }
    }
    public bool loop
    {
        [Rva(0x6f33f50)] [Visual] get { return default; }
        [Rva(0x6f34720)] [Visual] set { }
    }
    public bool playOnAwake
    {
        [Rva(0x6f34030)] [Visual] get { return default; }
        [Rva(0x6f347e0)] [Visual] set { }
    }
    public float duration
    {
        [Rva(0x6f33d10)] [Visual] get { return default; }
    }
    public float playbackSpeed
    {
        [Rva(0x6f34080)] [Visual] get { return default; }
        [Rva(0x6f34840)] [Visual] set { }
    }
    public bool enableEmission
    {
        [Rva(0x6f33db0)] [Visual] get { return default; }
        [Rva(0x6f34660)] [Visual] set { }
    }
    public float emissionRate
    {
        [Rva(0x6f33d60)] [Visual] get { return default; }
        [Rva(0x6f34550)] [Visual] set { }
    }
    public float startSpeed
    {
        [Rva(0x6f34480)] [Visual] get { return default; }
        [Rva(0x6f34cb0)] [Visual] set { }
    }
    public float startSize
    {
        [Rva(0x6f34430)] [Visual] get { return default; }
        [Rva(0x6f34c50)] [Visual] set { }
    }
    public Color startColor
    {
        [Rva(0x6f341b0)] [Visual] get { return default; }
        [Rva(0x6f349a0)] [Visual] set { }
    }
    public float startRotation
    {
        [Rva(0x6f343e0)] [Visual] get { return default; }
        [Rva(0x6f34bf0)] [Visual] set { }
    }
    public Vector3 startRotation3D
    {
        [Rva(0x6f342d0)] [Visual] get { return default; }
        [Rva(0x6f34b40)] [Visual] set { }
    }
    public float startLifetime
    {
        [Rva(0x6f34280)] [Visual] get { return default; }
        [Rva(0x6f34ae0)] [Visual] set { }
    }
    public float gravityModifier
    {
        [Rva(0x6f33e00)] [Visual] get { return default; }
        [Rva(0x6f346c0)] [Visual] set { }
    }
    public int maxParticles
    {
        [Rva(0x6f33fa0)] [Visual] get { return default; }
        [Rva(0x6f34780)] [Visual] set { }
    }
    public ParticleSystemSimulationSpace simulationSpace
    {
        [Rva(0x6f34160)] [Visual] get { return default; }
        [Rva(0x6f34940)] [Visual] set { }
    }
    public ParticleSystemScalingMode scalingMode
    {
        [Rva(0x6f34110)] [Visual] get { return default; }
        [Rva(0x6f348e0)] [Visual] set { }
    }
    public bool automaticCullingEnabled
    {
        [Rva(0x6f33cd0)] [Visual] get { return default; }
    }
    public bool isPlaying
    {
        [Rva(0x6f33ed0)] [Visual] get { return default; }
    }
    public bool isEmitting
    {
        [Rva(0x6f33e50)] [Visual] get { return default; }
    }
    public bool isStopped
    {
        [Rva(0x6f33f10)] [Visual] get { return default; }
    }
    public bool isPaused
    {
        [Rva(0x6f33e90)] [Visual] get { return default; }
    }
    public int particleCount
    {
        [Rva(0x6f33ff0)] [Visual] get { return default; }
    }
    public float time
    {
        [Rva(0x6f344d0)] [Visual] get { return default; }
        [Rva(0x6f34d10)] [Visual] set { }
    }
    public uint randomSeed
    {
        [Rva(0x6f340d0)] [Visual] get { return default; }
        [Rva(0x6f348a0)] [Visual] set { }
    }
    public bool useAutoRandomSeed
    {
        [Rva(0x6f34510)] [Visual] get { return default; }
        [Rva(0x6f34d60)] [Visual] set { }
    }
    public bool proceduralSimulationSupported
    {
        [Rva(0x6f33cd0)] [Visual] get { return default; }
    }
    public MainModule main
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public EmissionModule emission
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public ShapeModule shape
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public VelocityOverLifetimeModule velocityOverLifetime
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public LimitVelocityOverLifetimeModule limitVelocityOverLifetime
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public InheritVelocityModule inheritVelocity
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public LifetimeByEmitterSpeedModule lifetimeByEmitterSpeed
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public ForceOverLifetimeModule forceOverLifetime
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public ColorOverLifetimeModule colorOverLifetime
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public ColorBySpeedModule colorBySpeed
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public SizeOverLifetimeModule sizeOverLifetime
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public SizeBySpeedModule sizeBySpeed
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public RotationOverLifetimeModule rotationOverLifetime
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public RotationBySpeedModule rotationBySpeed
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public ExternalForcesModule externalForces
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public NoiseModule noise
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public CollisionModule collision
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public TriggerModule trigger
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public SubEmittersModule subEmitters
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public TextureSheetAnimationModule textureSheetAnimation
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public LightsModule lights
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public TrailModule trails
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    public CustomDataModule customData
    {
        [Rva(0x15247d0)] [Visual] get { return default; }
    }
    [Rva(0x6f32430)] [Visual] public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color) { }
    [Rva(0x6f325e0)] [Visual] public void Emit(Particle particle) { }
    [Rva(0x6f32950)] [Visual] public float GetParticleCurrentSize(ref Particle particle) { return default; }
    [Rva(0x6f328f0)] [Visual] public Vector3 GetParticleCurrentSize3D(ref Particle particle) { return default; }
    [Rva(0x6f32830)] [Visual] public Color32 GetParticleCurrentColor(ref Particle particle) { return default; }
    [Rva(0x6f329a0)] [Visual] public int GetParticleMeshIndex(ref Particle particle) { return default; }
    [Rva(0x6f335f0)] [Visual] public void SetParticles(Particle[] particles, int size, int offset) { }
    [Rva(0x6f33590)] [Visual] public void SetParticles(Particle[] particles, int size) { }
    [Rva(0x6f333f0)] [Visual] public void SetParticles(Particle[] particles) { }
    [Rva(0x6f33380)] [Visual] public void SetParticlesWithNativeArray(nint particles, int particlesLength, int size, int offset) { }
    [Rva(0x6f33660)] [Visual] public void SetParticles(Unity.Collections.NativeArray<Particle> particles, int size, int offset) { }
    [Rva(0x6f334e0)] [Visual] public void SetParticles(Unity.Collections.NativeArray<Particle> particles, int size) { }
    [Rva(0x6f33440)] [Visual] public void SetParticles(Unity.Collections.NativeArray<Particle> particles) { }
    [Rva(0x6f32cc0)] [Visual] public int GetParticles(Particle[] particles, int size, int offset) { return default; }
    [Rva(0x6f32d30)] [Visual] public int GetParticles(Particle[] particles, int size) { return default; }
    [Rva(0x6f32a60)] [Visual] public int GetParticles(Particle[] particles) { return default; }
    [Rva(0x6f329f0)] [Visual] public int GetParticlesWithNativeArray(nint particles, int particlesLength, int size, int offset) { return default; }
    [Rva(0x6f32c00)] [Visual] public int GetParticles(Unity.Collections.NativeArray<Particle> particles, int size, int offset) { return default; }
    [Rva(0x6f32b50)] [Visual] public int GetParticles(Unity.Collections.NativeArray<Particle> particles, int size) { return default; }
    [Rva(0x6f32ab0)] [Visual] public int GetParticles(Unity.Collections.NativeArray<Particle> particles) { return default; }
    [Rva(0x6f33240)] [Visual] public void SetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex) { }
    [Rva(0x6f32690)] [Visual] public int GetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex) { return default; }
    [Rva(0x6f32de0)] [Visual] public PlaybackState GetPlaybackState() { return default; }
    [Rva(0x6f33770)] [Visual] public void SetPlaybackState(PlaybackState playbackState) { }
    [Rva(0x6f32e40)] [Visual] public void GetTrailDataInternal(ref Trails trailData) { }
    [Rva(0x6f32e90)] [Visual] public Trails GetTrails() { return default; }
    [Rva(0x6f32f20)] [Visual] public int GetTrails(ref Trails trailData) { return default; }
    [Rva(0x6f33810)] [Visual] public void SetTrails(Trails trailData) { }
    [Rva(0x6f33860)] [Visual] public void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep) { }
    [Rva(0x6f33980)] [Visual] public void Simulate(float t, bool withChildren, bool restart) { }
    [Rva(0x6f33920)] [Visual] public void Simulate(float t, bool withChildren) { }
    [Rva(0x6f338d0)] [Visual] public void Simulate(float t) { }
    [Rva(0x6f330c0)] [Visual] public void Play(bool withChildren) { }
    [Rva(0x6f33110)] [Visual] public void Play() { }
    [Rva(0x6f33070)] [Visual] public void Pause(bool withChildren) { }
    [Rva(0x6f33030)] [Visual] public void Pause() { }
    [Rva(0x6f33a80)] [Visual] public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior) { }
    [Rva(0x6f33a30)] [Visual] public void Stop(bool withChildren) { }
    [Rva(0x6f339f0)] [Visual] public void Stop() { }
    [Rva(0x6f32260)] [Visual] public void Clear(bool withChildren) { }
    [Rva(0x6f322b0)] [Visual] public void Clear() { }
    [Rva(0x6f32fa0)] [Visual] public bool IsAlive(bool withChildren) { return default; }
    [Rva(0x6f32ff0)] [Visual] public bool IsAlive() { return default; }
    [Rva(0x6f323f0)] [Visual] public void Emit(int count) { }
    [Rva(0x6f323f0)] [Visual] public void Emit_Internal(int count) { }
    [Rva(0x6f32630)] [Visual] public void Emit(EmitParams emitParams, int count) { }
    [Rva(0x6f32340)] [Visual] public void EmitOld_Internal(ref Particle particle) { }
    [Rva(0x6f33b80)] [Visual] public void TriggerSubEmitter(int subEmitterIndex) { }
    [Rva(0x6f33c20)] [Visual] public void TriggerSubEmitter(int subEmitterIndex, ref Particle particle) { }
    [Rva(0x6f33b30)] [Visual] public void TriggerSubEmitterForParticle(int subEmitterIndex, Particle particle) { }
    [Rva(0x6f33bd0)] [Visual] public void TriggerSubEmitter(int subEmitterIndex, List<Particle> particles) { }
    [Rva(0x6f33150)] [Visual] public static void ResetPreMappedBufferMemory() { }
    [Rva(0x6f33340)] [Visual] public static void SetMaximumPreMappedBufferCounts(int vertexBuffersCount, int indexBuffersCount) { }
    [Rva(0x6f321a0)] [Visual] public void AllocateAxisOfRotationAttribute() { }
    [Rva(0x6f32220)] [Visual] public void AllocateMeshIndexAttribute() { }
    [Rva(0x6f321e0)] [Visual] public void AllocateCustomDataAttribute(ParticleSystemCustomData stream) { }
    [Rva(0x6f326f0)] [Visual] public unsafe void* GetManagedJobData() { return default; }
    [Rva(0x6f32780)] [Visual] public Unity.Jobs.JobHandle GetManagedJobHandle() { return default; }
    [Rva(0x6f332f0)] [Visual] public void SetManagedJobHandle(Unity.Jobs.JobHandle handle) { }
    [Rva(0x6f331e0)] [Visual] public static unsafe Unity.Jobs.JobHandle ScheduleManagedJob(ref Unity.Jobs.LowLevel.Unsafe.JobsUtility.JobScheduleParameters parameters, void* additionalData) { return default; }
    [Rva(0x6f322f0)] [Visual] public static unsafe void CopyManagedJobData(void* systemPtr, out UnityEngine.ParticleSystemJobs.NativeParticleData particleData) { particleData = default; }
    [Rva(0x52c1c0)] [Visual] public ParticleSystem() { }

    public partial struct MainModule
    {
        public ParticleSystem m_ParticleSystem;

        public float duration
        {
            [Rva(0x6f2f5b0)] [Visual] get { return default; }
        }
        public bool loop
        {
            [Rva(0x6f2f630)] [Visual] get { return default; }
            [Rva(0x6f2fbb0)] [Visual] set { }
        }
        public bool prewarm
        {
            [Rva(0x6f2f6f0)] [Visual] get { return default; }
        }
        public float startDelayMultiplier
        {
            [Rva(0x6f2f8a0)] [Visual] get { return default; }
            [Rva(0x6f2fe00)] [Visual] set { }
        }
        public float startLifetimeMultiplier
        {
            [Rva(0x6f2f8e0)] [Visual] get { return default; }
            [Rva(0x6f2fe50)] [Visual] set { }
        }
        public float startSpeedMultiplier
        {
            [Rva(0x6f2fae0)] [Visual] get { return default; }
            [Rva(0x6f30030)] [Visual] set { }
        }
        public bool startSize3D
        {
            [Rva(0x6f2fa60)] [Visual] get { return default; }
        }
        public float startSizeMultiplier
        {
            [Rva(0x6f2faa0)] [Visual] get { return default; }
            [Rva(0x6f2ffe0)] [Visual] set { }
        }
        public bool startRotation3D
        {
            [Rva(0x6f2f920)] [Visual] get { return default; }
        }
        public float startRotationMultiplier
        {
            [Rva(0x6f2f960)] [Visual] get { return default; }
            [Rva(0x6f2fea0)] [Visual] set { }
        }
        public float startRotationXMultiplier
        {
            [Rva(0x6f2f9a0)] [Visual] get { return default; }
            [Rva(0x6f2fef0)] [Visual] set { }
        }
        public float startRotationYMultiplier
        {
            [Rva(0x6f2f9e0)] [Visual] get { return default; }
            [Rva(0x6f2ff40)] [Visual] set { }
        }
        public float startRotationZMultiplier
        {
            [Rva(0x6f2fa20)] [Visual] get { return default; }
            [Rva(0x6f2ff90)] [Visual] set { }
        }
        public MinMaxGradient startColor
        {
            [Rva(0x6f2f840)] [Visual] get { return default; }
            [Rva(0x6f2fdb0)] [Visual] set { }
        }
        public float gravityModifierMultiplier
        {
            [Rva(0x6f2f5f0)] [Visual] get { return default; }
            [Rva(0x6f2fb60)] [Visual] set { }
        }
        public ParticleSystemSimulationSpace simulationSpace
        {
            [Rva(0x6f2f770)] [Visual] get { return default; }
            [Rva(0x6f2fcd0)] [Visual] set { }
        }
        public Transform customSimulationSpace
        {
            [Rva(0x6f2f570)] [Visual] get { return default; }
        }
        public float simulationSpeed
        {
            [Rva(0x6f2f7b0)] [Visual] get { return default; }
            [Rva(0x6f2fd10)] [Visual] set { }
        }
        public bool useUnscaledTime
        {
            [Rva(0x6f2fb20)] [Visual] get { return default; }
            [Rva(0x6f30080)] [Visual] set { }
        }
        public ParticleSystemScalingMode scalingMode
        {
            [Rva(0x6f2f730)] [Visual] get { return default; }
            [Rva(0x6f2fc90)] [Visual] set { }
        }
        public bool playOnAwake
        {
            [Rva(0x6f2f6b0)] [Visual] get { return default; }
            [Rva(0x6f2fc40)] [Visual] set { }
        }
        public int maxParticles
        {
            [Rva(0x6f2f670)] [Visual] get { return default; }
            [Rva(0x6f2fc00)] [Visual] set { }
        }
        [Rva(0x877ac0)] [Visual] public MainModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct EmissionModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f2f280)] [Visual] get { return default; }
            [Rva(0x6f2f480)] [Visual] set { }
        }
        public MinMaxCurve rateOverTime
        {
            [Rva(0x6f2f430)] [Visual] get { return default; }
            [Rva(0x6f2f520)] [Visual] set { }
        }
        public float rateOverTimeMultiplier
        {
            [Rva(0x6f2f3a0)] [Visual] get { return default; }
        }
        public MinMaxCurve rateOverDistance
        {
            [Rva(0x6f2f350)] [Visual] get { return default; }
        }
        public float rateOverDistanceMultiplier
        {
            [Rva(0x6f2f2c0)] [Visual] get { return default; }
        }
        public int burstCount
        {
            [Rva(0x6f2f240)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public EmissionModule(ParticleSystem particleSystem) : this() { }
        [Rva(0x6f2f1f0)] [Visual] public void SetBurst(int index, Burst burst) { }
        [Rva(0x6f2f130)] [Visual] public Burst GetBurst(int index) { return default; }
    }

    public partial struct ShapeModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f351a0)] [Visual] get { return default; }
            [Rva(0x6f353e0)] [Visual] set { }
        }
        public ParticleSystemShapeType shapeType
        {
            [Rva(0x6f35360)] [Visual] get { return default; }
            [Rva(0x6f356a0)] [Visual] set { }
        }
        public bool alignToDirection
        {
            [Rva(0x6f35160)] [Visual] get { return default; }
        }
        public ParticleSystemMeshShapeType meshShapeType
        {
            [Rva(0x6f35430)] [Visual] set { }
        }
        public Mesh mesh
        {
            [Rva(0x6f35470)] [Visual] set { }
        }
        public MeshRenderer meshRenderer
        {
            [Rva(0x6f351e0)] [Visual] get { return default; }
        }
        public SkinnedMeshRenderer skinnedMeshRenderer
        {
            [Rva(0x6f353a0)] [Visual] get { return default; }
        }
        public Vector3 position
        {
            [Rva(0x6f35270)] [Visual] get { return default; }
            [Rva(0x6f35510)] [Visual] set { }
        }
        public Vector3 rotation
        {
            [Rva(0x6f355b0)] [Visual] set { }
        }
        public Vector3 scale
        {
            [Rva(0x6f35310)] [Visual] get { return default; }
            [Rva(0x6f35650)] [Visual] set { }
        }
        [Rva(0x877ac0)] [Visual] public ShapeModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct CollisionModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public CollisionModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct TriggerModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public TriggerModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct SubEmittersModule
    {
        public ParticleSystem m_ParticleSystem;

        public int subEmittersCount
        {
            [Rva(0x6f35820)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public SubEmittersModule(ParticleSystem particleSystem) : this() { }
        [Rva(0x6f357e0)] [Visual] public ParticleSystem GetSubEmitterSystem(int index) { return default; }
    }

    public partial struct TextureSheetAnimationModule
    {
        public ParticleSystem m_ParticleSystem;

        public float flipU
        {
            [Rva(0x6f35960)] [Visual] get { return default; }
        }
        public float flipV
        {
            [Rva(0x6f359f0)] [Visual] get { return default; }
        }
        public bool useRandomRow
        {
            [Rva(0x6f35d40)] [Visual] get { return default; }
        }
        public bool enabled
        {
            [Rva(0x6f35920)] [Visual] get { return default; }
        }
        public ParticleSystemAnimationMode mode
        {
            [Rva(0x6f35b20)] [Visual] get { return default; }
        }
        public int numTilesX
        {
            [Rva(0x6f35b60)] [Visual] get { return default; }
        }
        public int numTilesY
        {
            [Rva(0x6f35ba0)] [Visual] get { return default; }
        }
        public ParticleSystemAnimationType animation
        {
            [Rva(0x6f358a0)] [Visual] get { return default; }
        }
        public ParticleSystemAnimationRowMode rowMode
        {
            [Rva(0x6f35c20)] [Visual] get { return default; }
        }
        public MinMaxCurve frameOverTime
        {
            [Rva(0x6f35ad0)] [Visual] get { return default; }
        }
        public MinMaxCurve startFrame
        {
            [Rva(0x6f35cf0)] [Visual] get { return default; }
        }
        public int cycleCount
        {
            [Rva(0x6f358e0)] [Visual] get { return default; }
        }
        public int rowIndex
        {
            [Rva(0x6f35be0)] [Visual] get { return default; }
        }
        public UnityEngine.Rendering.UVChannelFlags uvChannelMask
        {
            [Rva(0x6f35d80)] [Visual] get { return default; }
            [Rva(0x6f35dc0)] [Visual] set { }
        }
        public int spriteCount
        {
            [Rva(0x6f35c60)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public TextureSheetAnimationModule(ParticleSystem particleSystem) : this() { }
        [Rva(0x6f35860)] [Visual] public Sprite GetSprite(int index) { return default; }
    }

    public partial struct Particle
    {
        public Vector3 m_Position;
        public Vector3 m_Velocity;
        public Vector3 m_AnimatedVelocity;
        public Vector3 m_InitialVelocity;
        public Vector3 m_AxisOfRotation;
        public Vector3 m_Rotation;
        public Vector3 m_AngularVelocity;
        public Vector3 m_StartSize;
        public Color32 m_StartColor;
        public uint m_RandomSeed;
        public uint m_ParentRandomSeed;
        public float m_Lifetime;
        public float m_StartLifetime;
        public int m_MeshIndex;
        public float m_EmitAccumulator0;
        public float m_EmitAccumulator1;
        public uint m_Flags;

        public float lifetime
        {
            [Rva(0x642cb50)] [Visual] set { }
        }
        public Vector3 position
        {
            [Rva(0x6e75950)] [Visual] get { return default; }
            [Rva(0x75f420)] [Visual] set { }
        }
        public Vector3 velocity
        {
            [Rva(0x6e75930)] [Visual] get { return default; }
            [Rva(0x75f430)] [Visual] set { }
        }
        public Vector3 animatedVelocity
        {
            [Rva(0x6f34ef0)] [Visual] get { return default; }
        }
        public float remainingLifetime
        {
            [Rva(0x6f34f40)] [Visual] get { return default; }
            [Rva(0x642cb50)] [Visual] set { }
        }
        public float startLifetime
        {
            [Rva(0x6f34fb0)] [Visual] get { return default; }
            [Rva(0x179d7d0)] [Visual] set { }
        }
        public Color32 startColor
        {
            [Rva(0x6f34fa0)] [Visual] get { return default; }
            [Rva(0x2baecf0)] [Visual] set { }
        }
        public uint randomSeed
        {
            [Rva(0x6f34f30)] [Visual] get { return default; }
            [Rva(0x4441070)] [Visual] set { }
        }
        public Vector3 axisOfRotation
        {
            [Rva(0x6f34f10)] [Visual] get { return default; }
        }
        public float startSize
        {
            [Rva(0x6f35040)] [Visual] set { }
        }
        public float rotation
        {
            [Rva(0x6f34f90)] [Visual] get { return default; }
        }
        public Vector3 rotation3D
        {
            [Rva(0x6f34f50)] [Visual] get { return default; }
            [Rva(0x6f35000)] [Visual] set { }
        }
        public Vector3 angularVelocity3D
        {
            [Rva(0x6f34fc0)] [Visual] set { }
        }
        [Rva(0x6f34ea0)] [Visual] public float GetCurrentSize(ParticleSystem system) { return default; }
        [Rva(0x6f34e10)] [Visual] public Vector3 GetCurrentSize3D(ParticleSystem system) { return default; }
        [Rva(0x6f34db0)] [Visual] public Color32 GetCurrentColor(ParticleSystem system) { return default; }
    }

    public partial struct Burst
    {
        public float m_Time;
        public MinMaxCurve m_Count;
        public int m_RepeatCount;
        public float m_RepeatInterval;
        public float m_InvProbability;

        public MinMaxCurve count
        {
            [Rva(0x6f2ee40)] [Visual] get { return default; }
            [Rva(0x6f2ee60)] [Visual] set { }
        }
    }

    public partial struct MinMaxCurve
    {
        public ParticleSystemCurveMode m_Mode;
        public float m_CurveMultiplier;
        public AnimationCurve m_CurveMin;
        public AnimationCurve m_CurveMax;
        public float m_ConstantMin;
        public float m_ConstantMax;

        public ParticleSystemCurveMode mode
        {
            [Rva(0x6e752e0)] [Visual] get { return default; }
        }
        public float curveMultiplier
        {
            [Rva(0x6e8a3c0)] [Visual] get { return default; }
            [Rva(0xcd0e70)] [Visual] set { }
        }
        public float constantMax
        {
            [Rva(0x6f2e140)] [Visual] get { return default; }
            [Rva(0x76b7b0)] [Visual] set { }
        }
        public float constantMin
        {
            [Rva(0x6e75910)] [Visual] get { return default; }
            [Rva(0x76b7a0)] [Visual] set { }
        }
        public float constant
        {
            [Rva(0x6f2e140)] [Visual] get { return default; }
            [Rva(0x76b7b0)] [Visual] set { }
        }
        [Rva(0x6f301f0)] [Visual] public MinMaxCurve(float constant) : this() { }
        [Rva(0x6f300d0)] [Visual] public float Evaluate(float time, float lerpFactor) { return default; }
        [Rva(0x6f30240)] [Visual] public static implicit operator MinMaxCurve(float constant) { return default; }
    }

    public partial struct MinMaxGradient
    {
        public ParticleSystemGradientMode m_Mode;
        public Gradient m_GradientMin;
        public Gradient m_GradientMax;
        public Color m_ColorMin;
        public Color m_ColorMax;

        public Color color
        {
            [Rva(0x6f09690)] [Visual] get { return default; }
        }
        [Rva(0x6f30520)] [Visual] public MinMaxGradient(Color color) : this() { }
        [Rva(0x6f302d0)] [Visual] public Color Evaluate(float time, float lerpFactor) { return default; }
        [Rva(0x6f30580)] [Visual] public static implicit operator MinMaxGradient(Color color) { return default; }
    }

    public partial struct EmitParams
    {
        public Particle m_Particle;
        public bool m_PositionSet;
        public bool m_VelocitySet;
        public bool m_AxisOfRotationSet;
        public bool m_RotationSet;
        public bool m_AngularVelocitySet;
        public bool m_StartSizeSet;
        public bool m_StartColorSet;
        public bool m_RandomSeedSet;
        public bool m_StartLifetimeSet;
        public bool m_MeshIndexSet;
        public bool m_ApplyShapeToPosition;

    }

    public partial struct PlaybackState
    {
        public float m_AccumulatedDt;
        public float m_StartDelay;
        public float m_PlaybackTime;
        public int m_RingBufferIndex;
        public Emission m_Emission;
        public Initial m_Initial;
        public Shape m_Shape;
        public Force m_Force;
        public Collision m_Collision;
        public Noise m_Noise;
        public Lights m_Lights;
        public Trail m_Trail;


        public partial struct Seed
        {
            public uint x;
            public uint y;
            public uint z;
            public uint w;

        }

        public partial struct Seed4
        {
            public Seed x;
            public Seed y;
            public Seed z;
            public Seed w;

        }

        public partial struct Emission
        {
            public float m_ParticleSpacing;
            public float m_ToEmitAccumulator;
            public Seed m_Random;

        }

        public partial struct Initial
        {
            public Seed4 m_Random;

        }

        public partial struct Shape
        {
            public Seed4 m_Random;
            public float m_RadiusTimer;
            public float m_RadiusTimerPrev;
            public float m_ArcTimer;
            public float m_ArcTimerPrev;
            public float m_MeshSpawnTimer;
            public float m_MeshSpawnTimerPrev;
            public int m_OrderedMeshVertexIndex;

        }

        public partial struct Force
        {
            public Seed4 m_Random;

        }

        public partial struct Collision
        {
            public Seed4 m_Random;

        }

        public partial struct Noise
        {
            public float m_ScrollOffset;

        }

        public partial struct Lights
        {
            public Seed m_Random;
            public float m_ParticleEmissionCounter;

        }

        public partial struct Trail
        {
            public float m_Timer;

        }
    }

    public partial struct Trails
    {
        public List<Vector4> positions;
        public List<int> frontPositions;
        public List<int> backPositions;
        public List<int> positionCounts;
        public int maxTrailCount;
        public int maxPositionsPerTrailCount;

        [Rva(0x6f36320)] [Visual] public void Allocate() { }
    }

    public partial struct VelocityOverLifetimeModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public VelocityOverLifetimeModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct LimitVelocityOverLifetimeModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public LimitVelocityOverLifetimeModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct InheritVelocityModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public InheritVelocityModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct LifetimeByEmitterSpeedModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public LifetimeByEmitterSpeedModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct ForceOverLifetimeModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public ForceOverLifetimeModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct ColorOverLifetimeModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f2f020)] [Visual] get { return default; }
        }
        public MinMaxGradient color
        {
            [Rva(0x6f2efc0)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public ColorOverLifetimeModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct ColorBySpeedModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f2ef30)] [Visual] get { return default; }
        }
        public MinMaxGradient color
        {
            [Rva(0x6f2eed0)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public ColorBySpeedModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct SizeOverLifetimeModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f35760)] [Visual] get { return default; }
        }
        public bool separateAxes
        {
            [Rva(0x6f357a0)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public SizeOverLifetimeModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct SizeBySpeedModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f356e0)] [Visual] get { return default; }
        }
        public bool separateAxes
        {
            [Rva(0x6f35720)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public SizeBySpeedModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct RotationOverLifetimeModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f350e0)] [Visual] get { return default; }
        }
        public bool separateAxes
        {
            [Rva(0x6f35120)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public RotationOverLifetimeModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct RotationBySpeedModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f35060)] [Visual] get { return default; }
        }
        public bool separateAxes
        {
            [Rva(0x6f350a0)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public RotationBySpeedModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct ExternalForcesModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public ExternalForcesModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct NoiseModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public NoiseModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct LightsModule
    {
        public ParticleSystem m_ParticleSystem;

        [Rva(0x877ac0)] [Visual] public LightsModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct TrailModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f35f60)] [Visual] get { return default; }
        }
        public ParticleSystemTrailMode mode
        {
            [Rva(0x6f360c0)] [Visual] get { return default; }
        }
        public float ratio
        {
            [Rva(0x6f36100)] [Visual] get { return default; }
        }
        public MinMaxCurve lifetime
        {
            [Rva(0x6f36030)] [Visual] get { return default; }
        }
        public float minVertexDistance
        {
            [Rva(0x6f36080)] [Visual] get { return default; }
        }
        public ParticleSystemTrailTextureMode textureMode
        {
            [Rva(0x6f36200)] [Visual] get { return default; }
        }
        public bool worldSpace
        {
            [Rva(0x6f362e0)] [Visual] get { return default; }
        }
        public bool sizeAffectsWidth
        {
            [Rva(0x6f361c0)] [Visual] get { return default; }
        }
        public bool sizeAffectsLifetime
        {
            [Rva(0x6f36180)] [Visual] get { return default; }
        }
        public bool inheritParticleColor
        {
            [Rva(0x6f35fa0)] [Visual] get { return default; }
        }
        public MinMaxGradient colorOverLifetime
        {
            [Rva(0x6f35e50)] [Visual] get { return default; }
        }
        public MinMaxCurve widthOverTrail
        {
            [Rva(0x6f36290)] [Visual] get { return default; }
        }
        public MinMaxGradient colorOverTrail
        {
            [Rva(0x6f35f00)] [Visual] get { return default; }
        }
        public int ribbonCount
        {
            [Rva(0x6f36140)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public TrailModule(ParticleSystem particleSystem) : this() { }
    }

    public partial struct CustomDataModule
    {
        public ParticleSystem m_ParticleSystem;

        public bool enabled
        {
            [Rva(0x6f2f0a0)] [Visual] get { return default; }
        }
        [Rva(0x877ac0)] [Visual] public CustomDataModule(ParticleSystem particleSystem) : this() { }
        [Rva(0x6f2f060)] [Visual] public ParticleSystemCustomDataMode GetMode(ParticleSystemCustomData stream) { return default; }
    }
}
