#!/bin/sh
set -e

RIMWORLD_DIR=~/.steam/steam/steamapps/common/RimWorld

./build.sh
cp . $RIMWORLD_DIR/Mods/BigS.ChopMatureTrees -r
steam-run /bin/sh $RIMWORLD_DIR/start_RimWorld.sh -quicktest
