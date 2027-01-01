using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class PathUtil
{
    public static char[] InvalidPathChars;
    public static char DirectorySeparatorChar;
    public static char AltDirectorySeparatorChar;
    public static char VolumeSeparatorChar;
    public static string DirectorySeparatorStr;
    public static char[] PathSeparatorChars;
    public static bool dirEqualsVolume;

    [Rva(0x6a92470)] public static string ChangeExtension(string path, string extension) { throw new NoImpl(0x6a92470); }
    [Rva(0x6a92ac0)] public static string Combine(string path1, string path2) { if (path1 == null) throw new ArgumentNullException("path1"); if (path2 == null) throw new ArgumentNullException("path2"); if (path1.Length == 0) return path2; if (path2.Length == 0) return path1; if (path1.IndexOfAny(InvalidPathChars) != -1 || path2.IndexOfAny(InvalidPathChars) != -1) throw new ArgumentException("Illegal characters in path."); if (IsPathRooted(path2)) return path2; char e = path1[path1.Length - 1]; if (e != DirectorySeparatorChar && e != AltDirectorySeparatorChar && e != VolumeSeparatorChar) return path1 + DirectorySeparatorStr + path2; return path1 + path2; }
    [Rva(0x6a92eb0)] public static string GetDirectoryName(string path) { throw new NoImpl(0x6a92eb0); }
    [Rva(0x6a93230)] public static string GetExtension(string path) { throw new NoImpl(0x6a93230); }
    [Rva(0x6a934b0)] public static string GetFileName(string path) { throw new NoImpl(0x6a934b0); }
    [Rva(0x6a93360)] public static string GetFileNameWithoutExtension(string path) { throw new NoImpl(0x6a93360); }
    [Rva(0x6a935d0)] public static string GetFullPath(string path) { throw new NoImpl(0x6a935d0); }
    [Rva(0x6a93620)] public static string GetPathRoot(string path) { throw new NoImpl(0x6a93620); }
    [Rva(0x6a93ad0)] public static string GetTempFileName() { throw new NoImpl(0x6a93ad0); }
    [Rva(0x6a93b10)] public static string GetTempPath() { throw new NoImpl(0x6a93b10); }
    [Rva(0x6a93b50)] public static bool HasExtension(string path) { throw new NoImpl(0x6a93b50); }
    [Rva(0x6a93cf0)] public static bool IsPathRooted(string path) { if (path == null || path.Length == 0) return false; if (path.IndexOfAny(InvalidPathChars) != -1) throw new ArgumentException("Illegal characters in path."); char c = path[0]; return c == DirectorySeparatorChar || c == AltDirectorySeparatorChar || !dirEqualsVolume && path.Length > 1 && path[1] == VolumeSeparatorChar; }
    [Rva(0x6a92e10)] public static int FindExtensionDotIdx(string path) { throw new NoImpl(0x6a92e10); }
    [Rva(0x6a926b0)] public static string CleanPath(string s) { throw new NoImpl(0x6a926b0); }
    [Rva(0x6a93c70)] public static bool IsDsc(char c) { throw new NoImpl(0x6a93c70); }
    static PathUtil() { } // .cctor 0x6a93eb0: static data is imported from original memory
}
