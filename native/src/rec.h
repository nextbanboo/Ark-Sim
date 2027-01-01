#pragma once
#include <string>
void sessionStart(const std::string& job, const std::string& out); // 任务文件（和录制任务同格式）、输出文件（空=只跑不记，只报结果）
bool recordDone();
