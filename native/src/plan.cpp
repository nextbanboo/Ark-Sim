#include "il2.h"
#include "host.h"
#include "battle.h"
#include "rec.h"
#include "play.h"
#include "jobs.h"
#include <cstdlib>
#include <cstring>
#include <psapi.h>
using namespace il2;
static O loader; static bool go; static int wait; static DWORD began; static void (*oLoaderStart)(O, M);
static void myLoaderStart(O self, M m) { if (go) { oLoaderStart(self, m); return; } loader = keep(self); log("战斗加载场景就绪"); }
static void myGlobalAwake(O self, M) { K k = class_get_parent(object_get_class(self)); field_static_set_value(fld(k, "s_instance"), self); log("全局对象登记"); }
static std::string gd(const char* s) { return dataDir + "/" + s; }
static void scene(int i) { inv(mth(cls("UnityEngine.SceneManagement.SceneManager"), "LoadScene", 1, "Int32"), nullptr, {&i}); }
size_t memoryMB() { PROCESS_MEMORY_COUNTERS_EX m{}; K32GetProcessMemoryInfo(GetCurrentProcess(), (PROCESS_MEMORY_COUNTERS*)&m, sizeof m); return m.PagefileUsage >> 20; }
static O myStreaming(M) { return str(gd("StreamingAssets")); }
static O myPersistent(M) { return str(gd("PersistentData")); }
static bool (*oLoadStep)(O, M); static bool myLoadStep(O it, M m) { static size_t at = field_get_offset(fld(object_get_class(it), "<>1__state")); int was = *(int*)((char*)it + at); bool r = oLoadStep(it, m); int now = *(int*)((char*)it + at); static int last = -99; if (now != last || was != now) log("  加载步骤 %d → %d %d", was, now, r); last = now; return r; }
void plan() {
  openJobs();
  { const char* n = "UnityEngine.Application::set_targetFrameRate(System.Int32)"; add_internal_call(n, (void*)+[](int) {}); } // No frame rate limit, run as fast as possible
  hookM("UnityEngine.Application", "get_streamingAssetsPath", 0, (void*)&myStreaming); hookM("UnityEngine.Application", "get_persistentDataPath", 0, (void*)&myPersistent);
  hookM("Torappu.GlobalInitializerAndUpdater", "Awake", 0, (void*)&myGlobalAwake);
  hookM("Torappu.SharedFormatUtil", "SharedFormatRichTextFromData", 1, (void*)+[](O text, M) { return text; }); // Colour tags of popup text, no need to handle
  talkHook(); if (getenv("ARK_RND")) { extern void rndProbe(); rndProbe(); } skip("Torappu.StoryDB", "CheckStoryWithoutConsiderTrigger", 2); // All stories count as seen
  skip("Torappu.GlobalInitializerAndUpdater", "Update", 0); skip("System.GC", "Collect", 0); skip("Torappu.GlobalInitializerAndUpdater", "ForceUnloadAllEvenUsedAndReloadRuntimeModules", 0); skip("Torappu.UI.RuntimeAtlasManager", "LateUpdate", 0);
  if (!getenv("ARK_FULL")) skipVisual();
  if (!getenv("ARK_UNLOAD")) keepAssets();
  if (getenv("ARK_LOADDBG")) { K n; void* i = nullptr; while ((n = class_get_nested_types(cls("Torappu.Battle.BattleLoader"), &i))) if (!strncmp(class_get_name(n), "<_DoLoad>", 9)) oLoadStep = (bool (*)(O, M))hookAddr(addr(mth(n, "MoveNext", 0)), (void*)&myLoadStep, "加载步骤"); }
  oLoaderStart = (void (*)(O, M))hookM("Torappu.Battle.BattleLoader", "Start", 0, (void*)&myLoaderStart);
  step("路径", [] {
    float d = 1.0f / 30; inv(mth(cls("UnityEngine.Time"), "set_captureDeltaTime", 1), nullptr, {&d}); // Each render frame counts as 1/30 second, so waits while loading are fast-forwarded too
    sset("Torappu.RuntimePaths", "s_streamingAssetsPath", str(gd("StreamingAssets"))); sset("Torappu.RuntimePaths", "s_persistentDataPath", str(gd("PersistentData"))); sset("Torappu.RuntimePaths", "s_persistentRootPath", str(gd("PersistentData")));
    { auto set = (void (*)(int, int))resolve_icall("UnityEngine.Application::SetStackTraceLogType(UnityEngine.LogType,UnityEngine.StackTraceLogType)"); if (!set) fail("没有 SetStackTraceLogType"); for (int k : {0, 1, 2, 3}) set(k, 0); } // Normal log lines carry no stack trace (very slow); exceptions still do
    return true; });
  step("载入战斗加载场景", [] { scene(4); return true; });
  step("等场景", [] { return loader != nullptr; });
  step("资源系统", [] {
    O opt = singleton("Torappu.Resource.ResourceOptions"); log("资源模式 %d 前缀 %s", unbox<int>(call(opt, "get_mode")), text(call(opt, "get_abPath")).c_str());
    bool f = false; scall("Torappu.Resource.HotUpdateMgr", "Init", {&f}); scall("Torappu.Resource.ResourceManagerEntry", "SetImplementation"); scall("Torappu.Resource.ResourceManager", "InitIfNot");
    O m = singleton("Torappu.Resource.AB.ABResourceManager"); log("资源管理器 inited=%d manifest=%s", unbox<bool>(call(m, "get_inited")), show(call(m, "get_resManifest")).c_str());
    return true; });
  step("配置", [] { log("DynamicConfig %d", unbox<bool>(call(singleton("Torappu.Config.DynamicConfig"), "Load"))); try { scall("Torappu.I18N.StringMap", "LoadStringMap"); } catch (std::exception& e) { log("StringMap %.300s", e.what()); } return true; });
  step("数据表", [] {
    static const char* t[] = {"Torappu.CharacterDB","Torappu.CharMetaDB","Torappu.CharMasterDB","Torappu.CharPatchDB","Torappu.FavorDB","Torappu.BattleUniEquipDB","Torappu.SkillDB","Torappu.RangeDB","Torappu.SkinDB","Torappu.EnemyDB","Torappu.EnemyHandBookDB","Torappu.TokenDB","Torappu.UniEquipDB","Torappu.Battle.BattleMiscDB","Torappu.Battle.LevelScriptDB","Torappu.StageDB","Torappu.CharWordDB","Torappu.Audio.Middleware.Data.TorappuAudioDB","Torappu.Battle.BuffDB","Torappu.Battle.BuffTemplateDB","Torappu.Battle.EPBreakBuffDB","Torappu.GameDataConstsDB","Torappu.InitTextDB","Torappu.MainTextDB","Torappu.DisplayMetaDB"};
    for (const char* n : t) { DWORD a = GetTickCount(); try { bool ok = unbox<bool>(scall("Torappu.DB.DBLoader", "LoadTable", {singleton(n)})); log("  %s %s %lums", n, ok ? "好" : "失败", GetTickCount() - a); } catch (std::exception& e) { log("  %s 异常 %.300s", n, e.what()); } }
    return true; });
  // One process can play many battles in a row. They come from the interface (ARK_SERVE), a task list (ARK_LIST, "task file<Tab>output file" per line) or a single task (ARK_JOB / ARK_OUT)
  step("布阵", [] { if (!nextJob()) quit(0); uint32_t zero = 0; sset("Torappu.Battle.BObject", "s_globalCounter", &zero); static size_t base = 0; static bool cleaned = true; size_t now = memoryMB(); if (cleaned) base = now; cleaned = now > base + 400; cleanUp(cleaned); if (cleaned) log("内存 %zu MB，比上次清理后多了 %zu MB，这次加载时清理没用的资源", now, now - base); if (getenv("ARK_MEM")) log("内存 %zu MB", now); began = GetTickCount(); return true; });
  step("加载战斗", [] { go = true; oLoaderStart(loader, nullptr); go = false; return true; });
  step("战斗", [] { talkEnd(); if (recording ? recordDone() : playDone()) { report(""); return true; } if (!(recording || playBegan()) && GetTickCount() - began > 90000) { report("战斗没有加载起来"); return true; } return false; });
  // Go back to the empty scene first, wait until everything from the last battle is destroyed, then enter the battle loading scene
  step("下一局", [] { loopLoad(); float one = 1; inv(mth(cls("UnityEngine.Time"), "set_timeScale", 1), nullptr, {&one}); loader = nullptr; scene(0); wait = frameNo + 3; return true; }); // Some stages stop time for a story when they end; without restoring it the next battle would load forever
  step("清场", [] { if (frameNo < wait) return false; scene(4); return true; });
  step("等下一局", [] { if (!loader) return false; jump("布阵"); return true; });
}
