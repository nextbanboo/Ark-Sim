using System;

/// <summary>Language of messages: English, or Chinese when the environment variable ARKSIM_LANG starts with zh</summary>
public static class Lang { public static readonly bool En = Environment.GetEnvironmentVariable("ARKSIM_LANG")?.StartsWith("zh", StringComparison.OrdinalIgnoreCase) != true; public static string T(string en, string zh) => En ? en : zh; }
