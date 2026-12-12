--1
SELECT
    n.id AS narudzba_id,
    k.ime,
    k.prezime,
    COUNT(s.id) AS broj_stavki,
    COALESCE(SUM(s.kolicina * p.cijena), 0) AS ukupan_iznos
FROM narudzba n
JOIN kupac k ON k.id = n.kupac_id
LEFT JOIN stavka_narudzbe s ON s.narudzba_id = n.id
LEFT JOIN proizvod p ON p.id = s.proizvod_id
GROUP BY n.id, k.ime, k.prezime
ORDER BY n.id;

--2
SELECT
    p.naziv,
    kat.naziv AS kategorija,
    SUM(s.kolicina) AS ukupno_prodano
FROM stavka_narudzbe s
JOIN narudzba n ON n.id = s.narudzba_id
JOIN proizvod p ON p.id = s.proizvod_id
JOIN kategorija kat ON kat.id = p.kategorija_id
WHERE n.status <> 'Otkazano'
GROUP BY p.id, p.naziv, kat.naziv
ORDER BY ukupno_prodano DESC
LIMIT 5;

--3
CREATE OR REPLACE FUNCTION smanji_stanje_proizvoda()
RETURNS TRIGGER AS $$
DECLARE
    trenutno_stanje INT;
BEGIN
    SELECT kolicina_na_stanju INTO trenutno_stanje
    FROM proizvod
    WHERE id = NEW.proizvod_id;

    IF trenutno_stanje < NEW.kolicina THEN
        RAISE EXCEPTION 'Nema dovoljno proizvoda na stanju.';
    END IF;

    UPDATE proizvod
    SET kolicina_na_stanju = kolicina_na_stanju - NEW.kolicina
    WHERE id = NEW.proizvod_id;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_smanji_stanje ON stavka_narudzbe;

CREATE TRIGGER trg_smanji_stanje
AFTER INSERT ON stavka_narudzbe
FOR EACH ROW
EXECUTE FUNCTION smanji_stanje_proizvoda();


-- 4
CREATE OR REPLACE FUNCTION ukupno_potroseno(p_kupac_id INT)
RETURNS NUMERIC AS $$
BEGIN
    RETURN (
        SELECT COALESCE(SUM(s.kolicina * p.cijena), 0)
        FROM narudzba n
        JOIN stavka_narudzbe s ON s.narudzba_id = n.id
        JOIN proizvod p ON p.id = s.proizvod_id
        WHERE n.kupac_id = p_kupac_id
          AND n.status <> 'Otkazano'
    );
END;
$$ LANGUAGE plpgsql;




-- C1
-- Optimizirana verzija je brza jer usporeduje sam stupac s rasponom datuma umjesto rezultata funkcije,pa baza moze koristiti indeks na datum_kupnje.
-- EXPLAIN ANALYZE prije: Seq Scan ~0.30 ms
-- EXPLAIN ANALYZE poslije: Bitmap Index Scan na idx_narudzba_datum_kupnje ~0.17 ms
-- Originalni upit i s indeksom ostaje Seq Scan (~0.28 ms), jer indeks ne moze iskoristiti kad je stupac unutar funkcije.

CREATE INDEX IF NOT EXISTS idx_narudzba_datum_kupnje ON narudzba (datum_kupnje);

SELECT *
FROM narudzba
WHERE datum_kupnje >= '2025-01-01'
  AND datum_kupnje < '2026-01-01';

-- C2
-- Optimizirana verzija brza jer tablice spaja jednom (JOIN + GROUP BY) umjesto da za svaki od 2000 proizvoda posebno pretrazuje sve stavke
-- EXPLAIN ANALYZE prije: SubPlan s Seq Scanom na stavka_narudzbe ~127 ms
-- EXPLAIN ANALYZE poslije: Hash Right Join ~2 ms
-- Indeks na proizvod_id i originalni upit ubrzava na ~4 ms - svaki od 2000 podupita koristi indeks umjesto Seq Scana


CREATE INDEX IF NOT EXISTS idx_stavka_narudzbe_proizvod_id ON stavka_narudzbe (proizvod_id);

SELECT p.naziv, COUNT(s.id) AS broj_prodaja
FROM proizvod p
LEFT JOIN stavka_narudzbe s ON s.proizvod_id = p.id
GROUP BY p.id, p.naziv
ORDER BY broj_prodaja DESC;