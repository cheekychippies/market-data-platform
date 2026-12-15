# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-16

## Missä ollaan
Uudelleenyhdistäminen on viimeistelty:
- **Exponential backoff:** `waiterMs` asuu ulomman silmukan ulkopuolella, tuplautuu `Task.Delay`n jälkeen (`Math.Min(waiterMs * 2, 30000)`) ja nollautuu 1000:een ticker-lohkossa.
- **Error-viestit:** `Ticker`-recordissa on `string? Message` ja `string? Reason`, ja `type == "error"` tulostetaan.

## Testattu käsin
- Väärä tuote (`BTC-USDx`): kaksi virheriviä per yhteys (yksi per kanava), aikakatkaisu, odotus 1000 → 2000 → 4000. ✅
- Wifi pois ja takaisin: odotus nollautuu 1000:een, kun hinnat palaavat. ✅

## Seuraavan session tehtävä (~1 h)
**1 minuutin kynttilä muistissa** (valmistelua README:n kohdalle "Store candles in PostgreSQL", ei vielä tietokantaa):
- Kerää tickereistä open, high, low ja close yhdelle minuutille.
- Kun minuutti vaihtuu, tulosta valmis kynttilä ja aloita uusi.
- Mieti ensin: mistä aika otetaan (oma kello vai Coinbasen `time`-kenttä) ja miten tunnistat minuutin vaihtumisen?
