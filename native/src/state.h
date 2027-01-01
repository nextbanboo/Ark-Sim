#pragma once
#include <cstddef>
#include <cstdint>
// 存档 / 读档：把整个进程（除了几个空闲线程的栈）恢复到存档那一刻。
// 同一关同一编队试很多方案时，不用重新加载，也不用重打相同的开头。
void stateInit();                 // 引擎加载之前调用一次
int stateSave();                  // 在主线程上存一档，返回档号；之后读这个档时，会从这里再返回一次，返回值是 -1 - 档号；存不成返回 -1000
void stateLoad(int);              // 读档，不再返回；如果返回了，说明读不成，要走正常流程
void stateDrop();                 // 全部存档作废，恢复正常运行
int stateCount();
struct StateInfo { size_t regions, protectedBytes, savedBytes, faults; double saveMs, loadMs; };
StateInfo stateInfo();
void stateCloseNow(bool on);      // 存着档的时候，关句柄会推迟到存档作废；自己刚打开、存档里肯定没有的文件，用它马上关掉，不然改不了名
char* stateKeep(size_t bytes);    // 要一块不随读档倒退的内存
char* stateReserve(size_t bytes); // 同上，先只占地址，要用多少再 stateGrow
void stateGrow(char* base, size_t& cap, size_t want);
void stateTouch(void* p, size_t n); // 系统内核要往这里写：先放开，不然会直接失败
