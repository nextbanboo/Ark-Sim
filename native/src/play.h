#pragma once
#include "trace/il2cpp_runtime.h"
#include <nlohmann/json.hpp>
void playHooks();                              // Attach the hooks for recording and for carrying out plans (once per process)
void playStart(const nlohmann::json& job);     // What to play next
bool playBegan(); bool playDone(); nlohmann::json playResult();
void battleReady(ark::il2cpp::Runtime& rt);    // First frame of the battle: check the screen size, trim the main loop, fix the time per frame
