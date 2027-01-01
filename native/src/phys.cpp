// Faster 2D physics. In every step the original pairs up neighbouring colliders, sorts the pairs and checks each one. With dozens of enemies crowded together almost all pairs are thrown away in the end, costing half of the time.
// 1. Ask the engine's own rule "does this pair matter" while pairing, and leave out those that do not. The rule is the same, just asked earlier.
// 2. Among attack range triggers only those with OnTrigger scripts, such as auras and projectiles, need contact events. Normal units search for targets on the spot (Physics2D.Overlap…) and ignore contacts.
//    So ranges nobody listens to are moved to a layer that touches nothing. No code uses the RANGE layer (Torappu.Battle.Layers does not even have it).
#include "il2.h"
#include "host.h"
#include <map>
using namespace il2;
constexpr uint32_t QUERY_CALLBACK = 0xb72a60; // b2BroadPhase::QueryCallback in UnityPlayer 2021.3.39f1; prepare.py has checked the file hash
constexpr int RANGE = 12, NOBODY = 26;        // 26 is the SDK layer, which touches none of the battle layers
static bool (*oPair)(char*, int);
static bool myPair(char* world, int id) { // world: b2ContactManager, which starts with b2BroadPhase
  int me = *(int*)(world + 0x70); if (id == me) return true; char* nodes = *(char**)(world + 8); auto fixture = [&](int i) { return *(char**)(*(char**)(nodes + i * 40 + 0x10) + 0x10); };
  char *a = fixture(id < me ? id : me), *b = fixture(id < me ? me : id), *x = *(char**)(a + 0x20), *y = *(char**)(b + 0x20); if (x == y || (!*(int*)x && !*(int*)y)) return true; // The same body, or both unable to move
  char* rule = *(char**)(world + 0x80); if (rule && !(*(bool (***)(void*, void*, void*))rule)[1](rule, a, b)) return true; return oPair(world, id);
}
static bool listens(O go) { // Whether the object has scripts that receive collision or trigger messages
  static std::map<K, bool> known; static O ty = keep(type_get_object(class_get_type(cls("UnityEngine.MonoBehaviour")))); static M get = mth(cls("UnityEngine.GameObject"), "GetComponents", 1, "System.Type"); O a = inv(get, go, {ty});
  for (uint32_t i = 0; a && i < array_length(a); i++) { O c = ((O*)((char*)a + 32))[i]; if (!c) continue; K k = object_get_class(c); auto [it, fresh] = known.insert({k, false}); if (fresh) for (const char* n : {"OnTriggerEnter2D", "OnTriggerExit2D", "OnTriggerStay2D", "OnCollisionEnter2D", "OnCollisionExit2D", "OnCollisionStay2D"}) it->second |= tryMth(k, n, 1) || tryMth(k, n, 0); if (it->second) return true; } return false;
}
static void (*oRange)(O, void*, M); static void myRange(O self, void* options, M m) {
  oRange(self, options, m); static size_t at = field_get_offset(fld(cls("Torappu.Battle.PhysicsRange"), "m_originColliders")); static M go = mth(cls("UnityEngine.Component"), "get_gameObject", 0), body = mth(cls("UnityEngine.Collider2D"), "get_attachedRigidbody", 0), layer = mth(cls("UnityEngine.GameObject"), "get_layer", 0), set = mth(cls("UnityEngine.GameObject"), "set_layer", 1);
  O a = *(O*)((char*)self + at); for (uint32_t i = 0; a && i < array_length(a); i++) { O c = ((O*)((char*)a + 32))[i]; if (!c || !*(void**)((char*)c + 16)) continue; O g = inv(go, c, {}); if (unbox<int>(inv(layer, g, {})) != RANGE || listens(g)) continue; O r = inv(body, c, {}); if (r && listens(inv(go, r, {}))) continue; int to = NOBODY; inv(set, g, {&to}); }
}
void lessContacts() { oPair = (bool (*)(char*, int))hookAddr((char*)UP + QUERY_CALLBACK, (void*)&myPair, "b2BroadPhase::QueryCallback"); oRange = (void (*)(O, void*, M))hookM("Torappu.Battle.PhysicsRange", "OnInit", 1, (void*)&myRange); }
