#pragma once
#include <cstddef>
#include <cstdint>
// Save / restore: bring the whole process (except the stacks of a few idle threads) back to the moment of saving.
// When trying many plans on the same stage with the same squad, neither loading nor shared openings have to be repeated.
void stateInit();                 // Call once before the engine is loaded
int stateSave();                  // Save a snapshot on the main thread and return its number. Restoring it later returns from here once more, with -1 - number; returns -1000 when saving fails
void stateLoad(int);              // Restore; does not return. If it does, the restore was not possible and the normal path must be taken
void stateDrop();                 // Discard all snapshots and run normally again
int stateCount();
struct StateInfo { size_t regions, protectedBytes, savedBytes, faults; double saveMs, loadMs; };
StateInfo stateInfo();
void stateCloseNow(bool on);      // While snapshots are held, closing a handle is postponed until they are discarded. Use this to close a file at once when it was just opened and cannot be in a snapshot, otherwise it cannot be renamed
char* stateKeep(size_t bytes);    // Get a block of memory that is not rewound by a restore
char* stateReserve(size_t bytes); // Same, but only reserve the addresses; call stateGrow as needed
void stateGrow(char* base, size_t& cap, size_t want);
void stateTouch(void* p, size_t n); // The kernel is about to write here: unlock it first, otherwise the call simply fails
