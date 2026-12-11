DROP TABLE IF EXISTS stavka_narudzbe;
DROP TABLE IF EXISTS narudzba;
DROP TABLE IF EXISTS kupac;
DROP TABLE IF EXISTS proizvod;
DROP TABLE IF EXISTS kategorija;

CREATE TABLE kategorija (
    id SERIAL PRIMARY KEY,
    naziv VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE proizvod (
    id SERIAL PRIMARY KEY,
    naziv VARCHAR(100) NOT NULL,
    kategorija_id INT NOT NULL REFERENCES kategorija(id),
    cijena NUMERIC(10, 2) NOT NULL CHECK (cijena > 0),
    kolicina_na_stanju INT NOT NULL CHECK (kolicina_na_stanju >= 0)
);

CREATE TABLE kupac (
    id SERIAL PRIMARY KEY,
    ime VARCHAR(50) NOT NULL,
    prezime VARCHAR(50) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE narudzba (
    id SERIAL PRIMARY KEY,
    kupac_id INT NOT NULL REFERENCES kupac(id),
    datum_kupnje DATE NOT NULL DEFAULT CURRENT_DATE,
    status VARCHAR(20) NOT NULL DEFAULT 'U obradi'
        CHECK (status IN ('U obradi', 'Poslano', 'Dostavljeno', 'Otkazano'))
);

CREATE TABLE stavka_narudzbe (
    id SERIAL PRIMARY KEY,
    narudzba_id INT NOT NULL REFERENCES narudzba(id),
    proizvod_id INT NOT NULL REFERENCES proizvod(id),
    kolicina INT NOT NULL CHECK (kolicina > 0)
);