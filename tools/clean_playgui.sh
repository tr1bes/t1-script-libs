#!/bin/sh
# Removes our test objects from play.gui.cs, which the game writes from the live play
# screen when it exits and reloads on startup. Close the game first, or it writes them back.
#   sh tools/clean_playgui.sh "C:/retro_141_tribes - Copy/config/play.gui.cs"
f="$1"; cp "$f" "$f.bak"
awk '/^\tinstant .* "(HudProbe|FrameProbe|ConfirmBox|MenuBox|Toast|Scoreboard|HudKit|MyHud)[A-Za-z0-9]*" \{/ {skip=1}
skip { if ($0 ~ /^\t\};/) {skip=0}; next } {print}' "$f.bak" > "$f"
echo "removed $(( $(grep -c '^	instant ' "$f.bak") - $(grep -c '^	instant ' "$f") )) objects; backup at $f.bak"
