#pragma once
#include "il2.h"
#include <nlohmann/json.hpp>
nlohmann::json toJson(O o, int depth);          // Any data object to JSON
nlohmann::json query(const nlohmann::json& q);       // operators / stages / level / table
