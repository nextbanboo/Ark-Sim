using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class FileUtil
{
    public static string[] SIZE_SUFFIXS;
    public const string DEFAULT_PRETTY_SIZE_FORMAT_STR = "F2";
    public const int IO_RETRY_COUNT = 3;
    public static string s_dataPathCache;
    public const string RAW_RES_ROOT_DIR = "Assets/Torappu/RawAssets";
    public static int MaxShortPathLength;

    [Rva(0x6a76ea0)] public static string _GetAppDataPath() { throw new NoImpl(0x6a76ea0); }
    [Rva(0x6a75b80)] public static string FullPathToAssetPath(string path) { throw new NoImpl(0x6a75b80); }
    [Rva(0x6a74e20)] public static string AssetPathToFullPath(string path) { throw new NoImpl(0x6a74e20); }
    [Rva(0x6a74eb0)] public static string AssetPathToRuntimeResourcePath(string path, string fileExt) { throw new NoImpl(0x6a74eb0); }
    [Rva(0x6a76900)] public static string StripExtension(string path) { throw new NoImpl(0x6a76900); }
    [Rva(0x6a76980)] public static string StripPathPrefix(string path, string prefix) { throw new NoImpl(0x6a76980); }
    [Rva(0x6a76630)] public static string ReplaceExtension(string path, string newExt) { throw new NoImpl(0x6a76630); }
    [Rva(0x6a767d0)] public static string ReplacePrefixWithExtension(string path, string prefix) { throw new NoImpl(0x6a767d0); }
    [Rva(0x6a76700)] public static string ReplacePrefixButKeepExtension(string path, string prefix) { throw new NoImpl(0x6a76700); }
    [Rva(0x6a760b0)] public static string OverwritePathPrefix(string path, string oldPrefix, string newPrefix) { throw new NoImpl(0x6a760b0); }
    [Rva(0x6a75500)] public static void CreateFolderOrCleanupIfExists(string folderPath) { throw new NoImpl(0x6a75500); }
    [Rva(0x6a75460)] public static bool CreateFolderIfNotExists(string folderPath) { throw new NoImpl(0x6a75460); }
    [Rva(0x6a75b10)] public static string FixPathForLong(string path) { throw new NoImpl(0x6a75b10); }
    [Rva(0x6a752d0)] public static string Combine(string path1, string path2) { string p = PathUtil.Combine(path1, path2); if (PathUtil.IsPathRooted(p) && p.Length > MaxShortPathLength) throw new NoImpl(0x6a752d0); return p.Replace('\\', '/').TrimEnd('/'); }
    [Rva(0x6a75100)] public static string Combine(string path1, string path2, string path3) { throw new NoImpl(0x6a75100); }
    [Rva(0x6a75000)] public static bool CheckPathEqual(string path1, string path2) { throw new NoImpl(0x6a75000); }
    [Rva(0x6a76bb0)] public static string Trim(string path) { throw new NoImpl(0x6a76bb0); }
    [Rva(0x6a75960)] public static void DeleteIfExists(string path) { throw new NoImpl(0x6a75960); }
    [Rva(0x6a75790)] public static void DeleteDirectoryIfExists(string directory) { throw new NoImpl(0x6a75790); }
    [Rva(0x6a75ac0)] public static void DeleteWithMeta(string path) { throw new NoImpl(0x6a75ac0); }
    [Rva(0x6a758f0)] public static void DeleteFolderWithMeta(string path, bool recursive) { throw new NoImpl(0x6a758f0); }
    [Rva(0x6a75fd0)] public static void MoveWithMeta(string originPath, string newPath) { throw new NoImpl(0x6a75fd0); }
    [Rva(0x6a75e60)] public static void MoveAdvanced(string sourceFileName, string destFileName, bool overwrite) { throw new NoImpl(0x6a75e60); }
    [Rva(0x6a75d60)] public static string GetPrettySizeString(long size) { throw new NoImpl(0x6a75d60); }
    [Rva(0x6a75de0)] public static string GetPrettySizeString(long size, string formatStr) { throw new NoImpl(0x6a75de0); }
    [Rva(0x6a75d00)] public static string GetPrettySizeStringUpToMB(long size, string formatStr) { throw new NoImpl(0x6a75d00); }
    [Rva(0x6a75c90)] public static string GetPrettySizeStringUpToMB(long size) { throw new NoImpl(0x6a75c90); }
    [Rva(0x6a76f80)] public static string _GetPrettySizeString(long size, string formatStr, int untilSuffixIndex) { throw new NoImpl(0x6a76f80); }
    [Rva(0x6a76510)] public static string ReadFileContentOrNull(string path) { throw new NoImpl(0x6a76510); }
    [Rva(0x6a76a10)] public static void TranverseDirectory(string path, Action<string> onFile, Func<string, bool> onDir) { throw new NoImpl(0x6a76a10); }
    [Rva(0x6a76d50)] public static void WriteToFile(string content, string path, bool useRetry) { throw new NoImpl(0x6a76d50); }
    [Rva(0x6a77190)] public static void _WriteToFileAction(string content, string path) { throw new NoImpl(0x6a77190); }
    [Rva(0x6a76880)] public static void RetryIO(Action opt) { throw new NoImpl(0x6a76880); }
    public static T RetryIOResult<T>(Func<T> opt) { throw new NoImpl(0x0); }
    [Rva(0x6a76c00)] public static void WriteBytesToFile(byte[] bytes, string path, bool useRetry) { throw new NoImpl(0x6a76c00); }
    [Rva(0x6a770e0)] public static void _WriteBytesOpt(byte[] bytes, string path) { throw new NoImpl(0x6a770e0); }
    [Rva(0x6a75c10)] public static long GetFileInfoLength(string fullPath) { throw new NoImpl(0x6a75c10); }
    [Rva(0x6a76260)] public static Exception ReadAllBytes(string path, bool isStreaming, out byte[] bytes, out bool fileExists) { throw new NoImpl(0x6a76260); }
    [Rva(0x6a76210)] public static string PersistentFileStorageRoot() { throw new NoImpl(0x6a76210); }
    [Rva(0x6a76320)] public static void ReadAllTextFromStreamingFileSync(string streamingFilePath, StreamingResult result) { throw new NoImpl(0x6a76320); }
    [Rva(0x6a76480)] public static IEnumerator ReadAllTextFromStreamingFile(string streamingFilePath, StreamingResult result) { throw new NoImpl(0x6a76480); }
    static FileUtil() { } // .cctor 0x6a77400: static data is imported from original memory

    public partial class StreamingResult
    {
        public long respCode { get; set; }
        public byte[] bytes { get; set; }
        public string text { get; set; }
        public bool isError { get; set; }
        public string errorInfo { get; set; }
        [Rva(0x6a89f00)] public bool FileNotExists() { throw new NoImpl(0x6a89f00); }
        [Rva(0x6a89f20)] public void MarkAsError(long responseCode, string error) { throw new NoImpl(0x6a89f20); }
        [Rva(0x6a89fc0)] public void MarkAsSucceed(UnityEngine.Networking.DownloadHandler downloadHandler) { throw new NoImpl(0x6a89fc0); }
        [Rva(0x6a89f90)] public void MarkAsSucceed(string text) { throw new NoImpl(0x6a89f90); }
        [Rva(0x6a89eb0)] public void Clear() { throw new NoImpl(0x6a89eb0); }
        [Rva(0x52acc0)] public StreamingResult() { }
    }
}
