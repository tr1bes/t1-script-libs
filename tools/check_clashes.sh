#!/bin/sh
# Lists function names that our libraries define and that another script in a Tribes
# install also defines (names are case-insensitive). Run it with the install's root:
#   sh tools/check_clashes.sh "C:/retro_141_tribes - Copy"
# No output means no clashes. Only functions defined at the start of a line are seen.
root="$1"; here="$(cd "$(dirname "$0")/.." && pwd)"
grep -rhoiE "^function +[A-Za-z0-9_:]+" "$here/config/libs" | sed -E 's/^function +//I' | tr 'A-Z' 'a-z' | sort -u > /tmp/t1_ours.txt
grep -rIioE "^\s*function +[A-Za-z0-9_:]+" --include=*.cs --include=*.CS "$root" | grep -vi "/config/libs/" \
  | sed -E 's/^([^:]*):\s*function +/\1 /I' > /tmp/t1_theirs.txt
awk '{print tolower($2)}' /tmp/t1_theirs.txt | sort -u | comm -12 /tmp/t1_ours.txt - | while read f; do grep -i " $f\$" /tmp/t1_theirs.txt; done
