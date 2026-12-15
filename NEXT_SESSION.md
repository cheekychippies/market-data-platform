# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-15

## Missä ollaan
README:n kohta **"Reconnect on dropped connection"** on valmis:
- Ulompi silmukka luo jokaiselle yritykselle uuden `ClientWebSocket`in, `try/catch` on silmukan sisällä ja `Task.Delay(1000)` ennen uutta yritystä.
- `catch (WebSocketException)` = verkkovirhe, `catch (OperationCanceledException)` = aikakatkaisu.
- Jokaisella `ReceiveAsync`illa on oma `CancellationTokenSource` + `CancelAfter(5 s)`.
- Tilattu `heartbeat`-kanava, joten hiljainen markkina ei laukaise aikakatkaisua.

## Testattu käsin
- Väärä URL: `Unable to connect…` kerran sekunnissa. ✅
- Wifi pois kesken ajon: `Aikakatkaisu` noin 5 s:n kuluttua, sitten uudet yhteysyritykset. ✅
- Wifi takaisin: yhteys palautuu ja hinnat jatkuvat itsestään. ✅

## Seuraavan session tehtävä (~1 h)
1. **Exponential backoff:** odotus kasvaa 1 s → 2 s → 4 s → … (yläraja, esim. 30 s) ja palautuu 1 sekuntiin, kun yhteys onnistuu. Mieti ensin: missä muuttuja asuu (silmukan sisällä vai ulkona?) ja missä kohdassa se nollataan.
2. **`error`-viestien tulostus:** Coinbasen `{"type":"error","message":...}` katoaa nyt hiljaa tyyppisuodattimeen. Tulosta ne aina.
