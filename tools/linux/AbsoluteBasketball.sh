#!/bin/sh
# Abre o Absolute Basketball no Linux (dois cliques ou ./AbsoluteBasketball.sh no terminal).
# Para jogar online pela Steam, deixe a Steam aberta antes.
cd "$(dirname "$0")" || exit 1
chmod +x ./AbsoluteBasketball.x86_64 2>/dev/null
exec ./AbsoluteBasketball.x86_64 "$@"
