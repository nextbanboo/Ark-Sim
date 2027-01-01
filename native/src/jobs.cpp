// 局从哪来、结果交到哪。
// 对外接口（ARK_SERVE）：标准输入一行一个 JSON 请求，标准输出一行一个 JSON 结果。
//   {"op":"run", 方案}                      打一局（op 可以不写）
//   {"op":"batch", 公共部分, "plans":[…]}   打一批；开头相同的部分只打一次，结果的先后和提交的先后不一定相同，按 id 对应
//   {"op":"operators|enemies|stages|contracts|level|table"}   查资料，见 query.cpp
//   {"op":"quit"}
#include "il2.h"
#include "host.h"
#include "battle.h"
#include "jobs.h"
#include "play.h"
#include "query.h"
#include "rec.h"
#include "state.h"
#include <algorithm>
#include <cstring>
#include <deque>
#include <fstream>
#include <set>
using J = nlohmann::json; using il2::log;
bool recording; static bool serve; static HANDLE out; static std::deque<std::pair<std::string, std::string>> files; static J now, extra; static std::string engineLog;
static std::string env(const char* n) { const char* v = getenv(n); return v ? v : ""; }

// ---------- 不随读档倒退的内存 ----------
struct Plan { size_t at, size; int same; };               // same：和下一个方案有几步开头相同；-1 = 只有关卡和编队相同，-2 = 都不同
struct Kept {
  char in[1 << 16]; size_t inAt, inEnd; char* line; size_t lineCap; // 标准输入
  size_t logAt;                                                     // 引擎日志看到哪了
  Plan plan[200000]; int plans, cur; char* text; size_t textAt, textCap; bool waiting; // 正在打的一批；waiting：已经收下、还没开始
  size_t loaded; int seed; bool drew; int forkStep[128];                                 // 场上这一局的关卡和编队；每一档存在做完第几步之后
};
static Kept* Q; constexpr size_t BIG = 256 << 20; // 一行请求、一批方案最多这么大
static bool readLine(std::string& s) { // 自己读标准输入：std::cin 的缓冲会被读档倒回去
  size_t n = 0; for (;;) { if (Q->inAt == Q->inEnd) { DWORD got = 0; if (!ReadFile(GetStdHandle(STD_INPUT_HANDLE), Q->in, sizeof Q->in, &got, nullptr) || !got) { if (!n) return false; break; } Q->inAt = 0; Q->inEnd = got; } char c = Q->in[Q->inAt++]; if (c == '\n') break; if (n >= BIG - 1) continue; if (n >= Q->lineCap) stateGrow(Q->line, Q->lineCap, n + 1); Q->line[n++] = c; }
  while (n && (Q->line[n - 1] == '\r' || Q->line[n - 1] == ' ')) n--; s.assign(Q->line, n); return true;
}
static void say(const J& j) { std::string s = j.dump(-1, ' ', false, J::error_handler_t::replace) + "\n"; DWORD n; if (serve) WriteFile(out, s.data(), (DWORD)s.size(), &n, nullptr); else if (const char* p = getenv("ARK_RESULT")) std::ofstream(p, std::ios::app | std::ios::binary) << s; }
static J idOf(const J& j) { return j.is_object() && j.contains("id") ? j["id"] : J(); }
void grabOutput() { serve = true; DuplicateHandle(GetCurrentProcess(), GetStdHandle(STD_OUTPUT_HANDLE), GetCurrentProcess(), &out, 0, FALSE, DUPLICATE_SAME_ACCESS); SetStdHandle(STD_OUTPUT_HANDLE, CreateFileA("NUL", GENERIC_WRITE, FILE_SHARE_WRITE, nullptr, OPEN_EXISTING, 0, nullptr)); }
void openJobs() {
  Q = (Kept*)stateKeep(sizeof(Kept)); Q->line = stateReserve(BIG); Q->text = stateReserve(BIG); Q->cur = -1; engineLog = env("ARK_ENGINELOG"); if (engineLog.empty()) engineLog = "unity.log"; if (serve) return;
  if (env("ARK_LIST").empty()) files.push_back({env("ARK_JOB"), env("ARK_OUT")}); // 不用接口时：ARK_LIST 每行"任务文件<Tab>输出文件"，或者单个任务 ARK_JOB / ARK_OUT。有输出文件就逐帧记录
  else { std::ifstream f(env("ARK_LIST")); std::string s; while (std::getline(f, s)) { while (!s.empty() && s.back() == '\r') s.pop_back(); if (s.empty()) continue; size_t t = s.find('\t'); files.push_back({s.substr(0, t), t == std::string::npos ? "" : s.substr(t + 1)}); } }
  recording = !files.empty() && !files[0].second.empty();
}

// ---------- 引擎日志里新出现的异常：有异常的局可能不可信，要告诉使用者 ----------
static J troubles() {
  J r = J::array(); std::ifstream f(engineLog, std::ios::binary); f.seekg(0, std::ios::end); size_t n = (size_t)f.tellg(); if (!f || n <= Q->logAt) return r; std::string s(n - Q->logAt, 0); f.seekg(Q->logAt); f.read(&s[0], s.size()); Q->logAt = n; std::string last;
  for (size_t p = 0; p < s.size() && r.size() < 8;) { size_t e = std::min(s.find('\n', p), s.size()); std::string l = s.substr(p, e - p); p = e + 1; while (!l.empty() && l.back() == '\r') l.pop_back(); size_t x = l.find("Exception"); if (x == std::string::npos || x > 60 || l.find(':') == std::string::npos) continue;
    std::string at; size_t q = p; for (int k = 0; k < 2 && q < s.size(); k++) { size_t z = s.find('\n', q); if (z == std::string::npos) break; std::string a = s.substr(q, z - q); q = z + 1; if (a.find("at ") != std::string::npos) at += " | " + a.substr(a.find("at ")); } std::string t = (l + at).substr(0, 400); if (t != last) r.push_back(t); last = t; }
  return r;
}

// ---------- 一批方案：排好序，开头相同的挨着，只重打不一样的部分 ----------
static J shape(J j) { if (j.contains("script")) return j; J s; for (const char* k : {"actions", "plan", "inputs"}) if (j.contains(k)) s[k] = j[k]; s["stage"] = j.at("stage"); j["script"] = s; return j; } // 接口里可以少写一层
static J planAt(int i) { return shape(J::parse(Q->text + Q->plan[i].at, Q->text + Q->plan[i].at + Q->plan[i].size)); }
static std::string loadKey(const J& j) { J k; for (const char* n : {"stage", "squad", "runes"}) if (j.contains(n)) k[n] = j[n]; if (j.contains("script")) k["stage"] = j["script"].at("stage"); return k.dump(); }
// 把方案拆成一步一步，用来比两个方案的开头。不排队的动作（auto）只管某个干员，那个干员放下之前它什么也不做，
// 所以记在放他的那一步里；找不到是谁放的（召唤物之类）就算在公共部分，由返回值带出去
static J steps(const J& job, std::vector<std::string>& out) {
  J common = J::array(); if (!job.contains("actions")) return common; const J& all = job["actions"]; std::set<std::string> here, later; for (auto& a : all) if (!a.value("auto", false) && a.value("op", "") == "deploy") later.insert(a.value("unit", ""));
  for (auto& a : all) if (a.value("auto", false) && !later.count(a.value("unit", ""))) common.push_back(a);
  for (auto& a : all) if (!a.value("auto", false)) { std::string s = a.dump(); if (a.value("op", "") == "deploy" && here.insert(a.value("unit", "")).second) for (auto& b : all) if (b.value("auto", false) && here.count(b.value("unit", ""))) s += b.dump(); out.push_back(std::move(s)); }
  return common;
}
static void take(const J& request) { // 收下一批（单局就是只有一个方案的一批）
  J base = request; base.erase("plans"); base.erase("op"); struct Item { std::string load, key; J job; std::vector<std::string> steps; }; std::vector<Item> v; J one = J::array({J::object()});
  for (auto& p : request.contains("plans") ? request["plans"] : one) { Item x; x.job = base; x.job.update(p); if (!x.job.contains("seed") || !x.job["seed"].is_number()) x.job["seed"] = 1; x.load = loadKey(x.job); J rest = x.job; rest.erase("id"); rest["actions"] = steps(x.job, x.steps); x.key = rest.dump(); v.push_back(std::move(x)); }
  if (v.empty() || v.size() > std::size(Q->plan)) il2::fail("一批要有 1 到 %d 个方案", (int)std::size(Q->plan));
  std::stable_sort(v.begin(), v.end(), [](const Item& a, const Item& b) { return a.load != b.load ? a.load < b.load : a.key != b.key ? a.key < b.key : a.steps < b.steps; }); size_t at = 0;
  for (size_t i = 0; i < v.size(); i++) { std::string s = v[i].job.dump(); if (at + s.size() + (2 << 20) > BIG) il2::fail("一批方案太大"); stateGrow(Q->text, Q->textCap, at + s.size()); memcpy(Q->text + at, s.data(), s.size()); int same = -2; if (i + 1 < v.size() && v[i].load == v[i + 1].load) { same = -1; if (v[i].key == v[i + 1].key) { same = 0; while (same < (int)v[i].steps.size() && same < (int)v[i + 1].steps.size() && v[i].steps[same] == v[i + 1].steps[same]) same++; } } Q->plan[i] = {at, s.size(), same}; at += s.size(); }
  Q->plans = (int)v.size(); Q->cur = 0;
}
void loadedWith(int seed, bool drew) { Q->seed = seed; Q->drew = drew; if (drew) log("布置地图时抽过随机数，换种子要重新布置"); }
static bool fits(const J& job) { return !Q->drew || (job.contains("seed") && job["seed"].is_number() && job["seed"].get<int>() == Q->seed); } // 场上这一局的布置，这个方案能不能接着用
bool wantFork(int steps) {
  if (!serve || Q->cur < 0 || stateCount() >= 24 || getenv("ARK_NOFORK")) return false; for (int i = 0; i < stateCount(); i++) if (Q->forkStep[i] == steps) return false; bool want = steps < 0; // 开局总存一档：下一批多半还是这一关
  int m = 1 << 30; for (int i = Q->cur; i + 1 < Q->plans && !want; i++) { m = std::min(m, Q->plan[i].same); if (m < steps) break; want = m == steps; } if (want) Q->forkStep[stateCount()] = steps; return want; // 后面各方案和当前方案的公共开头会依次变短，正好落在这一步的才值得存
}
nlohmann::json forkNext(int steps) { J r = J::array(); int m = 1 << 30; for (int i = Q->cur; i < Q->plans; i++) { if (i > Q->cur) { m = std::min(m, Q->plan[i - 1].same); if (m < steps) break; } int k = 0; J p = planAt(i); for (auto& a : p["script"].value("actions", J::array())) if (!a.value("auto", false) && k++ == steps) { r.push_back(a); break; } } return r; }
void unFork() { Q->forkStep[stateCount()] = -1; }
J forkJob() { return now = planAt(Q->cur); }

// ---------- 取下一局 ----------
static bool begin(const J& job, const std::string& name, const std::string& to) { troubles(); extra = prepareBattle(job); if (recording) sessionStart(name, to); else { static bool hooked; if (!hooked) playHooks(); hooked = true; playStart(job); } Q->loaded = std::hash<std::string>()(loadKey(job)); return true; }
static bool receive() { // 收请求，直到收下要打的；查资料的当场回答
  std::string l; while (readLine(l)) { if (l.empty()) continue; J q; try { q = J::parse(l); std::string op = q.value("op", "run"); if (op == "quit") return false; if (op == "run" || op == "batch") { take(q); return true; } J r = query(q); r["id"] = idOf(q); say(r); } catch (std::exception& e) { log("请求出错 %s", e.what()); say({{"id", idOf(q)}, {"error", e.what()}}); } }
  return false;
}
bool nextJob() {
  while (!serve) { if (files.empty()) return false; auto [f, o] = files.front(); files.pop_front(); try { std::ifstream in(f); if (!in) il2::fail("打不开任务文件 %s", f.c_str()); now = J::parse(in); now["id"] = f; return begin(shape(now), f, o); } catch (std::exception& e) { log("跳过 %s：%s", f.c_str(), e.what()); say({{"id", f}, {"error", e.what()}}); } }
  for (;;) { if (Q->waiting) Q->waiting = false; else if (Q->cur < 0 || ++Q->cur >= Q->plans) { if (!receive()) return false; } try { now = planAt(Q->cur); return begin(now, "", ""); } catch (std::exception& e) { log("方案出错 %s", e.what()); say({{"id", idOf(now)}, {"error", e.what()}}); } }
}
void report(const std::string& error) {
  if (recording) return; J r = error.empty() ? playResult() : J{{"error", error}}; r["id"] = idOf(now); r.update(extra); J t = troubles(); if (!t.empty()) r["engine_errors"] = t; if (serve) r["mb"] = memoryMB(); say(r); if (!serve) return;
  int same = Q->cur + 1 < Q->plans ? Q->plan[Q->cur].same : -2; if (same >= -1 && !fits(planAt(Q->cur + 1))) same = -2; if (!error.empty() || !stateCount()) { stateDrop(); return; }
  for (int k = stateCount() - 1; k >= 0 && same >= -1; k--) if (Q->forkStep[k] <= same) { Q->cur++; stateLoad(k); Q->cur--; stateDrop(); return; }
  if (Q->cur + 1 < Q->plans) { stateDrop(); return; } // 同一批里换了关卡或编队
  if (!receive()) quit(0); Q->waiting = true; if (J first = planAt(0); std::hash<std::string>()(loadKey(first)) == Q->loaded && fits(first)) { Q->waiting = false; stateLoad(0); Q->waiting = true; } stateDrop(); // 这一批打完了，场面先留着：下一批还是这一关的话，直接回到开局
}
