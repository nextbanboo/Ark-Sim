"""Output language: English by default, Chinese with --lang zh on any script or ARKSIM_LANG=zh in the environment. The engine process inherits it."""
import os
import sys

for i, a in enumerate(sys.argv):
    if a == "--lang" and i + 1 < len(sys.argv):
        os.environ["ARKSIM_LANG"] = sys.argv[i + 1]
        del sys.argv[i:i + 2]
        break
    if a.startswith("--lang="):
        os.environ["ARKSIM_LANG"] = a[7:]
        del sys.argv[i]
        break
EN = not os.environ.get("ARKSIM_LANG", "").lower().startswith("zh")
LIST, COMMA, SEMI, COLON = (", ", ", ", "; ", ": ") if EN else ("、", "，", "；", "：")
