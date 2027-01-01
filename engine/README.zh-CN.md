# C# 战斗核心

[English](README.md)

照原版的类和函数一对一翻的。每个函数上的 `[Rva(0x…)]` 是它在原版 `GameAssembly.dll` 里的地址。没翻的是 `throw new NoImpl(0x地址)`，走到就报错，不会悄悄算出一个差不多的数。标了 `[Visual]` 的是画面、声音、界面，方法体留空。

```
dotnet build engine/tools/Check -c Release
```

## 逐函数核对

先把 `native/` 装好（见上一级 README），录一份样本，再核对：

```
python engine/tools/sample.py native/examples/0-8.json s.bin --only 6b5e90,6b5ed0,6b6080
dotnet run --project engine/tools/Check -c Release -- s.bin --jobs 1 --show 5
```

- 样本是原版引擎里真实调用前后的内存。核对工具把调用前的装进 C# 的类，跑翻好的函数，再和调用后的逐字段比。
- 每录一次大约停 0.3 秒到 0.5 秒，一次别挑太多。`need.tsv` 是函数清单，`--lane`、`--batch`、`--only` 用来挑。起始内存一份约 90 MB。
- 反作弊保护的字段录的时候就跳过，占的字节写成 0。
- 结果里“等别的函数”是走到了没翻的函数：多数是 `notes/protected.tsv` 里的保管函数，或者 Unity 自己的函数。不算错。

| 文件 | 是什么 |
|---|---|
| `src/` | 核心源码 |
| `tools/Check/` | 核对工具 |
| `tools/sample.py` | 录样本 |
| `need.tsv` | 函数清单：分组、批次、文件、函数、地址、行数、哪些干员用到 |
| `classes.txt` | 录样本时要整个记下来的类 |
| `notes/protected.tsv` | 碰到反作弊保护字段、只留签名的函数 |
