# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-18

## Missä ollaan
1 minuutin kynttilä on nyt `Candle`-record:
- `record Candle(DateTimeOffset StartMinute, decimal Open, decimal High, decimal Low, decimal Close)`.
- Tila on yhdessä muuttujassa `Candle? candle`. High, Low ja Close päivitetään `with`-kopiolla.
- Vajaat kynttilät hylätään: yhteyden avautuessa `candle = null`, ja `bool firstCandle` estää ensimmäisen (vajaan) kynttilän tulostuksen.

## Testattu käsin
- Käynnistys: ensimmäinen vajaa kynttilä ohitetaan, ja ensimmäinen täysi tulostuu minuutin vaihtuessa. ✅
- Yhteyskatko: katkon aikana kesken jäänyt ja katkon jälkeinen ensimmäinen kynttilä hylätään. ✅

## Seuraavan session tehtävä (~1 h)
**PostgreSQL pystyyn** (README:n kohta "Store candles in PostgreSQL"):
- `docker-compose.yml`, joka käynnistää PostgreSQL:n. Ei vielä C#:ia.
- Luo `candles`-taulu käsin SQL:llä ja lisää yksi rivi käsin.
- Mieti ensin: mitkä SQL-sarakkeet ja -tyypit vastaavat `Candle`-recordin kenttiä? Mikä sarake estää saman minuutin tallentumisen kahdesti?
