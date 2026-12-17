#!/bin/sh
set -e

RIMWORLD_DIR=~/.steam/steam/steamapps/common/RimWorld

./build.sh
mkdir -p $RIMWORLD_DIR/Mods/BigS.ChopMatureTrees
cp -r ./About ./Assemblies ./Patches $RIMWORLD_DIR/Mods/BigS.ChopMatureTrees
steam-run $RIMWORLD_DIR/RimWorld -quicktest
