// SPDX-License-Identifier: GPL-3.0-or-later
#pragma once

#include <nlohmann/json.hpp>
#include <cstdint>
#include <filesystem>
#include <fstream>
#include <map>
#include <string>
#include <vector>

namespace observer::trace {
using Json = nlohmann::json;
namespace fs = std::filesystem;

std::string hex_word(uint64_t word, unsigned digits = 16);
std::string rva(uintptr_t address);
std::string fingerprint(const Json& value);
Json read_script(const fs::path& name);

// Array indices are the native observation order. Only JSON object keys
// use nlohmann's canonical lexicographic order for hashing.
struct TickStart {
    Json entities = Json::array();
    Json entity_fields = Json::array();
    Json state = Json::object();
};

class Recording {
    fs::path target;
    std::ofstream output;
    Json first, current;
    Json inputs = Json::array();
    Json window_before, rng_before;
    size_t window_start = 0;
    bool window_open = false;
    bool after_on_tick = false;
    const Json script;
    size_t next_input = 0;
    uint64_t tick = 0;
    std::streampos digest_position{};

public:
    Recording(const fs::path& target, const Json& script, std::string build,
              std::string origin, const Json& initial);
    void begin(TickStart start);
    const Json* next_command();
    size_t event(Json entry);
    void result(size_t index, const char* key, Json value);
    void subsystem(const char* name);
    void begin_check_window(Json state, Json streams);
    void end_check_window(const Json& state, const Json& streams);
    void after_on_tick_return() { after_on_tick = true; }
    void end(const Json& streams = nullptr);
    void finish(int game_result, Json rng_end = nullptr);
    uint64_t tick_number() const { return tick; }
};

// Store real visits separately from metadata. A method listed in a vtable
// is not evidence it was called.
struct Execution {
    std::map<uintptr_t, uint64_t> counts;
    std::map<uintptr_t, uint64_t> delegate_targets;
    std::map<uintptr_t, std::string> profiled_names;
    std::map<uintptr_t, std::string> delegate_names;
    std::map<std::pair<std::string, std::string>, std::vector<std::string>> delegate_edges;
    void delegate(uintptr_t target, const std::string& caller, const std::string& site);
    void save(const fs::path& directory, const Json& identity, const std::string& source) const;
};
void save_json(const fs::path& file, const Json& data);
} // namespace observer::trace
