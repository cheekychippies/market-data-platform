# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-18

## Missä ollaan
1 minuutin kynttilä toimii muistissa:
- `Ticker`-recordissa on `DateTimeOffset Time`, ja kaupan aika pyöristetään minuuttiin (`tradeMinute`, sekunnit nollaksi).
- Kynttilän tila on viidessä muuttujassa `waiterMs`:n vieressä (`candleMin`, `open`, `high`, `low`, `close`), joten se säilyy yhteyskatkon yli.
- `if / else if / else`: ei kynttilää → aloita, uusi minuutti → tulosta vanha ja aloita uusi, sama minuutti → päivitä High, Low ja Close.

## Testattu käsin
- Noin 15 minuuttia ajoa: Open, High, Low ja Close eroavat toisistaan, ja seuraavan kynttilän Open on lähellä edellisen Closea. ✅

## Seuraavan session tehtävä (~1 h)
**`Candle`-record** (valmistelua README:n kohdalle "Store candles in PostgreSQL"):
- Kokoa viisi erillistä muuttujaa yhdeksi recordiksi, samaan tapaan kuin `Ticker`.
- Mieti ensin: ohjelma käynnistyy kesken minuutin, joten ensimmäinen kynttilä on vajaa. Mitä sille pitäisi tehdä, ja miksi?
