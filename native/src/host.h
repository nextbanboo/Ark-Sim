#pragma once
#include <functional>
#include <string>
#include <vector>
#include <windows.h>
extern std::string gameData, dataDir, cacheDir; // 游戏目录（只读）、给引擎看的目录、缓存
extern int frameNo; extern HMODULE UP;
void* hookAddr(void* target, void* mine, const char* what); void hookInto(void** slot, void* target, void* mine, const char* what); // 后一个：启用之前就填好 *slot
void* hookM(const char* k, const char* m, int argc, void* mine, const char* sig = nullptr); // 返回原函数
void skip(const char* k, const char* m, int argc = -1, const char* sig = nullptr);          // 整个函数不执行
void skipAll(const char* k, std::initializer_list<const char*> names);                      // 同上，同名的几个都算
void step(const char* name, std::function<bool()> f);                                        // 返回 true 进入下一步，false 下一帧再来
void jump(const char* name);                                                                 // 在步骤里调用：下一步改去这一步
void quit(int code); void here(int max = 24); std::string where(void* a);
void census();                                                                              // 场景里都有些什么（调试）
void keepAssets(); void cleanUp(bool on);                                                                        // 要不要真的做全盘清理（卸没用的资源、回收内存）
void coverStart(); std::vector<uint32_t> coverStop();                                         // 这段时间用到了原版的哪些函数
void talkHook(); void talkEnd();                                                             // 战斗里的对话：弹出来就当玩家马上点完了
void gcNow();                                                                               // 马上做一次垃圾回收（测试用）
size_t memoryMB();                                                                          // 进程占了多少内存
void lessContacts();                                                                        // 2D 物理少配无用的对
void effectsReset();                                                                        // 每帧开头：特效照常做
void skipVisual();                                                                          // 只管画面和界面的脚本不跑
extern bool inBattle;                                                                        // 正在打（精简模式下跳过引擎的异步任务队列）
void loopTrim(); void loopLoad();                                                                   // 主循环只留打仗要用的 / 加载要用的
void profStart(const char* path); void profStop();                                            // 采样看时间花在哪
void plan();                                                                                 // 登记步骤
