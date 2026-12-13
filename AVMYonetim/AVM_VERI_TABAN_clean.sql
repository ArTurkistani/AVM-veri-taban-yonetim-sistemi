SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

CREATE PROCEDURE public."call_AVMPersoneliEkle"(IN "p_KisiNo" integer, IN "p_TCNO" character, IN "p_Ad" character varying, IN "p_Soyad" character varying, IN "p_TelNo" character varying, IN "p_Gorevi" character varying, IN "p_Maas" numeric, IN "p_EtkinlikNo" integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    INSERT INTO "Kisi" ("KisiNo", "TCNO", "Ad", "Soyad", "TelNo", "KisiTuru")
    VALUES ("p_KisiNo", "p_TCNO", "p_Ad", "p_Soyad", "p_TelNo", 'Personel');

    INSERT INTO "AVMPersoneli" ("KisiNo", "Gorevi", "Maas", "EtkinlikNo")
    VALUES ("p_KisiNo", "p_Gorevi", "p_Maas", "p_EtkinlikNo");
END;
$$;

ALTER PROCEDURE public."call_AVMPersoneliEkle"(IN "p_KisiNo" integer, IN "p_TCNO" character, IN "p_Ad" character varying, IN "p_Soyad" character varying, IN "p_TelNo" character varying, IN "p_Gorevi" character varying, IN "p_Maas" numeric, IN "p_EtkinlikNo" integer) OWNER TO postgres;

CREATE PROCEDURE public."call_MagazaCalisaniEkle"(IN "p_KisiNo" integer, IN "p_TCNO" character, IN "p_Ad" character varying, IN "p_Soyad" character varying, IN "p_TelNo" character varying, IN "p_Pozisyonu" character varying, IN "p_AlanNo" integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    INSERT INTO "Kisi" ("KisiNo", "TCNO", "Ad", "Soyad", "TelNo", "KisiTuru")
    VALUES ("p_KisiNo", "p_TCNO", "p_Ad", "p_Soyad", "p_TelNo", 'Calisan');

    INSERT INTO "MagazaCalisani" ("KisiNo", "AlanNo", "Pozisyonu")
    VALUES ("p_KisiNo", "p_AlanNo", "p_Pozisyonu");
END;
$$;

ALTER PROCEDURE public."call_MagazaCalisaniEkle"(IN "p_KisiNo" integer, IN "p_TCNO" character, IN "p_Ad" character varying, IN "p_Soyad" character varying, IN "p_TelNo" character varying, IN "p_Pozisyonu" character varying, IN "p_AlanNo" integer) OWNER TO postgres;

CREATE PROCEDURE public."call_MagazaEkle"(IN "p_AlanNo" integer, IN "p_MetreKare" real, IN "p_KiraBedeli" numeric, IN "p_Durum" character varying, IN "p_BlokKod" character varying, IN "p_Kategori" character varying, IN "p_Marka" character varying, IN "p_CalismaSaat" character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
INSERT INTO "KiralanabilirAlan" ("AlanNo", "MetreKare", "KiraBedeli", "Durum", "BlokKod", "AlanTuru", "SozlesmeNo")
VALUES ("p_AlanNo", "p_MetreKare", "p_KiraBedeli", "p_Durum", "p_BlokKod", 'Magaza', NULL);

INSERT INTO "Magaza" ("AlanNo", "Kategori", "Marka", "CalismaSaat")
VALUES ("p_AlanNo", "p_Kategori", "p_Marka", "p_CalismaSaat");
END;
$$;

ALTER PROCEDURE public."call_MagazaEkle"(IN "p_AlanNo" integer, IN "p_MetreKare" real, IN "p_KiraBedeli" numeric, IN "p_Durum" character varying, IN "p_BlokKod" character varying, IN "p_Kategori" character varying, IN "p_Marka" character varying, IN "p_CalismaSaat" character varying) OWNER TO postgres;

CREATE PROCEDURE public."call_OtoparkCikis"(IN "P_KayitNo" integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
UPDATE "OtoparkKayit"
SET "CikisZaman" = NOW()
WHERE "KayitNo" = "P_KayitNo" AND "CikisZaman" IS NULL;
UPDATE "OtoparkKayit"
SET "OtoparkUcret" = "from_OtoparkUcretiHesapla"("P_KayitNo")
WHERE "KayitNo" = "P_KayitNo" AND "OtoparkUcret" IS NULL;
END;
$$;

ALTER PROCEDURE public."call_OtoparkCikis"(IN "P_KayitNo" integer) OWNER TO postgres;

CREATE PROCEDURE public."call_OtoparkGiris"(IN "P_KayitNo" integer, IN "P_AracPlaka" character varying, IN "P_OtoparkNo" integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM "Arac" WHERE "AracPlaka" = "P_AracPlaka") THEN
        INSERT INTO "Arac" ("AracPlaka", "Marka", "AracTipi", "KisiNo")
        VALUES ("P_AracPlaka", 'Bilinmiyor', 'Otomobil', 1);
    END IF;

    INSERT INTO "OtoparkKayit" ("KayitNo", "GirisZaman", "CikisZaman", "OtoparkUcret", "AracPlaka", "OtoparkNo")
    VALUES ("P_KayitNo", NOW(), NULL, NULL, "P_AracPlaka", "P_OtoparkNo");
END;
$$;

ALTER PROCEDURE public."call_OtoparkGiris"(IN "P_KayitNo" integer, IN "P_AracPlaka" character varying, IN "P_OtoparkNo" integer) OWNER TO postgres;

CREATE FUNCTION public."from_MagazaCalisanlari"(p_alanno integer) RETURNS TABLE("KisiNo" integer, "TCNO" character, "Ad" character varying, "Soyad" character varying, "TelNo" character varying, "Pozisyonu" character varying, "Marka" character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
RETURN QUERY
SELECT
k."KisiNo",
k."TCNO",
k."Ad",
k."Soyad", 
k."TelNo",
mc."Pozisyonu",
m."Marka"
FROM "Kisi"k
JOIN "MagazaCalisani" mc ON k."KisiNo" = mc."KisiNo"
    JOIN "Magaza" m ON mc."AlanNo" = m."AlanNo"
    WHERE mc."AlanNo" = p_AlanNo;
END;
$$;

ALTER FUNCTION public."from_MagazaCalisanlari"(p_alanno integer) OWNER TO postgres;

CREATE FUNCTION public."from_OtoparkUcretiHesapla"("P_KayitNo" integer) RETURNS numeric
    LANGUAGE plpgsql
    AS $$
DECLARE
    "v_GirisZaman" TIMESTAMP;
    "v_CikisZaman" TIMESTAMP;
    "v_GecenSaat" NUMERIC;
    "v_Ucret" NUMERIC;
BEGIN
SELECT "GirisZaman", "CikisZaman"
INTO "v_GirisZaman", "v_CikisZaman"
FROM "OtoparkKayit"
WHERE "KayitNo" = "P_KayitNo";

IF "v_GirisZaman" IS NULL OR "v_CikisZaman" IS NULL THEN
RETURN 0;
END IF;
"v_GecenSaat" := EXTRACT(EPOCH FROM ("v_CikisZaman" - "v_GirisZaman")) / 3600.0;
"v_Ucret" := GREATEST(1, CEIL("v_GecenSaat")) * 50;
RETURN "v_Ucret";
END;
$$;

ALTER FUNCTION public."from_OtoparkUcretiHesapla"("P_KayitNo" integer) OWNER TO postgres;

CREATE FUNCTION public."from_TumSozlesmeler"() RETURNS TABLE("SozlesmeNo" integer, "FirmaAd" character varying, "YetkiliKisi" character varying, "AlanNo" integer, "AlanTuru" character varying, "BaslangicTarih" date, "BitisTarih" date, "KiraTutari" numeric, "SozlesmeDurumu" character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
RETURN QUERY
SELECT 
ks."SozlesmeNo",
f."FirmaAd",
f."YetkiliKisi",
ka."AlanNo",
ka."AlanTuru",
ks."BaslangicTarih",
ks."BitisTarih",
ks."KiraTutari",
ks."SozlesmeDurumu"
FROM "KiraSozlesmesi" ks
JOIN "Firma" f ON ks."FirmaNo" = f."FirmaNo"
LEFT JOIN "KiralanabilirAlan" ka ON ks."SozlesmeNo" = ka."SozlesmeNo"
ORDER BY ks."SozlesmeNo" ASC;
END;
$$;

ALTER FUNCTION public."from_TumSozlesmeler"() OWNER TO postgres;

CREATE FUNCTION public."ttk_fn_KisiDisjointKontrol"() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    "v_KisiTuru" VARCHAR(20);
BEGIN
    SELECT "KisiTuru" INTO "v_KisiTuru"
    FROM "Kisi"
    WHERE "KisiNo" = NEW."KisiNo";

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Belirtilen KisiNo (%) Kisi tablosunda bulunamadı!', NEW."KisiNo";
    END IF;

    IF TG_TABLE_NAME = 'AVMPersoneli' AND "v_KisiTuru" <> 'Personel' THEN
        RAISE EXCEPTION 'Disjoint İhlali: Bu kişi sadece Personel olarak eklenebilir!';
    ELSIF TG_TABLE_NAME = 'MagazaCalisani' AND "v_KisiTuru" <> 'Calisan' THEN
        RAISE EXCEPTION 'Disjoint İhlali: Bu kişi sadece Calisan olarak eklenebilir!';
    ELSIF TG_TABLE_NAME = 'Musteri' AND "v_KisiTuru" <> 'Musteri' THEN
        RAISE EXCEPTION 'Disjoint İhlali: Bu kişi sadece Musteri olarak eklenebilir!';
    END IF;

    RETURN NEW;
END;
$$;

ALTER FUNCTION public."ttk_fn_KisiDisjointKontrol"() OWNER TO postgres;

CREATE FUNCTION public."ttk_fn_OtoparkBosYerArtir"() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
IF OLD."CikisZaman" IS NULL AND NEW."CikisZaman" IS NOT NULL THEN
UPDATE "OtoparkBolgesi"
SET "BosYer" = "BosYer" + 1
WHERE "OtoparkNo" = NEW."OtoparkNo";
END IF;
RETURN NEW;
END;
$$;

ALTER FUNCTION public."ttk_fn_OtoparkBosYerArtir"() OWNER TO postgres;

CREATE FUNCTION public."ttk_fn_OtoparkBosYerAzalt"() RETURNS trigger
    LANGUAGE plpgsql
    AS $$ 
BEGIN
UPDATE "OtoparkBolgesi"
SET "BosYer" = "BosYer" - 1
WHERE "OtoparkNo" = NEW."OtoparkNo";
return new;
end;
$$;

ALTER FUNCTION public."ttk_fn_OtoparkBosYerAzalt"() OWNER TO postgres;

CREATE FUNCTION public."ttk_fn_SozlesmeAlanDurumGuncelle"() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF NEW."SozlesmeNo" IS NOT NULL THEN
        NEW."Durum" := 'Kiralandi';
    ELSE
        NEW."Durum" := 'Bos';
    END IF;

    RETURN NEW;
END;
$$;

ALTER FUNCTION public."ttk_fn_SozlesmeAlanDurumGuncelle"() OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

CREATE TABLE public."AVMPersoneli" (
    "KisiNo" integer NOT NULL,
    "Gorevi" character varying(50) NOT NULL,
    "Maas" numeric(10,2) NOT NULL,
    "EtkinlikNo" integer,
    CONSTRAINT "MaasCheck" CHECK (("Maas" > (0)::numeric))
);

ALTER TABLE public."AVMPersoneli" OWNER TO postgres;

CREATE TABLE public."Arac" (
    "AracPlaka" character varying(15) NOT NULL,
    "Marka" character varying(40) NOT NULL,
    "AracTipi" character varying(30) NOT NULL,
    "KisiNo" integer NOT NULL
);

ALTER TABLE public."Arac" OWNER TO postgres;

CREATE TABLE public."Blok" (
    "BlokKod" character varying(10) NOT NULL,
    "BlokAd" character varying(40) NOT NULL
);

ALTER TABLE public."Blok" OWNER TO postgres;

CREATE TABLE public."Depo" (
    "AlanNo" integer NOT NULL,
    "Kapasite" integer NOT NULL
);

ALTER TABLE public."Depo" OWNER TO postgres;

CREATE TABLE public."Etkinlik" (
    "EtkinlikNo" integer NOT NULL,
    "EtkinlikAd" character varying(80) NOT NULL,
    "EtkinlikTuru" character varying(40) NOT NULL,
    "Tarih" date NOT NULL,
    "KatNo" integer
);

ALTER TABLE public."Etkinlik" OWNER TO postgres;

CREATE TABLE public."Fatura" (
    "FaturaNo" integer NOT NULL,
    "FaturaTarihi" date NOT NULL,
    "FaturaKategorisi" character varying(40) NOT NULL,
    "FaturaTutari" numeric(10,2) NOT NULL,
    "SonOdemeTarihi" date NOT NULL,
    "SozlesmeNo" integer NOT NULL,
    CONSTRAINT "FaturaTutariCheck" CHECK (("FaturaTutari" > (0)::numeric)),
    CONSTRAINT "SonOdemeTarihiCheck" CHECK (("SonOdemeTarihi" >= "FaturaTarihi"))
);

ALTER TABLE public."Fatura" OWNER TO postgres;

CREATE TABLE public."Firma" (
    "FirmaNo" integer NOT NULL,
    "FirmaAd" character varying(80) NOT NULL,
    "Iletisim" character varying(100) NOT NULL,
    "YetkiliKisi" character varying(60) NOT NULL
);

ALTER TABLE public."Firma" OWNER TO postgres;

CREATE TABLE public."Kat" (
    "KatNo" integer NOT NULL,
    "KatAd" character varying(30) NOT NULL,
    "AlanHacmi" real NOT NULL,
    "BlokKod" character varying(10) NOT NULL,
    CONSTRAINT "KatAlanHacmiCheck" CHECK (("AlanHacmi" > (0)::double precision))
);

ALTER TABLE public."Kat" OWNER TO postgres;

CREATE TABLE public."KiraSozlesmesi" (
    "SozlesmeNo" integer NOT NULL,
    "BaslangicTarih" date NOT NULL,
    "BitisTarih" date NOT NULL,
    "KiraTutari" numeric(10,2) NOT NULL,
    "SozlesmeDurumu" character varying(20) NOT NULL,
    "FirmaNo" integer NOT NULL,
    CONSTRAINT "BitisTarihCheck" CHECK (("BitisTarih" >= "BaslangicTarih")),
    CONSTRAINT "KiraTutariCheck" CHECK (("KiraTutari" > (0)::numeric))
);

ALTER TABLE public."KiraSozlesmesi" OWNER TO postgres;

CREATE TABLE public."KiralanabilirAlan" (
    "AlanNo" integer NOT NULL,
    "MetreKare" real NOT NULL,
    "KiraBedeli" numeric(10,2) NOT NULL,
    "Durum" character varying(20) NOT NULL,
    "BlokKod" character varying(10) NOT NULL,
    "AlanTuru" character varying(10) NOT NULL,
    "SozlesmeNo" integer,
    CONSTRAINT "AlanTuruCheck" CHECK ((("AlanTuru")::text = ANY ((ARRAY['Magaza'::character varying, 'Stant'::character varying, 'Depo'::character varying, 'Restoran'::character varying])::text[]))),
    CONSTRAINT "KiraBedeliCheck" CHECK (("KiraBedeli" > (0)::numeric)),
    CONSTRAINT "MetreKareCheck" CHECK (("MetreKare" > (0)::double precision))
);

ALTER TABLE public."KiralanabilirAlan" OWNER TO postgres;

CREATE TABLE public."Kisi" (
    "KisiNo" integer NOT NULL,
    "TCNO" character(11) NOT NULL,
    "Ad" character varying(50) NOT NULL,
    "Soyad" character varying(50) NOT NULL,
    "TelNo" character varying(15) NOT NULL,
    "KisiTuru" character varying(10) NOT NULL,
    CONSTRAINT "KisiTuruCheck" CHECK ((("KisiTuru")::text = ANY ((ARRAY['Personel'::character varying, 'Calisan'::character varying, 'Musteri'::character varying])::text[])))
);

ALTER TABLE public."Kisi" OWNER TO postgres;

CREATE TABLE public."Magaza" (
    "AlanNo" integer NOT NULL,
    "Kategori" character varying(50) NOT NULL,
    "Marka" character varying(50) NOT NULL,
    "CalismaSaat" character varying(30) NOT NULL
);

ALTER TABLE public."Magaza" OWNER TO postgres;

CREATE TABLE public."MagazaCalisani" (
    "KisiNo" integer NOT NULL,
    "Pozisyonu" character varying(50) NOT NULL,
    "AlanNo" integer NOT NULL
);

ALTER TABLE public."MagazaCalisani" OWNER TO postgres;

CREATE TABLE public."Musteri" (
    "KisiNo" integer NOT NULL,
    "MailAdresi" character varying(100) NOT NULL
);

ALTER TABLE public."Musteri" OWNER TO postgres;

CREATE TABLE public."Odeme" (
    "OdemeNo" integer NOT NULL,
    "OdemeTarihi" date NOT NULL,
    "OdenenTutar" numeric(10,2) NOT NULL,
    "OdemeYontemi" character varying(30) NOT NULL,
    "FaturaNo" integer NOT NULL,
    CONSTRAINT "OdenenTutarCheck" CHECK (("OdenenTutar" > (0)::numeric))
);

ALTER TABLE public."Odeme" OWNER TO postgres;

CREATE TABLE public."OtoparkBolgesi" (
    "OtoparkNo" integer NOT NULL,
    "OtoparkAd" character varying(50) NOT NULL,
    "Kapasite" integer NOT NULL,
    "BosYer" integer NOT NULL,
    "KatNo" integer NOT NULL,
    CONSTRAINT "BosYerCheck" CHECK ((("BosYer" >= 0) AND ("BosYer" <= "Kapasite"))),
    CONSTRAINT "KapasiteCheck" CHECK (("Kapasite" > 0))
);

ALTER TABLE public."OtoparkBolgesi" OWNER TO postgres;

CREATE TABLE public."OtoparkKayit" (
    "KayitNo" integer NOT NULL,
    "GirisZaman" timestamp without time zone NOT NULL,
    "CikisZaman" timestamp without time zone,
    "OtoparkUcret" numeric(10,2),
    "AracPlaka" character varying(15) NOT NULL,
    "OtoparkNo" integer NOT NULL,
    CONSTRAINT "CikisZamanCheck" CHECK (("CikisZaman" >= "GirisZaman")),
    CONSTRAINT "OtoparkUcretCheck" CHECK (("OtoparkUcret" >= (0)::numeric))
);

ALTER TABLE public."OtoparkKayit" OWNER TO postgres;

CREATE TABLE public."OyunAlani" (
    "OyunAlanNo" integer NOT NULL,
    "OyunAlanAd" character varying(60) NOT NULL,
    "OyunAlanKategori" character varying(40) NOT NULL,
    "BlokKod" character varying(10) NOT NULL
);

ALTER TABLE public."OyunAlani" OWNER TO postgres;

CREATE TABLE public."Restoran" (
    "AlanNo" integer NOT NULL,
    "RestoranAd" character varying(60) NOT NULL,
    "MutfakTuru" character varying(40) NOT NULL
);

ALTER TABLE public."Restoran" OWNER TO postgres;

CREATE TABLE public."Stant" (
    "AlanNo" integer NOT NULL,
    "StantTip" character varying(40) NOT NULL,
    "Marka" character varying(50) NOT NULL,
    "CalismaSaat" character varying(30) NOT NULL
);

ALTER TABLE public."Stant" OWNER TO postgres;

COPY public."AVMPersoneli" ("KisiNo", "Gorevi", "Maas", "EtkinlikNo") FROM stdin;
1245	Mudur	50000.00	1
1521	Mudur Yrdimcisi	45000.00	1
\.

COPY public."Arac" ("AracPlaka", "Marka", "AracTipi", "KisiNo") FROM stdin;
54 ABC 123	Toyota	Sedan	1
34 XYZ 789	Honda	SUV	1
06 DEF 456	Renault	Hatchback	1
12DFG156	Bilinmiyor	Otomobil	1
12ABC123	Bilinmiyor	Otomobil	1
12ABC345	Bilinmiyor	Otomobil	1
23ABC456	Bilinmiyor	Otomobil	1
23ABC254	Bilinmiyor	Otomobil	1
85ANV234	Bilinmiyor	Otomobil	1
85FDS1234	Bilinmiyor	Otomobil	1
\.

COPY public."Blok" ("BlokKod", "BlokAd") FROM stdin;
A-Blok	Ana Blok
B-Blok	Kuzey Blok
\.

COPY public."Depo" ("AlanNo", "Kapasite") FROM stdin;
\.

COPY public."Etkinlik" ("EtkinlikNo", "EtkinlikAd", "EtkinlikTuru", "Tarih", "KatNo") FROM stdin;
1	Kış İndirim Festivali	Kampanya	2026-12-20	0
2	Çocuk Tiyatrosu	Gösteri	2026-12-25	1
\.

COPY public."Fatura" ("FaturaNo", "FaturaTarihi", "FaturaKategorisi", "FaturaTutari", "SonOdemeTarihi", "SozlesmeNo") FROM stdin;
\.

COPY public."Firma" ("FirmaNo", "FirmaAd", "Iletisim", "YetkiliKisi") FROM stdin;
10	Mavi Giyim A.Ş.	0212 444 62 84 - info@mavi.com	Ahmet Yılmaz
20	Kahve Dünyası Ltd.	0212 333 22 11 - iletisim@kahvedunyasi.com	Ayşe Demir
503	Adidas	02345687654	Ahmed
\.

COPY public."Kat" ("KatNo", "KatAd", "AlanHacmi", "BlokKod") FROM stdin;
-1	Bodrum 1 (Otopark)	5000	A-Blok
0	Zemin Kat	4500	A-Blok
1	1. Kat	4000	A-Blok
\.

COPY public."KiraSozlesmesi" ("SozlesmeNo", "BaslangicTarih", "BitisTarih", "KiraTutari", "SozlesmeDurumu", "FirmaNo") FROM stdin;
501	2026-01-01	2027-01-01	45000.00	Aktif	10
502	2026-06-01	2027-06-01	32000.00	Aktif	20
503	2026-01-01	2027-01-01	45000.00	Aktif	503
\.

COPY public."KiralanabilirAlan" ("AlanNo", "MetreKare", "KiraBedeli", "Durum", "BlokKod", "AlanTuru", "SozlesmeNo") FROM stdin;
4	70	85000.00	Bos	B-Blok	Magaza	\N
1	140	85000.00	Kiralandi	A-Blok	Magaza	\N
101	120.5	45000.00	Kiralandi	A-Blok	Magaza	503
\.

COPY public."Kisi" ("KisiNo", "TCNO", "Ad", "Soyad", "TelNo", "KisiTuru") FROM stdin;
1	11111111111	Mehmet	Kaya	05551112233	Musteri
1245	12345678951	ahmet	yildiz	012345678910	Personel
1521	12345688951	talha	tas	012345678910	Personel
11	12354548994	hamid	helal	014785245963	Calisan
10	12324548994	kalid	tasbinar	0145215245963	Calisan
13	12324548454	kalid	tasbinar	0145215245963	Calisan
14	92324548454	Ali	tas	0145215245963	Calisan
\.

COPY public."Magaza" ("AlanNo", "Kategori", "Marka", "CalismaSaat") FROM stdin;
101	Giyim	Mavi	10:00 - 22:00
4	Spor	Nike	12
1	Spor	Adidas	12
\.

COPY public."MagazaCalisani" ("KisiNo", "Pozisyonu", "AlanNo") FROM stdin;
11	Musteri yardimcisi	1
10	Musteri yardimcisi	1
13	Musteri yardimcisi	4
14	Musteri yardimcisi	4
\.

COPY public."Musteri" ("KisiNo", "MailAdresi") FROM stdin;
1	mehmet.kaya@example.com
\.

COPY public."Odeme" ("OdemeNo", "OdemeTarihi", "OdenenTutar", "OdemeYontemi", "FaturaNo") FROM stdin;
\.

COPY public."OtoparkBolgesi" ("OtoparkNo", "OtoparkAd", "Kapasite", "BosYer", "KatNo") FROM stdin;
2	VIP Otopark Bölgesi	50	50	-1
1	A-Blok Kapalı Otopark	100	95	-1
\.

COPY public."OtoparkKayit" ("KayitNo", "GirisZaman", "CikisZaman", "OtoparkUcret", "AracPlaka", "OtoparkNo") FROM stdin;
1	2026-12-13 16:06:51.125966	\N	\N	12ABC123	1
2	2026-12-13 16:07:03.512041	\N	\N	12ABC345	1
3	2026-12-13 16:07:15.285952	\N	\N	23ABC456	1
4	2026-12-13 16:07:26.189661	\N	\N	23ABC254	1
5	2026-12-13 16:07:34.255477	\N	\N	85ANV234	1
6	2026-12-13 16:07:43.437382	2026-12-13 16:40:04.535563	50.00	85FDS1234	1
\.

COPY public."OyunAlani" ("OyunAlanNo", "OyunAlanAd", "OyunAlanKategori", "BlokKod") FROM stdin;
\.

COPY public."Restoran" ("AlanNo", "RestoranAd", "MutfakTuru") FROM stdin;
\.

COPY public."Stant" ("AlanNo", "StantTip", "Marka", "CalismaSaat") FROM stdin;
\.

ALTER TABLE ONLY public."KiralanabilirAlan"
    ADD CONSTRAINT "KiralanabilirAlan_SozlesmeNo_key" UNIQUE ("SozlesmeNo");

ALTER TABLE ONLY public."Kisi"
    ADD CONSTRAINT "Kisi_TCNO_key" UNIQUE ("TCNO");

ALTER TABLE ONLY public."AVMPersoneli"
    ADD CONSTRAINT "PK_AVMPersoneli_KisiNo" PRIMARY KEY ("KisiNo");

ALTER TABLE ONLY public."Arac"
    ADD CONSTRAINT "PK_Arac_AracPlaka" PRIMARY KEY ("AracPlaka");

ALTER TABLE ONLY public."Blok"
    ADD CONSTRAINT "PK_Blok_BlokKod" PRIMARY KEY ("BlokKod");

ALTER TABLE ONLY public."Depo"
    ADD CONSTRAINT "PK_Depo_AlanNo" PRIMARY KEY ("AlanNo");

ALTER TABLE ONLY public."Etkinlik"
    ADD CONSTRAINT "PK_Etkinlik_EtkinlikNo" PRIMARY KEY ("EtkinlikNo");

ALTER TABLE ONLY public."Fatura"
    ADD CONSTRAINT "PK_Fatura_FaturaNo" PRIMARY KEY ("FaturaNo");

ALTER TABLE ONLY public."Firma"
    ADD CONSTRAINT "PK_Firma_FirmaNo" PRIMARY KEY ("FirmaNo");

ALTER TABLE ONLY public."Kat"
    ADD CONSTRAINT "PK_Kat_KatNo" PRIMARY KEY ("KatNo");

ALTER TABLE ONLY public."KiraSozlesmesi"
    ADD CONSTRAINT "PK_KiraSozlesmesi_SozlesmeNo" PRIMARY KEY ("SozlesmeNo");

ALTER TABLE ONLY public."KiralanabilirAlan"
    ADD CONSTRAINT "PK_KiralanabilirAlan_AlanNo" PRIMARY KEY ("AlanNo");

ALTER TABLE ONLY public."Kisi"
    ADD CONSTRAINT "PK_Kisi_KisiNo" PRIMARY KEY ("KisiNo");

ALTER TABLE ONLY public."MagazaCalisani"
    ADD CONSTRAINT "PK_MagazaCalisani_KisiNo" PRIMARY KEY ("KisiNo");

ALTER TABLE ONLY public."Magaza"
    ADD CONSTRAINT "PK_Magaza_AlanNo" PRIMARY KEY ("AlanNo");

ALTER TABLE ONLY public."Musteri"
    ADD CONSTRAINT "PK_Musteri_KisiNo" PRIMARY KEY ("KisiNo");

ALTER TABLE ONLY public."Odeme"
    ADD CONSTRAINT "PK_Odeme_OdemeNo" PRIMARY KEY ("OdemeNo");

ALTER TABLE ONLY public."OtoparkBolgesi"
    ADD CONSTRAINT "PK_OtoparkBolgesi_OtoparkNo" PRIMARY KEY ("OtoparkNo");

ALTER TABLE ONLY public."OtoparkKayit"
    ADD CONSTRAINT "PK_OtoparkKayit_KayitNo" PRIMARY KEY ("KayitNo");

ALTER TABLE ONLY public."OyunAlani"
    ADD CONSTRAINT "PK_OyunAlani_OyunAlanNo" PRIMARY KEY ("OyunAlanNo");

ALTER TABLE ONLY public."Restoran"
    ADD CONSTRAINT "PK_Restoran_AlanNo" PRIMARY KEY ("AlanNo");

ALTER TABLE ONLY public."Stant"
    ADD CONSTRAINT "PK_Stant_AlanNo" PRIMARY KEY ("AlanNo");

CREATE TRIGGER "ttk_AVMPersoneli_Disjoint" BEFORE INSERT ON public."AVMPersoneli" FOR EACH ROW EXECUTE FUNCTION public."ttk_fn_KisiDisjointKontrol"();

CREATE TRIGGER "ttk_MagazaCalisani_Disjoint" BEFORE INSERT ON public."MagazaCalisani" FOR EACH ROW EXECUTE FUNCTION public."ttk_fn_KisiDisjointKontrol"();

CREATE TRIGGER "ttk_Musteri_Disjoint" BEFORE INSERT ON public."Musteri" FOR EACH ROW EXECUTE FUNCTION public."ttk_fn_KisiDisjointKontrol"();

CREATE TRIGGER "ttk_OtoparkBosYerArtir" AFTER UPDATE OF "CikisZaman" ON public."OtoparkKayit" FOR EACH ROW EXECUTE FUNCTION public."ttk_fn_OtoparkBosYerArtir"();

CREATE TRIGGER "ttk_OtoparkBosYerAzalt" AFTER INSERT ON public."OtoparkKayit" FOR EACH ROW EXECUTE FUNCTION public."ttk_fn_OtoparkBosYerAzalt"();

CREATE TRIGGER "ttk_SozlesmeAlanDurumGuncelle" BEFORE INSERT OR UPDATE OF "SozlesmeNo" ON public."KiralanabilirAlan" FOR EACH ROW EXECUTE FUNCTION public."ttk_fn_SozlesmeAlanDurumGuncelle"();

ALTER TABLE ONLY public."AVMPersoneli"
    ADD CONSTRAINT "FK_AVMPersoneli_Etkinlik" FOREIGN KEY ("EtkinlikNo") REFERENCES public."Etkinlik"("EtkinlikNo");

ALTER TABLE ONLY public."AVMPersoneli"
    ADD CONSTRAINT "FK_AVMPersoneli_KisiNo" FOREIGN KEY ("KisiNo") REFERENCES public."Kisi"("KisiNo") ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE ONLY public."Arac"
    ADD CONSTRAINT "FK_Arac_KisiNo" FOREIGN KEY ("KisiNo") REFERENCES public."Kisi"("KisiNo");

ALTER TABLE ONLY public."Depo"
    ADD CONSTRAINT "FK_Depo_AlanNo" FOREIGN KEY ("AlanNo") REFERENCES public."KiralanabilirAlan"("AlanNo") ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE ONLY public."Etkinlik"
    ADD CONSTRAINT "FK_Etkinlik_KatNo" FOREIGN KEY ("KatNo") REFERENCES public."Kat"("KatNo");

ALTER TABLE ONLY public."Fatura"
    ADD CONSTRAINT "FK_Fatura_SozlesmeNo" FOREIGN KEY ("SozlesmeNo") REFERENCES public."KiraSozlesmesi"("SozlesmeNo");

ALTER TABLE ONLY public."Kat"
    ADD CONSTRAINT "FK_Kat_BlokKod" FOREIGN KEY ("BlokKod") REFERENCES public."Blok"("BlokKod");

ALTER TABLE ONLY public."KiraSozlesmesi"
    ADD CONSTRAINT "FK_KiraSozlesmesi_FirmaNo" FOREIGN KEY ("FirmaNo") REFERENCES public."Firma"("FirmaNo");

ALTER TABLE ONLY public."KiralanabilirAlan"
    ADD CONSTRAINT "FK_KiralanabilirAlan_BlokKod" FOREIGN KEY ("BlokKod") REFERENCES public."Blok"("BlokKod");

ALTER TABLE ONLY public."KiralanabilirAlan"
    ADD CONSTRAINT "FK_KiralanabilirAlan_SozlesmeNo" FOREIGN KEY ("SozlesmeNo") REFERENCES public."KiraSozlesmesi"("SozlesmeNo");

ALTER TABLE ONLY public."MagazaCalisani"
    ADD CONSTRAINT "FK_MagazaCalisani_AlanNo" FOREIGN KEY ("AlanNo") REFERENCES public."Magaza"("AlanNo");

ALTER TABLE ONLY public."MagazaCalisani"
    ADD CONSTRAINT "FK_MagazaCalisani_KisiNo" FOREIGN KEY ("KisiNo") REFERENCES public."Kisi"("KisiNo") ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE ONLY public."Magaza"
    ADD CONSTRAINT "FK_Magaza_AlanNo" FOREIGN KEY ("AlanNo") REFERENCES public."KiralanabilirAlan"("AlanNo") ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE ONLY public."Musteri"
    ADD CONSTRAINT "FK_Musteri_KisiNo" FOREIGN KEY ("KisiNo") REFERENCES public."Kisi"("KisiNo") ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE ONLY public."Odeme"
    ADD CONSTRAINT "FK_Odeme_FaturaNo" FOREIGN KEY ("FaturaNo") REFERENCES public."Fatura"("FaturaNo");

ALTER TABLE ONLY public."OtoparkBolgesi"
    ADD CONSTRAINT "FK_OtoparkBolgesi_KatNo" FOREIGN KEY ("KatNo") REFERENCES public."Kat"("KatNo");

ALTER TABLE ONLY public."OtoparkKayit"
    ADD CONSTRAINT "FK_OtoparkKayit_AracPlaka" FOREIGN KEY ("AracPlaka") REFERENCES public."Arac"("AracPlaka");

ALTER TABLE ONLY public."OtoparkKayit"
    ADD CONSTRAINT "FK_OtoparkKayit_OtoparkNo" FOREIGN KEY ("OtoparkNo") REFERENCES public."OtoparkBolgesi"("OtoparkNo");

ALTER TABLE ONLY public."OyunAlani"
    ADD CONSTRAINT "FK_OyunAlani_BlokKod" FOREIGN KEY ("BlokKod") REFERENCES public."Blok"("BlokKod");

ALTER TABLE ONLY public."Restoran"
    ADD CONSTRAINT "FK_Restoran_AlanNo" FOREIGN KEY ("AlanNo") REFERENCES public."KiralanabilirAlan"("AlanNo") ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE ONLY public."Stant"
    ADD CONSTRAINT "FK_Stant_AlanNo" FOREIGN KEY ("AlanNo") REFERENCES public."KiralanabilirAlan"("AlanNo") ON UPDATE CASCADE ON DELETE CASCADE;

