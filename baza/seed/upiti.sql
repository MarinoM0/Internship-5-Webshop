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