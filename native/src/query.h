#pragma once
#include "il2.h"
#include <nlohmann/json.hpp>
nlohmann::json toJson(O o, int depth);          // 任意数据对象 → JSON
nlohmann::json query(const nlohmann::json& q);       // operators / stages / level / table
