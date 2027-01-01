// Dialogue that pops up in battle. The original pauses the battle until the player clicks through every line; no frame passes meanwhile.
// There is no UI and nobody to click here: script commands that affect the battle still run in order (choices take the first option), and it ends at the end of the frame it appeared in. Without this the stage would wait forever.
#include "il2.h"
#include "host.h"
#include <set>
using namespace il2;
static bool talking;
static void (*oTalk)(O, int, M); static void myTalk(O, int, M) { talking = true; } // The original switches to the dialogue UI here
void talkHook() { oTalk = (void (*)(O, int, M))hookM("Torappu.Battle.UI.UIController", "SwitchToDialogState", 1, (void*)&myTalk); }
void talkEnd() { // Called at the end of each frame, after all coroutines have run
  if (!talking) return; talking = false;
  static const std::set<std::string> show = {"header", "camerafocusto", "camerascale", "resetcamera", "shake", "timescale", "emoji", "playanim", "createeffect", "finisheffect"}; // Visual only
  O dc = call(singleton("Torappu.Battle.BattleController"), "get_dialogController"), tree = call(dc, "get_storyTree"), known = at<O>(tree, "m_executors"); static M next = mth(cls("Torappu.Battle.Dialog.BattleStoryTree"), "TryGetNext", 4); int from = -1, pick = -1, ran = 0, n = 0;
  for (; n < 5000; n++) { O c = nullptr; int to = from; if (!unbox<bool>(inv(next, tree, {&from, &to, &c, &pick})) || !c) break; from = to; O name = at<O>(c, "command"); std::string s = name ? text(name) : ""; for (char& ch : s) ch = (char)tolower(ch); if (s == "end") break; pick = s == "decision" ? 0 : -1; if (s.empty() || show.count(s) || !unbox<bool>(call(known, "ContainsKey", {name}))) continue; log("dialogue command %s", s.c_str()); call(tree, "ExcuteCommand", {c}); ran++; }
  log("[frame %d] dialogue %s: %d commands, %d executed", frameNo, text(at<O>(dc, "m_currentSignal")).c_str(), n, ran); call(dc, "StopCurrentDialog");
}
