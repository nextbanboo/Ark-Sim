// 用录制任务的格式配一场本地战斗，交给原版 BattleLoader 去加载。
#include "il2.h"
#include "host.h"
#include "battle.h"
#include <algorithm>
#include <fstream>
#include <map>
#include <nlohmann/json.hpp>
using namespace il2; using J = nlohmann::json;
// 在装箱后的结构体或对象里按 "a.b" 找字段地址
static char* ptr(O o, const std::string& path) {
  K k = object_get_class(o); char* p = (char*)o; bool first = true; size_t i = 0;
  while (i <= path.size()) { size_t d = path.find('.', i); if (d == std::string::npos) d = path.size(); std::string n = path.substr(i, d - i); F f = fld(k, n.c_str()); p += field_get_offset(f) - (first ? 0 : 16); first = false; k = class_from_type(field_get_type(f)); if (d < path.size() && !class_is_valuetype(k)) { p = *(char**)p; if (!p) fail("%s 是空的", path.c_str()); k = object_get_class((O)p); first = true; } i = d + 1; }
  return p;
}
template <class V> static void put(O o, const char* path, V v) { *(V*)ptr(o, path) = v; }
template <class V> static V take(O o, const char* path) { return *(V*)ptr(o, path); }
static O item(O dict, O key) { return call(dict, "get_Item", {key}); }
static int count(O list) { return list ? unbox<int>(call(list, "get_Count")) : 0; }
static O arr(O a, int i) { return ((O*)((char*)a + 32))[i]; }
static bool okay(O cond, int phase, int level) { return unbox<bool>(call(cond, "Validate", {&level, &phase})); }
static O operatorOf(const J& u) {
  std::string id = u.at("id"), tm = u.value("template", ""); O q = tm.empty() ? inv(mth(cls("Torappu.CharQuery"), "SimpleChar", 1), nullptr, {str(id)}) : inv(mth(cls("Torappu.CharQuery"), "TemplateChar", 2), nullptr, {str(id), str(tm)}); keep(q);
  int phase = u.at("evolve"), level = u.at("level"), pot = u.at("potential"), favor = u.at("favor_phase"), skill = u.at("skill_index");
  O data = nullptr; if (!unbox<bool>(inv(mth(cls("Torappu.CharacterUtil"), "TryGetCharData", 2, "CharQuery"), nullptr, {object_unbox(q), &data})) || !data) fail("没有干员 %s", id.c_str());
  int lv = 1; auto cond = [&](O arrObj, const char* f) { int n = arrObj ? array_length(arrObj) : 0, ok = 0; for (int i = 0; i < n; i++) { O c = take<O>(arr(arrObj, i), f) ; (void)c; char* e = ptr(arr(arrObj, i), f); int up = *(int*)e, ul = *(int*)(e + 4); if (phase > up || (phase == up && level >= ul)) ok++; else break; } return ok; };
  if (skill >= 0) { lv = 1 + cond(take<O>(data, "allSkillLvlup"), "unlockCond"); if (lv == 7) lv += cond(take<O>(arr(take<O>(data, "skills"), skill), "specializeLevelUpData"), "unlockCond"); }
  if (u.contains("skill_level")) lv = u["skill_level"];
  K pk = cls("Torappu.CharacterData+UniqueEquipPair"); M ctor = mth(cls("Torappu.AdvancedCharacterInst"), ".ctor", 5); O pairs = object_new(class_from_type(method_get_param(ctor, 4))); keep(pairs); runtime_object_init(pairs); (void)pk;
  if (u.contains("module")) { O p = make("Torappu.CharacterData+UniqueEquipPair", false); put<O>(p, "key", str(u["module"])); put<int>(p, "level", u.value("module_level", 3)); call(pairs, "Add", {object_unbox(p)}); }
  O a = make("Torappu.AdvancedCharacterInst", false); inv(ctor, a, {object_unbox(q), &level, &phase, &pot, pairs}); put<int>(a, "inst.favorBattlePhase", favor); put<int>(a, "inst.playerInstId", 0); put<int>(a, "skillIndex", skill); put<int>(a, "mainSkillLvl", lv);
  log("  %s 精%d 级%d 潜能%d 信赖%d 技能%d 级%d", id.c_str(), phase, level, pot, favor, skill, lv); return a;
}
// 危机合约往期关卡和词条：游戏自带的"往期回顾"数据里有完整定义
O contractSeasons() { static O r; if (r) return r; O db = singleton("Torappu.CrisisV2DB"); if (!unbox<bool>(scall("Torappu.DB.DBLoader", "LoadTable", {db}))) fail("合约数据读不出来"); O d = scall("Torappu.CrisisV2DB", "get_data"); return r = keep(take<O>(take<O>(d, "recalRuneData"), "seasons")); }
static std::vector<std::pair<std::string, O>> entries(O dict) { std::vector<std::pair<std::string, O>> r; O a = take<O>(dict, "_entries"); int n = take<int>(dict, "_count"); K e = class_get_element_class(object_get_class(a)); int w = class_value_size(e, nullptr); auto of = [&](const char* f) { return field_get_offset(fld(e, f)) - 16; }; for (int i = 0; i < n; i++) { char* p = (char*)a + 32 + i * w; if (*(int*)(p + of("hashCode")) >= 0) r.push_back({text(*(O*)(p + of("key"))), *(O*)(p + of("value"))}); } return r; }
static O newList(K owner, const char* field) { O l = object_new(class_from_type(field_get_type(fld(owner, field)))); keep(l); runtime_object_init(l); return l; }
StageRef findStage(const std::string& id) { // 普通关卡、往期合约关卡，或者直接写地图文件（带斜杠，比如 Obt/Rune/level_rune_01-01）
  StageRef r; O table = take<O>(scall("Torappu.StageDB", "get_data"), "stages"); if (unbox<bool>(call(table, "ContainsKey", {str(id)}))) r.stage = keep(item(table, str(id)));
  else for (auto& [s, season] : entries(contractSeasons())) for (auto& [k, c] : entries(take<O>(season, "stages"))) if (k == id) r.contract = keep(c);
  O from = r.stage ? r.stage : r.contract; if (!from && id.find('/') == std::string::npos) fail("没有关卡 %s", id.c_str()); r.level = keep(from ? take<O>(from, "levelId") : str(id)); return r;
}
struct Rune { std::string id, group; bool must; int sort, score; O pack; bool on; };
static O customRune(const J& r) { J one = r; if (!one.contains("runes")) { if (!one.contains("selector")) one["selector"] = J::object(); one = {{"id", r.value("key", "")}, {"points", 0}, {"mutexGroupKey", ""}, {"description", ""}, {"runes", J::array({one})}}; } O ty = type_get_object(class_get_type(cls("Torappu.RuneTable+PackedRuneData"))); return keep(inv(mth(cls("Newtonsoft.Json.JsonConvert"), "DeserializeObject", 2, "String,System.Type"), nullptr, {str(one.dump()), ty})); }
// 词条：合约关卡写编号；也可以自己写 {"key":…,"blackboard":[…],"selector":{…}}。规则照原版：同组只能选一条；必选的组没选时，用排在最前面的那条；先后按数据里的顺序
static O runeInput(const J& runes, O contract, J& info) {
  std::vector<Rune> all; std::vector<O> extra; std::map<std::string, std::string> taken; std::map<std::string, Rune*> need; int score = 0; info["runes"] = J::array();
  if (contract) for (auto& [id, x] : entries(take<O>(contract, "runes"))) { O g = take<O>(x, "exclusiveGroupId"); all.push_back({id, g ? text(g) : "", take<bool>(x, "essential"), take<int>(x, "sortId"), take<int>(x, "score"), take<O>(x, "packedRune"), false}); }
  for (auto& r : runes) { if (!r.is_string()) { extra.push_back(customRune(r)); continue; } auto it = std::find_if(all.begin(), all.end(), [&](const Rune& x) { return x.id == r.get<std::string>(); }); if (it == all.end()) fail("这一关没有词条 %s", r.get<std::string>().c_str()); if (it->on || it->group.empty()) { it->on = true; continue; } it->on = true; auto [t, fresh] = taken.insert({it->group, it->id}); if (!fresh) fail("词条 %s 和 %s 只能选一条", t->second.c_str(), it->id.c_str()); }
  for (auto& r : all) if (r.must && !taken.count(r.group)) { Rune*& f = need[r.group.empty() ? r.id : r.group]; if (!f || r.sort < f->sort) f = &r; } for (auto& [g, f] : need) f->on = true;
  O h = make("Torappu.RuneTable+PackedRuneInput", false); O l = newList(object_get_class(h), "runes"); put<O>(h, "runes", l); auto add = [&](O p) { call(l, "Add", {p}); info["runes"].push_back(text(take<O>(p, "id"))); };
  for (auto& r : all) if (r.on) { add(r.pack); score += r.score; } for (O p : extra) add(p); if (contract) info["score"] = score; log("词条 %s", info.dump().c_str()); return h;
}
// 自己写的或者别处导出的关卡文件（明文 JSON，原版自己也认这种格式）。levelId 决定用哪张场景：本地没有那张场景的话，要改成一张有的
static O levelFile(const std::string& path) {
  static std::map<std::string, O> seen; O& r = seen[path]; if (r) return r; std::ifstream f(path, std::ios::binary); if (!f) fail("打不开关卡文件 %s", path.c_str()); std::string s((std::istreambuf_iterator<char>(f)), {}); if (s.compare(0, 3, "\xEF\xBB\xBF") == 0) s.erase(0, 3);
  J all = J::parse(s); for (const char* k : {"routes", "extraRoutes"}) if (all.contains(k) && all[k].is_array()) for (J& x : all[k]) if (x.is_object() && x.contains("motionMode") && (x["motionMode"] == "E_NUM" || x["motionMode"] == 2)) x = nullptr; s = all.dump(); // 别处导出的文件把空路线写成了占位符
  O ty = type_get_object(class_get_type(cls("Torappu.LevelData"))); return r = keep(inv(mth(cls("Newtonsoft.Json.JsonConvert"), "DeserializeObject", 2, "String,System.Type"), nullptr, {str(s), ty}));
}
// 没有自己场景的关卡：借一张场景，布置地图之前按地图数据现造格子。原版给 AI 训练留的入口（BattleLauncher.AIRL_InitModuleAndMap）就是这么做的
static bool bare; static void (*oMap)(O, O, O, O, O, M);
static void myMap(O map, O data, O level, O banned, O theme, M m) { if (bare) { bool yes = true, no = false; O f = call(singleton("Torappu.Battle.BattleController"), "get_factory"); inv(mth(object_get_class(map), "ImportData", 6), map, {data, f, &yes, &yes, &yes, &no}); log("没有场景，按地图数据造了格子"); } oMap(map, data, level, banned, theme, m); }
O levelOf(const std::string& stage, StageRef& ref, bool& noScene) { // 关卡数据：直接写的文件；游戏自己带的；都没有就到 ARK_LEVELS 文件夹里按地图名找（往期活动的图，客户端里已经没有了）
  bool file = stage.size() > 5 && stage.compare(stage.size() - 5, 5, ".json") == 0; O level = nullptr; std::string path = stage; if (!file) ref = findStage(stage);
  if (!file) try { level = scall("Torappu.Battle.LevelUtils", "LoadLevel", {ref.level}); } catch (std::exception& e) {
    const char* dir = getenv("ARK_LEVELS"); std::string name = text(ref.level); for (char& c : name) c = (char)tolower(c); path = std::string(dir ? dir : "levels") + "/" + name + ".json"; if (!std::ifstream(path)) fail("客户端里没有这张地图 %s，levels 文件夹里也没有。先运行 levels.py 取", name.c_str()); }
  noScene = false; if (level) return keep(level); level = levelFile(path); O id = take<O>(level, "levelId"); noScene = !file || !id || text(id).empty(); if (noScene) put<O>(level, "levelId", str("Obt/Main/level_main_00-01")); if (file) ref.level = take<O>(level, "levelId"); return level;
}
void grabCo(); // grab.cpp
J prepareBattle(const J& job) {
  if (job.contains("grab") && job["grab"].value("every", false)) grabCo();
  static bool hooked = (oMap = (void (*)(O, O, O, O, O, M))hookM("Torappu.Battle.Map", "Init", 4, (void*)&myMap), true); (void)hooked;
  J info = J::object(); std::string stage = job["script"]["stage"]; StageRef ref; O level = levelOf(stage, ref, bare); auto [st, contract, levelId] = ref; bool file = !st && !contract && stage.size() > 5 && stage.compare(stage.size() - 5, 5, ".json") == 0; log("关卡 %s %s", stage.c_str(), text(levelId).c_str());
  M conv = mth(cls("Torappu.Battle.BattleDataConverter"), "ConvertToBattlePlayerData", 8);
  K ak = cls("Torappu.AdvancedCharacterInst"); std::vector<O> ops; for (auto& u : job["squad"]) ops.push_back(operatorOf(u));
  O a = keep(array_new(ak, ops.size())); for (size_t i = 0; i < ops.size(); i++) ((O*)((char*)a + 32))[i] = ops[i]; // 数组也实现 IList
  O io = singleton("Torappu.Battle.BattleInOut"); O in = make("Torappu.Battle.BattleInOut+InParams", false);
  put<O>(in, "battleId", str("arksim-1")); put<O>(in, "levelData", level);
  int diff = st ? take<int>(st, "difficulty") : 0, side = 0; if (file) { std::string d = job.value("difficulty", "NORMAL"); diff = d == "NORMAL" ? 1 : d == "FOUR_STAR" ? 2 : d == "SIX_STAR" ? 8 : 0; } // 原版开合约关时，难度是 NONE，关卡类型是 MAIN（都是 0）
  if (st) { for (const char* f : {"stageId", "code", "name", "levelId", "zoneId", "etItemId", "loadingPicId"}) put<O>(in, (std::string("stageInfo.") + f).c_str(), take<O>(st, f)); for (const char* f : {"difficulty", "stageType"}) put<int>(in, (std::string("stageInfo.") + f).c_str(), take<int>(st, f)); put<bool>(in, "stageInfo.canBattleReplay", take<bool>(st, "canBattleReplay")); put<bool>(in, "stageInfo.canPractice", take<bool>(st, "canPractice")); put<int>(in, "diffGroup", take<int>(st, "diffGroup")); }
  else { put<O>(in, "stageInfo.stageId", str(stage)); put<O>(in, "stageInfo.levelId", levelId); put<int>(in, "stageInfo.difficulty", diff); if (contract) for (auto [f, g] : {std::pair{"code", "levelCode"}, {"name", "levelName"}, {"loadingPicId", "loadingPicId"}}) put<O>(in, (std::string("stageInfo.") + f).c_str(), take<O>(contract, g)); }
  J runes = job.value("runes", J::array()); if (contract || !runes.empty()) put<O>(in, "runeInput", runeInput(runes, contract, info));
  put<int>(in, "difficulty", diff); put<int>(in, "sysMenuStyle", 1); put<bool>(in, "uploadBattleLog", false);
  { char* p = ptr(in, "gameModeMeta"); K nk = class_from_type(field_get_type(fld(object_get_class(in), "gameModeMeta"))); K mk = cls("Torappu.Battle.GameModeMeta"); F v = nullptr, h = nullptr; void* it = nullptr; F f; while ((f = class_get_fields(nk, &it))) (strstr(field_get_name(f), "has") ? h : v) = f; O d = value_box(mk, (char*)calloc(1, 64)); runtime_class_init(mk); field_static_get_value(fld(mk, "DEFAULT"), object_unbox(d)); memcpy(p + field_get_offset(v) - 16, object_unbox(d), class_value_size(mk, nullptr)); *(p + field_get_offset(h) - 16) = 1; }
  O lk = object_new(class_from_type(field_get_type(fld(object_get_class(in), "playerDataList")))); keep(lk); runtime_object_init(lk); put<O>(in, "playerDataList", lk);
  M set = mth(cls("Torappu.Battle.BattleInOut"), "SetInParams", 1); inv(set, io, {object_unbox(in)});
  bool no = false, yes = true; O pd = inv(conv, nullptr, {a, level, &diff, nullptr, &no, &side, &yes, &no}); if (!pd) fail("编队转换失败"); call(lk, "Add", {pd}); inv(set, io, {object_unbox(in)});
  log("编队转换完成 %s，%d 人", show(pd).c_str(), (int)ops.size()); return info;
}
