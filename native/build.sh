#!/bin/bash
# 编译 bin/arksim.exe：需要 mingw-w64 的 g++（Linux、WSL、MSYS2 都行）。第一次先把 third_party.zip 解压到 third_party/
cd "$(dirname "$0")"; set -e
CC=${CC:-x86_64-w64-mingw32-gcc}; CXX=${CXX:-x86_64-w64-mingw32-g++}; M=third_party/minhook; mkdir -p obj/trace bin
for f in $M/src/{buffer,hook,trampoline}.c $M/src/hde/hde64.c; do $CC -O2 -I$M/include -c "$f" -o obj/mh_$(basename "$f" .c).o; done
for f in src/*.cpp src/trace/*.cpp; do o=obj/$(basename "$f" .cpp).o; $CXX -std=c++20 -O1 -g0 -Wno-attributes -Isrc -Isrc/trace -I$M/include -Ithird_party -c "$f" -o "$o" & done; wait
$CXX -static -o bin/arksim.exe obj/*.o -lole32 -lws2_32
ls -la bin/arksim.exe
