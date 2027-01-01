using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MapGraphic : MonoBehaviour
{
    public const string KEY_CAMERA_FOCUS = "camera_focus";
    public const string KEY_CAMERA_OFFSET = "camera_offset";
    public MapSettings _mapSettings;
    public LightmapSettings _lightmapSettings;
    public EffectSettings _effectSettings;
    public TileGraphic[] _graphics;
    public Transform _background;
    public bool m_isCameraConfigInited;
    public CameraConfig m_cameraConfig;

    public MapSettings mapSettings
    {
        [Rva(0x8ed820)] get { return _mapSettings; }
    }
    public LightmapSettings lightmapSettings
    {
        [Rva(0x8ed7c0)] get { return _lightmapSettings; }
    }
    public EffectSettings effectSettings
    {
        [Rva(0x8ed700)] get { return _effectSettings; }
    }
    public TileGraphic[] graphics
    {
        [Rva(0x8ed760)] get { return _graphics; }
    }
    public Transform backgroundTransform
    {
        [Rva(0x8ed6a0)] get { return _background; }
    }
    [Rva(0x8ed1c0)] public CameraConfig GetCameraConfig() { throw new NoImpl(0x8ed1c0); }
    [Rva(0x8ecac0)] public bool AttachToMap(bool skipDisableGraphReplace) { throw new NoImpl(0x8ecac0); }
    [Rva(0x8ed420)] public float GetTileHeight(TileData.HeightType heightType) { if((int)heightType==0)return 0f;if((int)heightType!=1)throw new InvalidOperationException();return _mapSettings.highlandHeight; }
    [Rva(0x8ed340)] public Vector3 GetCameraView() { throw new NoImpl(0x8ed340); }
    [Rva(0x8ed500)] public MapGraphic() { throw new NoImpl(0x8ed500); }

    public partial class MapSettings
    {
        public CameraViewLevel cameraView;
        public float highlandHeight;
        public float layerHeight;
        public string theme;

        [Rva(0x8edcc0)] public MapSettings() { throw new NoImpl(0x8edcc0); }
    }

    public partial class LightmapSettings
    {
        public bool repackLightmap;
        public bool bakeLightmapInXYPlane;
        public string skyBoxKey;
        public float indirectResolution;
        public float lightmapResolution;
        public float ambientIntensity;
        public float reflectionIntensity;
        public float indirectIntensity;
        public float albedoBoost;
        public bool compressLightmaps;
        public bool ambientOcclusionEnabled;
        public float aoMaxDistance;
        public float aoIndirectContribution;
        public float aoDirectContribution;
        public bool finalGatherEnabled;
        public int finalGatherRayCount;

        [Rva(0x8ec240)] public LightmapSettings() { throw new NoImpl(0x8ec240); }
    }

    public partial class EffectSettings
    {
        public string cameraEffect;
        public MapEffectData[] mapEffects;

        [Rva(0x523c50)] public MapEffectData[] GetMapEffects() { return mapEffects; }
        [Rva(0x52acc0)] public EffectSettings() { }
    }

    public partial struct CameraConfig
    {
        public Transform focus;
        public Vector3 cameraOffset;

    }
}
