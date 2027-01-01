#pragma once
#include <nlohmann/json.hpp>
#include <string>
extern bool recording;                      // 这个进程是逐帧记录，还是只跑不记
void grabOutput();                          // 把标准输出留给接口
void openJobs();                            // 看环境变量，决定局从哪来
bool nextJob();                             // 取下一局并布好阵；没有了返回 false
void report(const std::string& error);      // 这一局打完了，交结果；同一批里还有方案能接着打的话，读档继续，不再返回
void loadedWith(int seed, bool drew);        // 场上这一局是用哪个种子布置的；drew：开战前就抽过随机数，换种子要重新布置
bool wantFork(int steps);                   // 一批方案里，后面有没有方案和当前方案正好前几步相同；-1 = 开局
nlohmann::json forkNext(int steps);         // 这些方案（连同当前这个）各自的下一步动作
void unFork();                              // 刚才那一档没存成
nlohmann::json forkJob();                   // 读档之后接着打的那个方案
