# Seuraava sessio: tästä jatketaan

Päivitetty: 2026-12-19

## Missä ollaan
- PostgreSQL 18 pyörii Dockerissa (`docker-compose.yml`). Käyttäjä ja salasana ovat `.env`-tiedostossa, tietokannan nimi on `crypto`.
- `candles`-taulu on luotu käsin: `product_id`, `start_minute`, `open`, `high`, `low`, `close`. Kaikki ovat `NOT NULL`, ja pääavain on `(product_id, start_minute)`.
- C#-ohjelma ei vielä tallenna mitään tietokantaan.

## Käynnistys
- `docker compose up -d`
- `docker compose exec postgres psql -U <käyttäjä> -d crypto`

## Päätetty
Jos kynttilä on jo taulussa, se ohitetaan (`ON CONFLICT DO NOTHING`), siitä kirjoitetaan lokiin ja ohjelma jatkaa.

## Seuraavan session tehtävä (~1 h)
**Kynttilän tallennus C#:sta** (README:n kohta "Store candles in PostgreSQL"):
- Lisää `ProductId` `Candle`-recordiin.
- Asenna `Npgsql`-kirjasto ja tallenna valmis kynttilä tauluun.
- Mieti ensin: missä kohdassa koodia kynttilä on valmis tallennettavaksi? Mistä ohjelma saa salasanan, jos sitä ei kirjoiteta koodiin?
