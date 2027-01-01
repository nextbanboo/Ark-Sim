// SPDX-License-Identifier: GPL-3.0-or-later
#pragma once
#include "trace_record.h"
#include "il2cpp_runtime.h"
#include <array>
#include <unordered_map>

namespace observer::trace {
using Runtime = ark::il2cpp::Runtime;

// One instance per battle on Unity's game thread. No pointers enter the JSON.
class Battle {
    friend class RangerProbe;
    Runtime& rt;
    void* controller;
    void* controller_type;
    void* entity_type;
    void* unit_type;
    void* character_type;
    void* bobject_type;
    int side;
    void* map;
    void* deck;
    struct Field {
        std::string name;
        void* info;
        int kind;
        unsigned width;
    };
    std::unordered_map<void*,std::vector<Field>> layouts;
    const std::vector<Field>& layout(void* type);
    Json raw_fields(void* object);
    void* character(const std::string& id);
    std::vector<void*> objects();
    std::vector<void*> cards();
    void* rng_source(const char* name);
    uint32_t uid(void* o);
public:
    Battle(Runtime& runtime, void* controller);
    void reset_seed(int seed, int map_seed);
    Json initial(const TickStart& start);
    TickStart snapshot();
    Json random_state(void* source);
    Json random_streams();
    Json observable_state();
    std::string stream(void* source);
    Json event_object(void* object);
    bool deploy(const std::string& id, int row, int col, const std::string& direction);
    bool skill(const std::string& id, const std::string& extra);
    bool withdraw(const std::string& id);
};
} // namespace observer::trace
