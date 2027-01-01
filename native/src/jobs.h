#pragma once
#include <nlohmann/json.hpp>
#include <string>
extern bool recording;                      // Whether this process records frame by frame or only plays
void grabOutput();                          // Hand stdout over to the interface
void openJobs();                            // Decide from the environment variables where battles come from
bool nextJob();                             // Fetch the next battle and set it up; false when there is none left
void report(const std::string& error);      // This battle is over, hand in the result. If another plan of the batch can continue from here, restore and go on without returning
void loadedWith(int seed, bool drew);        // Which seed the current battle was set up with; drew: random numbers were drawn before the start, so another seed needs a new setup
bool wantFork(int steps);                   // Whether a later plan in the batch shares exactly this many opening steps with the current one; -1 = the opening
nlohmann::json forkNext(int steps);         // The next action of each of these plans (including the current one)
void unFork();                              // The snapshot just now could not be saved
nlohmann::json forkJob();                   // The plan to continue with after a restore
