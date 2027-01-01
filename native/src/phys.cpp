// 2D 物理提速。原版每一步都把挨着的碰撞体两两配对、排序、逐个去查要不要管；几十只怪挤在一起时，配出来的几乎全是最后被丢掉的，占掉一半时间。
// 1. 配对时就先问引擎自己的规则"这两个要不要管"，不要的不进表。规则没变，只是问得早。
// 2. 攻击范围的触发器，只有光环、投射物这类挂了 OnTrigger 脚本的才需要接触事件；普通单位索敌用的是现查现算（Physics2D.Overlap…），不看接触。
//    所以没人听的攻击范围换到一个谁都不碰的层。代码里没有任何地方用到 RANGE 层（Torappu.Battle.Layers 里就没有它）。
#include "il2.h"
#include "host.h"
#include <map>
using namespace il2;
constexpr uint32_t QUERY_CALLBACK = 0xb72a60; // UnityPlayer 2021.3.39f1 里的 b2BroadPhase::QueryCallback；prepare.py 核对过文件哈希
constexpr int RANGE = 12, NOBODY = 26;        // 26 是 SDK 层，和战斗用的各层都不碰
static bool (*oPair)(char*, int);
static bool myPair(char* world, int id) { // world：b2ContactManager，开头就是 b2BroadPhase
  int me = *(int*)(world + 0x70); if (id == me) return true; char* nodes = *(char**)(world + 8); auto fixture = [&](int i) { return *(char**)(*(char**)(nodes + i * 40 + 0x10) + 0x10); };
  char *a = fixture(id < me ? id : me), *b = fixture(id < me ? me : id), *x = *(char**)(a + 0x20), *y = *(char**)(b + 0x20); if (x == y || (!*(int*)x && !*(int*)y)) return true; // 同一个刚体，或者两个都不会动
  char* rule = *(char**)(world + 0x80); if (rule && !(*(bool (***)(void*, void*, void*))rule)[1](rule, a, b)) return true; return oPair(world, id);
}
static bool listens(O go) { // 物体上有没有接收碰撞、触发消息的脚本
  static std::map<K, bool> known; static O ty = keep(type_get_object(class_get_type(cls("UnityEngine.MonoBehaviour")))); static M get = mth(cls("UnityEngine.GameObject"), "GetComponents", 1, "System.Type"); O a = inv(get, go, {ty});
  for (uint32_t i = 0; a && i < array_length(a); i++) { O c = ((O*)((char*)a + 32))[i]; if (!c) continue; K k = object_get_class(c); auto [it, fresh] = known.insert({k, false}); if (fresh) for (const char* n : {"OnTriggerEnter2D", "OnTriggerExit2D", "OnTriggerStay2D", "OnCollisionEnter2D", "OnCollisionExit2D", "OnCollisionStay2D"}) it->second |= tryMth(k, n, 1) || tryMth(k, n, 0); if (it->second) return true; } return false;
}
static void (*oRange)(O, void*, M); static void myRange(O self, void* options, M m) {
  oRange(self, options, m); static size_t at = field_get_offset(fld(cls("Torappu.Battle.PhysicsRange"), "m_originColliders")); static M go = mth(cls("UnityEngine.Component"), "get_gameObject", 0), body = mth(cls("UnityEngine.Collider2D"), "get_attachedRigidbody", 0), layer = mth(cls("UnityEngine.GameObject"), "get_layer", 0), set = mth(cls("UnityEngine.GameObject"), "set_layer", 1);
  O a = *(O*)((char*)self + at); for (uint32_t i = 0; a && i < array_length(a); i++) { O c = ((O*)((char*)a + 32))[i]; if (!c || !*(void**)((char*)c + 16)) continue; O g = inv(go, c, {}); if (unbox<int>(inv(layer, g, {})) != RANGE || listens(g)) continue; O r = inv(body, c, {}); if (r && listens(inv(go, r, {}))) continue; int to = NOBODY; inv(set, g, {&to}); }
}
void lessContacts() { oPair = (bool (*)(char*, int))hookAddr((char*)UP + QUERY_CALLBACK, (void*)&myPair, "b2BroadPhase::QueryCallback"); oRange = (void (*)(O, void*, M))hookM("Torappu.Battle.PhysicsRange", "OnInit", 1, (void*)&myRange); }
