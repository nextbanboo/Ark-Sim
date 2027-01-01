// SPDX-License-Identifier: GPL-3.0-or-later
#pragma once
#include "trace_record.h"

namespace observer::trace {
// Called from the game thread before entering the original logical step.
// Resolving the card/unit again for each command handles redeployment.
template<class Battle> void submit_inputs(Recording& run, Battle& battle) {
    while (auto* p = run.next_command()) {
        const auto& command = *p;
        const auto& op = command.at("op");
        auto unit = command.at("unit").get<std::string>();
        bool accepted;
        if (op == "deploy") {
            accepted = battle.deploy(unit, command.at("row").get<int>(), command.at("col").get<int>(),
                                     command.at("direction").get<std::string>());
        } else if (op == "skill") {
            accepted = battle.skill(unit, command.at("extra").get<std::string>());
        } else if (op == "withdraw") {
            accepted = battle.withdraw(unit);
        } else {
            throw std::invalid_argument("Unknown player operation: " + op.dump());
        }
        if (!accepted)
            throw std::runtime_error("Rejected input at tick " + std::to_string(run.tick_number()) +
                                     ": " + command.dump());
    }
}
} // namespace observer::trace
