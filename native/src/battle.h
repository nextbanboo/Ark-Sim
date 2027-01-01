#pragma once
#include "il2.h"
#include <nlohmann/json.hpp>
#include <string>
struct StageRef { O stage = nullptr, contract = nullptr, level = nullptr; }; // Data of a normal or past contract stage (if neither, it is a map file given directly), and the map file name
StageRef findStage(const std::string& id);
O levelOf(const std::string& stage, StageRef& ref, bool& noScene); // Stage data. Fills in ref as well; noScene: this map has no scene of its own
O contractSeasons();                                     // Past Contingency Contract data: season, stage, contract
nlohmann::json prepareBattle(const nlohmann::json& job); // Set up stage, squad and contracts from the plan and hand them to the original BattleLoader; returns what goes along with the result (active contracts and total score)
