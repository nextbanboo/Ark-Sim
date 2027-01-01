// SPDX-License-Identifier: GPL-3.0-or-later
#include "trace_record.h"
#include "version.h"
#include <algorithm>
#include <charconv>
#include <stdexcept>

namespace observer::trace {
std::string hex_word(uint64_t word, unsigned digits) {
    constexpr char symbols[] = "0123456789abcdef";
    std::string out(digits, '0');
    while (digits) {
        out[--digits] = symbols[word & 15];
        word >>= 4;
    }
    return out;
}

std::string rva(uintptr_t address) {
    char buffer[2 * sizeof(address)];
    auto end = std::to_chars(buffer, buffer + sizeof(buffer), address, 16).ptr;
    return "0x" + std::string(buffer, end);
}

std::string fingerprint(const Json& value) {
    const auto bytes = value.dump();
    return sha256_bytes(bytes);
}

Json read_script(const fs::path& file) {
    std::ifstream in(file, std::ios::binary);
    return Json::parse(in, [](int, Json::parse_event_t e, Json& value) {
        if (e == Json::parse_event_t::value && value.is_number_float())
            throw std::invalid_argument("Trace inputs require integer or bit values");
        return true;
    });
}

Recording::Recording(const fs::path& path, const Json& commands, std::string build,
                     std::string origin, const Json& initial)
    : target(path), script(commands.at("inputs")) {
    fs::create_directories(path.parent_path());
    output.exceptions(std::ios::failbit | std::ios::badbit);
    output.open(fs::path(path).concat(".part"), std::ios::binary);
    first = {{"schema", "arksim-export-v1"}, {"origin", origin}, {"build", build},
             {"stage", commands.at("stage")}, {"initial_state", initial},
             {"initial_state_sha256", fingerprint(initial)}};
}

void Recording::begin(TickStart start) {
    after_on_tick = false;
    current = {{"tick", tick}, {"entities", std::move(start.entities)},
               {"entity_fields", std::move(start.entity_fields)}, {"state", std::move(start.state)},
               {"subsystems", Json::array()}, {"events", Json::array()}};
}

const Json* Recording::next_command() {
    if (next_input == script.size() || script.at(next_input).at("tick") != tick) return nullptr;
    const auto& payload = script.at(next_input++).at("payload");
    const auto index = event({{"kind", "input"}, {"tick", tick}, {"payload", payload}});
    inputs.push_back(current.at("events").at(index));
    return &payload;
}

size_t Recording::event(Json entry) {
    auto& events = current.at("events");
    const size_t index = events.size();
    entry["seq"] = index;
    if (after_on_tick) entry["phase"] = "after_on_tick";
    events.push_back(std::move(entry));
    return index;
}

void Recording::result(size_t index, const char* key, Json value) {
    current.at("events").at(index)[key] = std::move(value);
}

void Recording::subsystem(const char* name) {
    current.at("subsystems").push_back(name);
}

// Evidence from the two ordinary OnTick neighbours. The checker itself
// is never subscribed to. An unmatched boundary is unknown, never false.
void Recording::begin_check_window(Json state, Json streams) {
    window_before = std::move(state);
    rng_before = std::move(streams);
    window_start = current.at("events").size();
    window_open = true;
    current["subsystem_checks"] = {{"ClientAntiCheatChecker.OnFixedUpdate",{
        {"call_site","0x6634ee"},{"left_return","0x6634d8"},{"executed",nullptr}}}};
}

void Recording::end_check_window(const Json& state, const Json& streams) {
    if (!window_open) return;
    constexpr auto name = "ClientAntiCheatChecker.OnFixedUpdate";
    subsystem(name);
    auto& check = current.at("subsystem_checks").at(name);
    check["right_return"] = "0x66354b";
    check["executed"] = true;
    check["evidence"] = "adjacent_calls";
    check["state_before_sha256"] = fingerprint(window_before);
    check["state_after_sha256"] = fingerprint(state);
    check["state_changed"] = window_before != state;
    if (state != window_before) check["state_diff"] = Json::diff(window_before,state);
    check["rng_changed"] = Json::array();
    for (const auto& [stream, words] : streams.items())
        if (words != rng_before.at(stream)) check["rng_changed"].push_back(stream);
    unsigned draws = 0, calls = 0;
    auto& events = current.at("events");
    for (size_t i=window_start;i<events.size();++i) {
        auto& e = events.at(i);
        const bool draw = e.at("kind") == "rng";
        if (!draw && e.at("kind") != "rng_call") continue;
        e["window"] = name;
        ++calls;
        draws += draw;
    }
    check["rng_calls"] = calls;
    check["rng_draws"] = draws;
    window_open = false;
}

void Recording::end(const Json& streams) {
    window_open = false;
    for (const auto& [name,state] : streams.items())
        current["rng_after"][name] = fingerprint(state);
    // One line per logical tick, including tick 0. The input hash covers
    // actually issued events, including their seq, which is only known at EOF.
    if (!tick) {
        first["input_sha256"] = std::string(64, '0');
        current["header"] = std::move(first);
        const auto line = current.dump();
        constexpr std::string_view key = "\"input_sha256\":\"";
        digest_position = line.find(key) + key.size();
        output << line;
    } else {
        output << current.dump();
    }
    output << '\n';
    ++tick;
}

void Recording::finish(int game_result, Json rng_end) {
    if (!tick || next_input != script.size())
        throw std::runtime_error("Trace ended before all scripted commands were issued");
    // Append completion data to the last row, without inventing a final tick.
    output.seekp(-2, std::ios::end);
    Json end = {{"tick_count",tick},{"result",game_result},{"complete",true}};
    if (!rng_end.is_null()) end["rng"] = std::move(rng_end);
    output << ",\"end\":" << end.dump() << "}\n";
    output.seekp(digest_position);
    output << fingerprint(inputs);
    output.close();
    fs::rename(fs::path(target).concat(".part"), target);
}

void save_json(const fs::path& file, const Json& data) {
    std::ofstream out;
    out.exceptions(std::ios::badbit | std::ios::failbit);
    out.open(file, std::ios::binary);
    out << data.dump() << '\n';
    out.close();
}

void Execution::delegate(uintptr_t address, const std::string& caller, const std::string& site) {
    ++delegate_targets[address];
    auto& targets = delegate_edges[{caller,site}];
    auto id = rva(address);
    if (std::find(targets.begin(), targets.end(), id) == targets.end()) targets.push_back(id);
}

void Execution::save(const fs::path& directory, const Json& identity, const std::string& source) const {
    fs::create_directories(directory);
    auto methods = identity, delegates = identity;
    methods["source"] = source;
    methods["methods"] = Json::array();
    methods["counts"] = Json::object();
    methods["entry_profile"] = Json::object();
    for (const auto& [address,name] : profiled_names)
        methods["entry_profile"][rva(address)] = {{"name",name},{"count",counts.at(address)}};
    for (auto [address, count] : counts) {
        auto id = rva(address);
        methods["methods"].push_back(id);
        methods["counts"][id] = count;
    }
    delegates["targets"] = Json::array();
    delegates["edges"] = Json::array();
    delegates["source"] = delegate_names.empty() ? source : "delegate_construction";
    for (auto [address, count] : delegate_targets) {
        Json target = {{"rva",rva(address)},{"observations",count}};
        if (auto it=delegate_names.find(address);it!=delegate_names.end()) target["method"] = it->second;
        if (profiled_names.contains(address)) target["entry_count"] = counts.at(address);
        delegates["targets"].push_back(std::move(target));
    }
    for (const auto& [key, targets] : delegate_edges)
        delegates["edges"].push_back({{"caller", key.first}, {"site", key.second}, {"targets", targets}});
    save_json(directory / "delegate_targets.json", delegates);
    save_json(directory / ("executed_set_" + identity.at("stage").get<std::string>() + ".json"), methods);
}
} // namespace observer::trace
