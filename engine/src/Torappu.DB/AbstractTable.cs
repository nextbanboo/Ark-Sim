using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public abstract partial class AbstractTable : ScriptableObject, ITableDataType
{
    public TableConfig _devConfig;
    public TableConfig _prodConfig;
    public RequireConfig _requireConfig;
    public bool _enableAsyncLoad;
    public List<string> _samplePaths;
    public bool disableSampleData;
    public ExtensionOnlyInterface m_extensionInterface;

    public TextAsset[] _dragSamplesHere
    {
        [Rva(0x3f05860)] get { throw new NoImpl(0x3f05860); }
        [Rva(0x3f05a40)] set { throw new NoImpl(0x3f05a40); }
    }
    public abstract bool inited { get; }
    public bool isProdMode
    {
        [Rva(0x3f05930)] get { throw new NoImpl(0x3f05930); }
    }
    public RequireConfig requireConfig
    {
        [Rva(0x3f059b0)] get { throw new NoImpl(0x3f059b0); }
    }
    public bool enableAsyncLoad
    {
        [Rva(0x3f058d0)] get { throw new NoImpl(0x3f058d0); }
    }
    [Rva(0x3f05470)] public bool RemoveSamples() { throw new NoImpl(0x3f05470); }
    [Rva(0x3f04fa0)] public ExtensionOnlyInterface EditorInterface() { throw new NoImpl(0x3f04fa0); }
    [Rva(0x3f05160)] public TableConfig GetConfig() { throw new NoImpl(0x3f05160); }
    public abstract bool Init(System.IO.Stream stream, IConverter converter);
    public abstract bool Init(TextAsset rawData, IConverter converter);
    public abstract IAsyncLoadRequest InitAsync(IConverter converter);
    public abstract bool Validate();
    public abstract string SerializeToString(bool intended);
    public abstract string GetDebugString();
    public static WaitForAsyncTask<DeserializeResult<ResType>> CreateDeserializeTask<ResType>(TextAsset rawData, IConverter converter) { throw new NoImpl(0x0); }
    public abstract Type GetDataType();
    [Rva(0x3f05230)] public RuntimeAsset LoadMainAsset() { throw new NoImpl(0x3f05230); }
    [Rva(0x3f05550)] public bool TryLoadToCheckMainAsset(out string mainAssetPath) { throw new NoImpl(0x3f05550); }
    [Rva(0x3f05000)] public void EditorSetRequireConfig(RequireConfig config) { throw new NoImpl(0x3f05000); }
    [Rva(0x3f05400)] public void MarkMainAssetInvalid() { throw new NoImpl(0x3f05400); }
    [Rva(0x3f056d0)] public string _GenerateRuntimeResPath() { throw new NoImpl(0x3f056d0); }
    [Rva(0x3f05800)] public AbstractTable() { throw new NoImpl(0x3f05800); }

    public partial struct DeserializeResult<ResType>
    {
        public ResType data;

    }

    public partial struct AsyncLoadResult
    {
        public static AsyncLoadResult EMPTY;
        public Exception exception;
        public object data;

        static AsyncLoadResult() { } // .cctor 0x527f60: static data is imported from original memory
    }

    public partial interface IAsyncLoadRequest
    {
        object Deserialize(ConverterInput input);
        bool Finish(AsyncLoadResult result);
        string GetName();
    }

    public partial struct RequireConfig
    {
        public bool hotupdate;
        public bool login;
        public bool bypass;

        [Rva(0x3f15c50)] public bool ShouldLoad(bool isHotUpdateScene) { throw new NoImpl(0x3f15c50); }
    }

    public partial class RuntimeAsset : IDisposable
    {
        public bool fromResource { get; set; }
        public TextAsset asset { get; set; }
        [Rva(0x3f15d00)] public RuntimeAsset(TextAsset pAsset, bool pFromResource) { throw new NoImpl(0x3f15d00); }
        [Rva(0x3f15c70)] public void Dispose() { throw new NoImpl(0x3f15c70); }
        protected RuntimeAsset() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class ExtensionOnlyInterface
    {
        public AbstractTable m_clsoure;

        [Rva(0x8e5e30)] public TableConfig GetDevConfig() { return m_clsoure._devConfig; }
        [Rva(0x596fb0)] public ExtensionOnlyInterface(AbstractTable closure) { throw new NoImpl(0x596fb0); }
        protected ExtensionOnlyInterface() { } // Placeholder: for subclasses and for loading snapshots
    }
}
