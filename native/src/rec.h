#pragma once
#include <string>
void sessionStart(const std::string& job, const std::string& out); // Task file (same format as recording tasks) and output file (empty = play only and just report the result)
bool recordDone();
