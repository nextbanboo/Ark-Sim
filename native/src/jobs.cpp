// Where battles come from and where results go.
// Interface (ARK_SERVE): one JSON request per line on stdin, one JSON result per line on stdout.
//   {"op":"run", plan}                          play one battle (op can be left out)
//   {"op":"batch", shared fields, "plans":[…]}  play a batch; shared openings are played only once. Results may come in a different order, match them by id
//   {"op":"operators|enemies|stages|contracts|level|table"}   query data, see query.cpp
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

// ---------- memory that is not rewound by a restore ----------
struct Plan { size_t at, size; int same; };               // same: how many opening steps are shared with the next plan; -1 = only stage and squad are the same, -2 = nothing is
struct Kept {
  char in[1 << 16]; size_t inAt, inEnd; char* line; size_t lineCap; // Standard input
  size_t logAt;                                                     // How far the engine log has been read
  Plan plan[200000]; int plans, cur; char* text; size_t textAt, textCap; bool waiting; // The batch being played; waiting: accepted but not started yet
  size_t loaded; int seed; bool drew; int forkStep[128];                                 // Stage and squad of the current battle; after which step each snapshot was taken
};
static Kept* Q; constexpr size_t BIG = 256 << 20; // Maximum size of one request line, or of a batch of plans
static bool readLine(std::string& s) { // Read stdin directly: the buffer of std::cin would be rewound by a restore
  size_t n = 0; for (;;) { if (Q->inAt == Q->inEnd) { DWORD got = 0; if (!ReadFile(GetStdHandle(STD_INPUT_HANDLE), Q->in, sizeof Q->in, &got, nullptr) || !got) { if (!n) return false; break; } Q->inAt = 0; Q->inEnd = got; } char c = Q->in[Q->inAt++]; if (c == '\n') break; if (n >= BIG - 1) continue; if (n >= Q->lineCap) stateGrow(Q->line, Q->lineCap, n + 1); Q->line[n++] = c; }
  while (n && (Q->line[n - 1] == '\r' || Q->line[n - 1] == ' ')) n--; s.assign(Q->line, n); return true;
}
static void say(const J& j) { std::string s = j.dump(-1, ' ', false, J::error_handler_t::replace) + "\n"; DWORD n; if (serve) WriteFile(out, s.data(), (DWORD)s.size(), &n, nullptr); else if (const char* p = getenv("ARK_RESULT")) std::ofstream(p, std::ios::app | std::ios::binary) << s; }
static J idOf(const J& j) { return j.is_object() && j.contains("id") ? j["id"] : J(); }
void grabOutput() { serve = true; DuplicateHandle(GetCurrentProcess(), GetStdHandle(STD_OUTPUT_HANDLE), GetCurrentProcess(), &out, 0, FALSE, DUPLICATE_SAME_ACCESS); SetStdHandle(STD_OUTPUT_HANDLE, CreateFileA("NUL", GENERIC_WRITE, FILE_SHARE_WRITE, nullptr, OPEN_EXISTING, 0, nullptr)); }
void openJobs() {
  Q = (Kept*)stateKeep(sizeof(Kept)); Q->line = stateReserve(BIG); Q->text = stateReserve(BIG); Q->cur = -1; engineLog = env("ARK_ENGINELOG"); if (engineLog.empty()) engineLog = "unity.log"; if (serve) return;
  if (env("ARK_LIST").empty()) files.push_back({env("ARK_JOB"), env("ARK_OUT")}); // Without the interface: ARK_LIST with "task file<Tab>output file" per line, or a single task in ARK_JOB / ARK_OUT. With an output file it records frame by frame
  else { std::ifstream f(env("ARK_LIST")); std::string s; while (std::getline(f, s)) { while (!s.empty() && s.back() == '\r') s.pop_back(); if (s.empty()) continue; size_t t = s.find('\t'); files.push_back({s.substr(0, t), t == std::string::npos ? "" : s.substr(t + 1)}); } }
  recording = !files.empty() && !files[0].second.empty();
}

// ---------- new exceptions in the engine log: a battle with exceptions may not be reliable, so the user must be told ----------
static J troubles() {
  J r = J::array(); std::ifstream f(engineLog, std::ios::binary); f.seekg(0, std::ios::end); size_t n = (size_t)f.tellg(); if (!f || n <= Q->logAt) return r; std::string s(n - Q->logAt, 0); f.seekg(Q->logAt); f.read(&s[0], s.size()); Q->logAt = n; std::string last;
  for (size_t p = 0; p < s.size() && r.size() < 8;) { size_t e = std::min(s.find('\n', p), s.size()); std::string l = s.substr(p, e - p); p = e + 1; while (!l.empty() && l.back() == '\r') l.pop_back(); size_t x = l.find("Exception"); if (x == std::string::npos || x > 60 || l.find(':') == std::string::npos) continue;
    std::string at; size_t q = p; for (int k = 0; k < 2 && q < s.size(); k++) { size_t z = s.find('\n', q); if (z == std::string::npos) break; std::string a = s.substr(q, z - q); q = z + 1; if (a.find("at ") != std::string::npos) at += " | " + a.substr(a.find("at ")); } std::string t = (l + at).substr(0, 400); if (t != last) r.push_back(t); last = t; }
  return r;
}

// ---------- a batch of plans: sort them so shared openings are adjacent, and replay only what differs ----------
static J shape(J j) { if (j.contains("script")) return j; J s; for (const char* k : {"actions", "plan", "inputs"}) if (j.contains(k)) s[k] = j[k]; s["stage"] = j.at("stage"); j["script"] = s; return j; } // One nesting level may be left out in the interface
static J planAt(int i) { return shape(J::parse(Q->text + Q->plan[i].at, Q->text + Q->plan[i].at + Q->plan[i].size)); }
static std::string loadKey(const J& j) { J k; for (const char* n : {"stage", "squad", "runes"}) if (j.contains(n)) k[n] = j[n]; if (j.contains("script")) k["stage"] = j["script"].at("stage"); return k.dump(); }
// Split a plan into steps, to compare the openings of two plans. Actions that do not queue (auto) belong to one operator and do nothing before it is deployed,
// so they are stored with the step that deploys it. If nobody deploys it (summons and the like) they go to the shared part, returned to the caller
static J steps(const J& job, std::vector<std::string>& out) {
  J common = J::array(); if (!job.contains("actions")) return common; const J& all = job["actions"]; std::set<std::string> here, later; for (auto& a : all) if (!a.value("auto", false) && a.value("op", "") == "deploy") later.insert(a.value("unit", ""));
  for (auto& a : all) if (a.value("auto", false) && !later.count(a.value("unit", ""))) common.push_back(a);
  for (auto& a : all) if (!a.value("auto", false)) { std::string s = a.dump(); if (a.value("op", "") == "deploy" && here.insert(a.value("unit", "")).second) for (auto& b : all) if (b.value("auto", false) && here.count(b.value("unit", ""))) s += b.dump(); out.push_back(std::move(s)); }
  return common;
}
static void take(const J& request) { // Accept a batch (a single battle is a batch with one plan)
  J base = request; base.erase("plans"); base.erase("op"); struct Item { std::string load, key; J job; std::vector<std::string> steps; }; std::vector<Item> v; J one = J::array({J::object()});
  for (auto& p : request.contains("plans") ? request["plans"] : one) { Item x; x.job = base; x.job.update(p); if (!x.job.contains("seed") || !x.job["seed"].is_number()) x.job["seed"] = 1; x.load = loadKey(x.job); J rest = x.job; rest.erase("id"); rest["actions"] = steps(x.job, x.steps); x.key = rest.dump(); v.push_back(std::move(x)); }
  if (v.empty() || v.size() > std::size(Q->plan)) il2::fail("a batch holds 1 to %d plans", (int)std::size(Q->plan));
  std::stable_sort(v.begin(), v.end(), [](const Item& a, const Item& b) { return a.load != b.load ? a.load < b.load : a.key != b.key ? a.key < b.key : a.steps < b.steps; }); size_t at = 0;
  for (size_t i = 0; i < v.size(); i++) { std::string s = v[i].job.dump(); if (at + s.size() + (2 << 20) > BIG) il2::fail("the batch is too large"); stateGrow(Q->text, Q->textCap, at + s.size()); memcpy(Q->text + at, s.data(), s.size()); int same = -2; if (i + 1 < v.size() && v[i].load == v[i + 1].load) { same = -1; if (v[i].key == v[i + 1].key) { same = 0; while (same < (int)v[i].steps.size() && same < (int)v[i + 1].steps.size() && v[i].steps[same] == v[i + 1].steps[same]) same++; } } Q->plan[i] = {at, s.size(), same}; at += s.size(); }
  Q->plans = (int)v.size(); Q->cur = 0;
}
void loadedWith(int seed, bool drew) { Q->seed = seed; Q->drew = drew; if (drew) log("random numbers were drawn while the map was set up; another seed needs a new setup"); }
static bool fits(const J& job) { return !Q->drew || (job.contains("seed") && job["seed"].is_number() && job["seed"].get<int>() == Q->seed); } // Whether this plan can continue from the setup of the current battle
bool wantFork(int steps) {
  if (!serve || Q->cur < 0 || stateCount() >= 24 || getenv("ARK_NOFORK")) return false; for (int i = 0; i < stateCount(); i++) if (Q->forkStep[i] == steps) return false; bool want = steps < 0; // Always keep a snapshot of the opening: the next batch is probably the same stage
  int m = 1 << 30; for (int i = Q->cur; i + 1 < Q->plans && !want; i++) { m = std::min(m, Q->plan[i].same); if (m < steps) break; want = m == steps; } if (want) Q->forkStep[stateCount()] = steps; return want; // The shared opening with the current plan only gets shorter for later plans; a snapshot is worth it only when one ends exactly at this step
}
nlohmann::json forkNext(int steps) { J r = J::array(); int m = 1 << 30; for (int i = Q->cur; i < Q->plans; i++) { if (i > Q->cur) { m = std::min(m, Q->plan[i - 1].same); if (m < steps) break; } int k = 0; J p = planAt(i); for (auto& a : p["script"].value("actions", J::array())) if (!a.value("auto", false) && k++ == steps) { r.push_back(a); break; } } return r; }
void unFork() { Q->forkStep[stateCount()] = -1; }
J forkJob() { return now = planAt(Q->cur); }

// ---------- fetching the next battle ----------
static bool begin(const J& job, const std::string& name, const std::string& to) { troubles(); extra = prepareBattle(job); if (recording) sessionStart(name, to); else { static bool hooked; if (!hooked) playHooks(); hooked = true; playStart(job); } Q->loaded = std::hash<std::string>()(loadKey(job)); return true; }
static bool receive() { // Accept requests until there is something to play; queries are answered right away
  std::string l; while (readLine(l)) { if (l.empty()) continue; J q; try { q = J::parse(l); std::string op = q.value("op", "run"); if (op == "quit") return false; if (op == "run" || op == "batch") { take(q); return true; } J r = query(q); r["id"] = idOf(q); say(r); } catch (std::exception& e) { log("bad request %s", e.what()); say({{"id", idOf(q)}, {"error", e.what()}}); } }
  return false;
}
bool nextJob() {
  while (!serve) { if (files.empty()) return false; auto [f, o] = files.front(); files.pop_front(); try { std::ifstream in(f); if (!in) il2::fail("cannot open job file %s", f.c_str()); now = J::parse(in); now["id"] = f; return begin(shape(now), f, o); } catch (std::exception& e) { log("skipped %s: %s", f.c_str(), e.what()); say({{"id", f}, {"error", e.what()}}); } }
  for (;;) { if (Q->waiting) Q->waiting = false; else if (Q->cur < 0 || ++Q->cur >= Q->plans) { if (!receive()) return false; } try { now = planAt(Q->cur); return begin(now, "", ""); } catch (std::exception& e) { log("bad plan %s", e.what()); say({{"id", idOf(now)}, {"error", e.what()}}); } }
}
void report(const std::string& error) {
  if (recording) return; J r = error.empty() ? playResult() : J{{"error", error}}; r["id"] = idOf(now); r.update(extra); J t = troubles(); if (!t.empty()) r["engine_errors"] = t; if (serve) r["mb"] = memoryMB(); say(r); if (!serve) return;
  int same = Q->cur + 1 < Q->plans ? Q->plan[Q->cur].same : -2; if (same >= -1 && !fits(planAt(Q->cur + 1))) same = -2; if (!error.empty() || !stateCount()) { stateDrop(); return; }
  for (int k = stateCount() - 1; k >= 0 && same >= -1; k--) if (Q->forkStep[k] <= same) { Q->cur++; stateLoad(k); Q->cur--; stateDrop(); return; }
  if (Q->cur + 1 < Q->plans) { stateDrop(); return; } // The stage or squad changed within the batch
  if (!receive()) quit(0); Q->waiting = true; if (J first = planAt(0); std::hash<std::string>()(loadKey(first)) == Q->loaded && fits(first)) { Q->waiting = false; stateLoad(0); Q->waiting = true; } stateDrop(); // This batch is done, keep the field for now: if the next batch is the same stage, go straight back to the opening
}
