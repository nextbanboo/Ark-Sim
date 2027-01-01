// 战斗里弹出来的对话。原版：暂停战斗，等玩家一句句点完再继续，期间一帧都不走。
// 这里没有界面，也没有人点：脚本里会影响战斗的命令照样依次执行（有选项就选第一个），在弹出的同一帧末尾结束。不处理的话，关卡会一直等下去。
#include "il2.h"
#include "host.h"
#include <set>
using namespace il2;
static bool talking;
static void (*oTalk)(O, int, M); static void myTalk(O, int, M) { talking = true; } // 原版在这里切到对话界面
void talkHook() { oTalk = (void (*)(O, int, M))hookM("Torappu.Battle.UI.UIController", "SwitchToDialogState", 1, (void*)&myTalk); }
void talkEnd() { // 每帧末尾（协程都跑完以后）调用
  if (!talking) return; talking = false;
  static const std::set<std::string> show = {"header", "camerafocusto", "camerascale", "resetcamera", "shake", "timescale", "emoji", "playanim", "createeffect", "finisheffect"}; // 只管画面的
  O dc = call(singleton("Torappu.Battle.BattleController"), "get_dialogController"), tree = call(dc, "get_storyTree"), known = at<O>(tree, "m_executors"); static M next = mth(cls("Torappu.Battle.Dialog.BattleStoryTree"), "TryGetNext", 4); int from = -1, pick = -1, ran = 0, n = 0;
  for (; n < 5000; n++) { O c = nullptr; int to = from; if (!unbox<bool>(inv(next, tree, {&from, &to, &c, &pick})) || !c) break; from = to; O name = at<O>(c, "command"); std::string s = name ? text(name) : ""; for (char& ch : s) ch = (char)tolower(ch); if (s == "end") break; pick = s == "decision" ? 0 : -1; if (s.empty() || show.count(s) || !unbox<bool>(call(known, "ContainsKey", {name}))) continue; log("对话命令 %s", s.c_str()); call(tree, "ExcuteCommand", {c}); ran++; }
  log("[帧 %d] 对话 %s：%d 条命令，执行了 %d 条", frameNo, text(at<O>(dc, "m_currentSignal")).c_str(), n, ran); call(dc, "StopCurrentDialog");
}
