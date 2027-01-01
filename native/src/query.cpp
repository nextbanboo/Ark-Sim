// Data queries: turn any data object of the game into JSON, plus queries for operators, stages and stage contents
#include "il2.h"
#include "query.h"
#include "battle.h"
#include <cstring>
#include <map>
using namespace il2; using J = nlohmann::json;
static bool begins(const std::string& s, const char* p) { return s.compare(0, strlen(p), p) == 0; }
static int code(T t) { static auto f = (int (*)(T))GetProcAddress(GA, "il2cpp_type_get_type"); return f(t); }
static const std::map<int64_t, std::string>& names(K e) { // Enum value to name
  static std::map<K, std::map<int64_t, std::string>> all; auto it = all.find(e); if (it != all.end()) return it->second; auto& m = all[e]; void* i = nullptr; F f; runtime_class_init(e);
  while ((f = class_get_fields(e, &i))) if (field_get_flags(f) & 0x40) { int64_t v = 0; field_static_get_value(f, &v); int n = class_value_size(e, nullptr); if (n == 4) v = (int32_t)v; else if (n == 1) v = (int8_t)v; m.insert({v, field_get_name(f)}); }
  return m;
}
static J fields(char* base, K k, int depth, bool boxed); // boxed: offsets include the 16-byte object header
static J value(char* p, T t, int depth) {
  switch (code(t)) {
    case 2: return *(bool*)p; case 3: return *(uint16_t*)p; case 4: return *(int8_t*)p; case 5: return *(uint8_t*)p; case 6: return *(int16_t*)p; case 7: return *(uint16_t*)p; case 8: return *(int32_t*)p; case 9: return *(uint32_t*)p; case 10: return *(int64_t*)p; case 11: return *(uint64_t*)p; case 12: return *(float*)p; case 13: return *(double*)p; }
  K k = class_from_type(t); if (class_is_valuetype(k)) return fields(p, k, depth, false); return toJson(*(O*)p, depth);
}
static J list(O arr, int n, int depth) { K e = class_get_element_class(object_get_class(arr)); T t = class_get_type(e); int w = class_is_valuetype(e) ? class_value_size(e, nullptr) : 8; J r = J::array(); for (int i = 0; i < n; i++) r.push_back(value((char*)arr + 32 + i * w, t, depth)); return r; }
static J fields(char* base, K k, int depth, bool boxed) {
  std::string n = class_get_name(k);
  if (class_is_enum(k)) { int w = class_value_size(k, nullptr); int64_t v = w == 1 ? *(int8_t*)base : w == 2 ? *(int16_t*)base : w == 8 ? *(int64_t*)base : *(int32_t*)base; auto& m = names(k); auto it = m.find(v); if (it != m.end()) return it->second; return v; }
  if (begins(n, "Obscured")) return nullptr; // Fields protected by the anti-cheat are not read
  if (n == "FP") return (double)*(int64_t*)base / 4294967296.0;
  J r = J::object();
  for (K q = k; q; q = class_get_parent(q)) { void* i = nullptr; F f; while ((f = class_get_fields(q, &i))) { if (field_get_flags(f) & 0x10) continue; std::string s = field_get_name(f); if (s[0] == '<') { size_t e = s.find('>'); s = s.substr(1, e - 1); } size_t o = field_get_offset(f) - (boxed ? 0 : 16); T t = field_get_type(f); K fk = class_from_type(t); if (class_is_valuetype(fk) && fk == k) { r[s] = *(int64_t*)(base + o); continue; } J v = value(base + o, t, depth - 1); if (!v.is_null()) r[s] = v; } }
  if (begins(n, "Nullable`1")) { if (r.contains("hasValue") && r["hasValue"] == false) return nullptr; if (r.contains("value")) return r["value"]; }
  return r;
}
J toJson(O o, int depth) {
  if (!o) return nullptr; K k = object_get_class(o); std::string n = class_get_name(k); if (n == "String") return text(o); if (depth <= 0) return "…";
  if (code(class_get_type(k)) == 0x14) { auto* b = *(int64_t**)((char*)o + 16); int h = (int)b[0], w = (int)b[2]; J flat = list(o, h * w, depth - 1), r = J::array(); for (int i = 0; i < h; i++) { J row = J::array(); for (int j = 0; j < w; j++) row.push_back(flat[i * w + j]); r.push_back(row); } return r; } // Two-dimensional array
  if (code(class_get_type(k)) == 0x1d) return list(o, array_length(o), depth - 1);
  for (K q = k; q; q = class_get_parent(q)) { std::string s = class_get_name(q);
    if (begins(s, "List`1")) { O a = at<O>(o, "_items"); return a ? list(a, at<int>(o, "_size"), depth - 1) : J::array(); }
    if (begins(s, "Dictionary`2")) { O a = at<O>(o, "_entries"); int c = at<int>(o, "_count"); J r = J::object(); if (!a) return r; K e = class_get_element_class(object_get_class(a)); int w = class_value_size(e, nullptr); F h = fld(e, "hashCode"), kf = fld(e, "key"), vf = fld(e, "value");
      for (int i = 0; i < c; i++) { char* p = (char*)a + 32 + i * w; if (*(int*)(p + field_get_offset(h) - 16) < 0) continue; J key = value(p + field_get_offset(kf) - 16, field_get_type(kf), 1); r[key.is_string() ? key.get<std::string>() : key.dump()] = value(p + field_get_offset(vf) - 16, field_get_type(vf), depth - 1); } return r; }
    if (s == "Object" && !strcmp(class_get_namespace(q), "UnityEngine")) return nullptr; if (s == "Delegate") return nullptr; }
  return fields((char*)o, k, depth, true);
}
static O table(const char* klass) { // Tables store their data differently: some in m_dataMap, others have to be asked for data
  O s = singleton(klass); for (K q = object_get_class(s); q; q = class_get_parent(q)) { void* i = nullptr; F f; while ((f = class_get_fields(q, &i))) if (!strcmp(field_get_name(f), "m_dataMap")) return *(O*)((char*)s + field_get_offset(f)); }
  M m = mth(cls(klass), "get_data", 0); return inv(m, method_get_flags(m, nullptr) & 0x10 ? nullptr : (void*)s);
}
static J entry(const J& all, const char* k) { return all.contains(k) ? all[k] : J(); }
J query(const J& q) {
  std::string op = q.at("op");
  if (op == "types") { extern void dumpTypes(const J&); dumpTypes(q); return {{"ok", true}}; }
  if (op == "operators") { // List of operators
    J all = toJson(table("Torappu.CharacterDB"), 7), r = J::array(); J skills; if (q.value("skills", true)) skills = toJson(table("Torappu.SkillDB"), 6);
    for (auto& [id, c] : all.items()) { if (id.compare(0, 5, "char_")) continue; J s = J::array(); if (c.contains("skills") && c["skills"].is_array()) for (auto& x : c["skills"]) { std::string sid = x.contains("skillId") && x["skillId"].is_string() ? x["skillId"].get<std::string>() : ""; J e = {{"id", sid}}; if (skills.contains(sid)) { auto& l = skills[sid]["levels"]; if (l.is_array() && !l.empty()) { auto& z = l.back(); e["name"] = entry(z, "name"); e["type"] = entry(z, "skillType"); e["duration"] = entry(z, "duration"); if (z.contains("spData")) e["sp"] = {entry(z["spData"], "spType"), entry(z["spData"], "initSp"), entry(z["spData"], "spCost")}; } } s.push_back(e); }
      J lv = J::array(); if (c.contains("phases") && c["phases"].is_array()) for (auto& p : c["phases"]) lv.push_back(entry(p, "maxLevel")); r.push_back({{"id", id}, {"name", entry(c, "name")}, {"en", entry(c, "appellation")}, {"rarity", entry(c, "rarity")}, {"profession", entry(c, "profession")}, {"sub", entry(c, "subProfessionId")}, {"position", entry(c, "position")}, {"levels", lv}, {"skills", s}, {"obtainable", !c.value("isNotObtainable", false)}}); }
    return {{"operators", r}}; }
  if (op == "enemies") { J all = toJson(at<O>(table("Torappu.EnemyHandBookDB"), "enemyData"), 5), r = J::array(); for (auto& [id, e] : all.items()) r.push_back({{"id", id}, {"name", entry(e, "name")}, {"level", entry(e, "enemyLevel")}, {"damage", entry(e, "damageType")}, {"abilities", entry(e, "abilityList")}, {"text", entry(e, "description")}}); return {{"enemies", r}}; }
  if (op == "stages") { J r = J::array(); std::string m = q.value("match", ""); O st = at<O>(scall("Torappu.StageDB", "get_data"), "stages"); J all = toJson(st, 2); for (auto& [id, s] : all.items()) { std::string c = s.contains("code") && s["code"].is_string() ? s["code"].get<std::string>() : ""; if (!m.empty() && id.find(m) == std::string::npos && c.find(m) == std::string::npos) continue; r.push_back({{"id", id}, {"code", c}, {"name", entry(s, "name")}, {"type", entry(s, "stageType")}, {"difficulty", entry(s, "difficulty")}, {"level", entry(s, "levelId")}}); } return {{"stages", r}}; }
  if (op == "contracts") { J all = toJson(contractSeasons(), 12), r = J::array(); for (auto& [id, s] : all.items()) for (auto& [k, st] : s["stages"].items()) { J runes = J::array(); for (auto& [q2, x] : st["runes"].items()) runes.push_back({{"id", q2}, {"sort", x["sortId"]}, {"score", x["score"]}, {"group", entry(x, "exclusiveGroupId")}, {"must", entry(x, "essential")}, {"text", entry(x["packedRune"], "description")}, {"runes", entry(x["packedRune"], "runes")}}); r.push_back({{"id", k}, {"season", id}, {"season_code", entry(s, "seasonCode")}, {"name", entry(st, "levelName")}, {"code", entry(st, "levelCode")}, {"level", entry(st, "levelId")}, {"runes", runes}}); } return {{"contracts", r}}; } // Past Contingency Contract stages and all contracts
  if (op == "level") { StageRef ref; bool no; O level = levelOf(q.at("stage"), ref, no); J info; if (ref.stage) info = toJson(ref.stage, 2); return {{"stage", info}, {"level", toJson(level, 12)}}; }
  if (op == "table") { static const std::map<std::string, const char*> T_ = {{"character", "Torappu.CharacterDB"}, {"skill", "Torappu.SkillDB"}, {"enemy", "Torappu.EnemyDB"}, {"range", "Torappu.RangeDB"}, {"token", "Torappu.TokenDB"}, {"equip", "Torappu.BattleUniEquipDB"}}; auto it = T_.find(q.at("name")); if (it == T_.end()) fail("no such table"); O d = table(it->second); if (q.contains("key")) d = call(d, "get_Item", {str(q["key"].get<std::string>())}); return {{"data", toJson(d, q.value("depth", 12))}}; }
  if (op == "text") { // Read a text asset; story: dialogue scripts used in battle, found by script name
    O p = str(q.contains("story") ? q["story"] : q.at("path")); if (q.contains("story")) p = scall("Torappu.Battle.ResourceRouter", "GetStoryPath", {p}); K k = cls("Torappu.Resource.ResourceManager"); M load = nullptr; void* i = nullptr; for (M m; !load && (m = class_get_methods(k, &i));) { char* t = type_get_name(method_get_return_type(m)); if (!strcmp(method_get_name(m), "Load") && !strcmp(t, "UnityEngine.Object")) load = m; ::free(t); }
    O t = load ? inv(load, nullptr, {p}) : nullptr; if (!t) fail("no such text %s", text(p).c_str()); return {{"path", text(p)}, {"text", text(call(t, "get_text"))}}; }
  fail("unknown command %s", op.c_str());
}
