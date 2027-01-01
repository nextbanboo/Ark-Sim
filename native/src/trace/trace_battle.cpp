// SPDX-License-Identifier: GPL-3.0-or-later
#include "trace_battle.h"
#include "strict_fields.h"
#include <windows.h>
#include <bit>

namespace observer::trace {
namespace {
struct Grid { int row, col; };
struct Vector3Bits { uint32_t x, y, z; };
enum ExtraKind { Fixed = 100, Components, GridPosition, ObjectRef };

std::vector<void*> references(Runtime& rt, void* array) {
    return strict_reference_array(array, int(rt.array_length(array)));
}
}

Battle::Battle(Runtime& runtime, void* instance)
    : rt(runtime), controller(instance), controller_type(rt.checked_class(controller)),
      entity_type(rt.find("Torappu.Battle","Entity")), unit_type(rt.find("Torappu.Battle","Unit")),
      character_type(rt.find("Torappu.Battle","Character")),
      bobject_type(rt.find("Torappu.Battle","BObject")),
      side(rt.get<int>(controller,"<playerSide>k__BackingField")),
      map(rt.get<void*>(controller,"_map")),
      deck(rt.invoke(rt.method(controller_type,"GetDeck",1,{"Torappu.PlayerSide"}),controller,{&side})) {}

void Battle::reset_seed(int seed, int map_seed) {
    // Controller owns the important/trivial streams and PRD. The map owns
    // a separate stream. Use the game's public setters before tick zero.
    rt.call(controller,"ResetSeed",{&seed});
    if (map_seed) rt.call(map,"ResetSeed",{&map_seed});  // 0: use the one that comes with the stage
}

// The tick scheduler enumerates ObjectManager.m_objects, not allUnits and
// not the cache built during the preceding late pass. Preserve List slots.
std::vector<void*> Battle::objects() {
    auto manager = rt.get<void*>(controller,"m_objectManger");
    auto queue = rt.get<void*>(manager,"m_objects");
    auto list = rt.get<void*>(queue,"m_list");
    return strict_reference_array(rt.get<void*>(list,"_items"), rt.get<int>(list,"_size"));
}

std::vector<void*> Battle::cards() {
    return references(rt,rt.get<void*>(deck,"m_cards"));
}

uint32_t Battle::uid(void* object) {
    return rt.get<uint32_t>(object,"<instanceUid>k__BackingField");
}

void* Battle::character(const std::string& id) {
    for (void* o : objects())
        if (rt.class_assignable(character_type,rt.checked_class(o)) &&
            rt.get<int>(o,"<playerSide>k__BackingField") == side &&
            rt.string(rt.get<void*>(o,"<id>k__BackingField")) == id)
            return o;
    throw std::runtime_error("No deployed operator " + id);
}

bool Battle::deploy(const std::string& id, int row, int col, const std::string& direction) {
    for (auto card : cards()) {
        if (!card) continue;  // unoccupied deck slot
        auto data = rt.get<void*>(card,"m_data");
        if (rt.string(rt.get<void*>(data,"id")) != id) continue;
        auto unique_id = rt.get<uint32_t>(data,"uniqueId");
        Grid pos{row,col};
        void* tile = nullptr;
        if (!rt.unbox<bool>(rt.call(map,"TryGetTile",{&pos,&tile}))) return false;
        auto spawn = rt.method(controller_type,"PlayerOp_Spawn",3);
        int dir = rt.enum_value(rt.class_from_type(rt.method_param(spawn,1)),direction.c_str());
        return rt.unbox<bool>(rt.invoke(spawn,controller,{&unique_id,&dir,tile}));
    }
    throw std::runtime_error("No card for " + id);
}

bool Battle::skill(const std::string& id, const std::string& extra) {
    auto target = character(id);
    return rt.unbox<bool>(rt.call(controller,"PlayerOp_TrigSkill",{target,rt.string_new(extra.c_str())}));
}

bool Battle::withdraw(const std::string& id) {
    return rt.unbox<bool>(rt.call(controller,"PlayerOp_Withdraw",{character(id)}));
}

// Metadata determines which fields exist on the concrete entity type. No
// conversion through the observer's rounded display model or native pointers.
const std::vector<Battle::Field>& Battle::layout(void* type) {
    if (auto it = layouts.find(type); it != layouts.end()) return it->second;
    auto game = GetModuleHandleW(L"GameAssembly.dll");
    auto flags = reinterpret_cast<unsigned(*)(void*)>(GetProcAddress(game,"il2cpp_field_get_flags"));
    auto code = reinterpret_cast<int(*)(void*)>(GetProcAddress(game,"il2cpp_type_get_type"));
    auto is_enum = reinterpret_cast<bool(*)(void*)>(GetProcAddress(game,"il2cpp_class_is_enum"));
    auto enum_type = reinterpret_cast<void*(*)(void*)>(GetProcAddress(game,"il2cpp_class_enum_basetype"));
    auto& fields = layouts[type];
    for (auto klass = type; klass && rt.class_assignable(bobject_type, klass); klass=rt.class_parent(klass)) {
        for (void* iter=nullptr; auto f=rt.class_fields(klass,&iter);) {
            if (flags(f) & 0x10u) continue; // static
            auto field_type = rt.field_type(f);
            int kind = code(field_type);
            unsigned width = 1;
            if (kind == 0x11) {
                auto value = rt.class_from_type(field_type);
                if (is_enum(value)) kind = code(enum_type(value));
                else {
                    auto name = rt.type(field_type);
                    if (name == "Torappu.FP") kind = Fixed;
                    else if (name == "Torappu.GridPosition") kind = GridPosition;
                    else if (name == "UnityEngine.Vector2") { kind=Components; width=2; }
                    else if (name == "UnityEngine.Vector3") { kind=Components; width=3; }
                    else if (name == "UnityEngine.Vector4" || name == "UnityEngine.Color" ||
                             name == "UnityEngine.Quaternion") { kind=Components; width=4; }
                    else continue;
                }
            } else if (kind == 0x12 && rt.class_assignable(bobject_type,rt.class_from_type(field_type))) {
                kind = ObjectRef;
            } else if (kind < 2 || kind > 14) continue;
            fields.push_back({std::string(rt.class_name(klass)) + "." + rt.field_name(f),f,kind,width});
        }
    }
    return fields;
}

Json Battle::raw_fields(void* object) {
    Json out = Json::object();
    for (const auto& field : layout(rt.checked_class(object))) {
        alignas(16) std::array<uint32_t,4> bytes;
        rt.field_get(object, field.info, bytes.data());
        auto& v = out[field.name];
        switch (field.kind) {
            case 2: v = strict_bytes<uint8_t>(bytes.data()) != 0; break;
            case 3: case 7: v = strict_bytes<uint16_t>(bytes.data()); break;
            case 4: v = strict_bytes<int8_t>(bytes.data()); break;
            case 5: v = strict_bytes<uint8_t>(bytes.data()); break;
            case 6: v = strict_bytes<int16_t>(bytes.data()); break;
            case 8: v = strict_bytes<int32_t>(bytes.data()); break;
            case 9: v = bytes[0]; break;
            case 10: case Fixed: v = strict_bytes<int64_t>(bytes.data()); break;
            case 11: v = strict_bytes<uint64_t>(bytes.data()); break;
            case 12: v = hex_word(bytes[0],8); break;
            case 13: v = hex_word(strict_bytes<uint64_t>(bytes.data())); break;
            case 14: case ObjectRef: {
                auto p = strict_bytes<void*>(bytes.data());
                if (p) v = field.kind == 14 ? Json(rt.string(p)) : Json(uid(p));
                break;
            }
            case GridPosition: {
                auto pos = strict_bytes<Grid>(bytes.data());
                v = {pos.row,pos.col};
                break;
            }
            case Components:
                v = Json::array();
                for (unsigned i=0;i<field.width;++i) v.push_back(hex_word(bytes[i],8));
                break;
        }
    }
    return out;
}

void* Battle::rng_source(const char* name) {
    auto wrapper = rt.static_value<void*>(controller_type,name);
    return rt.get<void*>(wrapper,"m_random");
}

Json Battle::random_state(void* source) {
    // Torappu.LegacyRandom, dump.cs:1449200-1449202. Keep slot 0 as well.
    Json words = Json::array({hex_word(rt.get<uint32_t>(source,"inext")),
                              hex_word(rt.get<uint32_t>(source,"inextp"))});
    auto seeds = rt.get<void*>(source,"SeedArray");
    const size_t n = rt.array_length(seeds);
    for (size_t i=0;i<n;++i) words.push_back(hex_word(strict_bytes<uint32_t>(seeds,0x20+4*i)));
    return words;
}

std::string Battle::stream(void* source) {
    if (source == rng_source("s_randomImp")) return "important";
    if (source == rng_source("s_randomTrivial")) return "trivial";
    if (source == rt.get<void*>(rt.get<void*>(map,"m_randomWrapper"),"m_random")) return "map";
    return "other";
}

Json Battle::random_streams() {
    return {{"important",random_state(rng_source("s_randomImp"))},
            {"trivial",random_state(rng_source("s_randomTrivial"))},
            {"map",random_state(rt.get<void*>(rt.get<void*>(map,"m_randomWrapper"),"m_random"))}};
}

Json Battle::observable_state() {
    auto s = snapshot();
    return {{"state",std::move(s.state)},{"entities",std::move(s.entities)},
            {"entity_fields",std::move(s.entity_fields)}};
}

Json Battle::initial(const TickStart& start) {
    auto lineup = Json::array();
    for (auto card : cards()) {
        if (!card) { lineup.push_back(nullptr); continue; }
        auto data = rt.get<void*>(card,"m_data");
        lineup.push_back({{"id",rt.string(rt.get<void*>(data,"id"))},
                          {"uid",rt.get<uint32_t>(data,"uniqueId")},{"level",rt.get<int>(data,"level")},
                          {"evolve",rt.get<int>(data,"evolvePhase")},{"potential",rt.get<int>(data,"potentialRank")},
                          {"favor_phase",rt.get<int>(data,"favorBattlePhase")},
                          {"skill_index",rt.get<int>(data,"mainSkillIndex")}});
    }
    auto initial = random_streams();
    initial["state"] = start.state;
    initial["entities"] = start.entity_fields;
    initial["deck"] = lineup;
    initial["level"] = rt.string(rt.get<void*>(controller,"<levelId>k__BackingField"));
    initial["seed"] = rt.unbox<int>(rt.call(controller,"get_randomSeed"));
    return initial;
}

Json Battle::event_object(void* object) {
    auto klass = rt.checked_class(object);
    Json result = {{"type",rt.klass_name(klass)},{"uid",uid(object)}};
    if (rt.class_assignable(entity_type,klass))
        result["id"] = rt.string(rt.get<void*>(object,"<id>k__BackingField"));
    return result;
}

TickStart Battle::snapshot() {
    TickStart start;
    start.state = {{"frame",rt.static_value<uint32_t>(controller_type,"s_fixedFrameCnt")},
                   {"time",rt.static_value<int64_t>(controller_type,"s_fixedPlayTime")},
                   {"time_float",hex_word(rt.static_value<uint32_t>(controller_type,"s_fixedPlayTimeFloat"),8)},
                   {"delta",rt.static_value<int64_t>(controller_type,"s_deltaPlayTimeFP")},
                   {"cost",rt.unbox<int>(rt.call(controller,"GetCost",{&side}))},
                   {"life",rt.unbox<int>(rt.call(controller,"GetLifePoint",{&side}))},
                   {"side",side}};
    for (auto object : objects()) {
        auto klass = rt.checked_class(object);
        auto row = event_object(object);
        start.entities.push_back(std::to_string(uid(object)));
        row["fields"] = raw_fields(object);
        if (rt.class_assignable(entity_type,klass)) {
            // The game's ordinary public API returns FP. Do not interpret
            // internal storage for this value.
            row["sp"] = rt.unbox<int64_t>(rt.call(object,"get_sp"));
        }
        if (rt.class_assignable(unit_type,klass)) {
            auto pos = rt.unbox<Vector3Bits>(rt.call(object,"get_worldPosition"));
            row["position"] = {hex_word(pos.x,8),hex_word(pos.y,8),hex_word(pos.z,8)};
        }
        start.entity_fields.push_back(std::move(row));
    }
    return start;
}
} // namespace observer::trace
