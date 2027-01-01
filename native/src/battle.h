#pragma once
#include "il2.h"
#include <nlohmann/json.hpp>
#include <string>
struct StageRef { O stage = nullptr, contract = nullptr, level = nullptr; }; // 普通关卡或往期合约关卡的数据（都没有就是直接写的地图文件），和地图文件名
StageRef findStage(const std::string& id);
O levelOf(const std::string& stage, StageRef& ref, bool& noScene); // 关卡数据。ref 也一并填好；noScene：这张图没有自己的场景
O contractSeasons();                                     // 危机合约往期数据：赛季 → 关卡 → 词条
nlohmann::json prepareBattle(const nlohmann::json& job); // 按方案配好关卡、编队、词条，交给原版 BattleLoader；返回要附在结果里的东西（实际生效的词条和总分）
