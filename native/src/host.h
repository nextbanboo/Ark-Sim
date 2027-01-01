#pragma once
#include <functional>
#include <string>
#include <vector>
#include <windows.h>
extern std::string gameData, dataDir, cacheDir; // The game folder (read-only), the folder shown to the engine, and the cache
extern int frameNo; extern HMODULE UP;
void* hookAddr(void* target, void* mine, const char* what); void hookInto(void** slot, void* target, void* mine, const char* what); // The second one fills *slot before enabling
void* hookM(const char* k, const char* m, int argc, void* mine, const char* sig = nullptr); // Returns the original function
void skip(const char* k, const char* m, int argc = -1, const char* sig = nullptr);          // The whole function is not executed
void skipAll(const char* k, std::initializer_list<const char*> names);                      // Same as above, for every overload with that name
void step(const char* name, std::function<bool()> f);                                        // Return true to go to the next step, false to be called again next frame
void jump(const char* name);                                                                 // Called inside a step: go to this step next
void quit(int code); void here(int max = 24); std::string where(void* a);
void census();                                                                              // What is in the scene (debug)
void keepAssets(); void cleanUp(bool on);                                                                        // Whether to do a real full cleanup (unload unused assets, collect memory)
void coverStart(); std::vector<uint32_t> coverStop();                                         // Which original functions were used in this period
void talkHook(); void talkEnd();                                                             // Dialogue in battle: treated as clicked through the moment it appears
void gcNow();                                                                               // Run a garbage collection now (for testing)
size_t memoryMB();                                                                          // Memory used by the process
void lessContacts();                                                                        // Avoid pointless pairs in 2D physics
void effectsReset();                                                                        // Start of each frame: effects run as usual
void skipVisual();                                                                          // Scripts that only handle graphics and UI do not run
extern bool inBattle;                                                                        // In battle (when trimmed, the engine's async task queue is skipped)
void loopTrim(); void loopLoad();                                                                   // Keep only what battle / loading needs in the main loop
void profStart(const char* path); void profStop();                                            // Sample where the time goes
void plan();                                                                                 // Register steps
