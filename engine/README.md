# C# battle core

[中文](README.zh-CN.md)

Translated one to one from the original classes and functions. The `[Rva(0x…)]` on each function is its address in the original `GameAssembly.dll`. Anything not translated yet is `throw new NoImpl(0xaddress)`: reaching it raises an error instead of quietly producing an approximate number. `[Visual]` marks graphics, sound and UI, whose bodies are left empty.

```
dotnet build engine/tools/Check -c Release
```

## Checking function by function

Set up `native/` first (see the top-level README), record a sample, then check it:

```
python engine/tools/sample.py native/examples/0-8.json s.bin --only 6b5e90,6b5ed0,6b6080
dotnet run --project engine/tools/Check -c Release -- s.bin --jobs 1 --show 5
```

- A sample is the memory before and after real calls inside the original engine. The checker loads the "before" state into the C# classes, runs the translated function, and compares every field with the "after" state.
- Each capture pauses the engine for roughly 0.3 to 0.5 seconds, so do not pick too many at once. `need.tsv` is the function list; choose with `--lane`, `--batch` or `--only`. The initial memory takes about 90 MB per file.
- Fields protected by the anti-cheat are skipped while recording, and their bytes are written as 0.
- "等别的函数" (waiting for another function) means the call reached something not translated: usually a function in `notes/protected.tsv`, or one of Unity's own. It is not a mismatch.

| File | What it is |
|---|---|
| `src/` | Core source |
| `tools/Check/` | The checker |
| `tools/sample.py` | Records samples |
| `need.tsv` | Function list. Columns: lane, batch, file, function, address, line count, operators that use it |
| `classes.txt` | Classes captured in full while recording |
| `notes/protected.tsv` | Functions that touch anti-cheat protected fields; signatures only. Columns: lane, address, file, function |
