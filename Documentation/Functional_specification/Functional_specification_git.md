# Funkcionális Specifikáció
**Projekt:** Mini Transport Tycoon  
**Dátum:** 2026. február 22.

## 1. Áttekintés
A rendszer egy izometrikus nézetű (2.5D), valós idejű közlekedési és gazdasági szimulációs játék. A játékos célja egy működő közlekedési hálózat kiépítése városok és ipari létesítmények között, a profit maximalizálása és a csőd elkerülése mellett.

## 2. Felhasználói Interakciók (Játékos lehetőségei)

### 2.1. Térképkezelés és Navigáció
*   **Zoom:** A játékos az egérgörgővel nagyíthat és kicsinyíthet a térképen.
*   **Mozgatás (Pan):** A bal egérgomb lenyomásával és húzásával a játékos mozoghat a térképen.
*   **Minimap:** A képernyő sarkában egy kicsinyített térkép mutatja a teljes pályát és a játékos aktuális nézetét. A minimapra kattintva a kamera azonnal oda ugrik.

### 2.2. Építés és Infrastruktúra
A játékos egy eszköztárból választhat elemeket, amelyeket a térképre helyezhet.
*   **Útépítés:**
    *   Csak üres **fű** vagy **erdő** mezőre építhető.
    *   Erdőre építéskor a fa kivágásra kerül (erőforrás jóváírása mellett), de az építés költsége magasabb (sávos árazás fa mennyiségtől függően: 10-50 egység).
    *   A rendszer levonja az építési költséget a játékos egyenlegéből.
*   **Hídépítés:**
    *   Kizárólag vízmezőkre építhető.
    *   3 típus választható (eltérő hossz, ár, sebességkorlát).
    *   A rendszer ellenőrzi a híd maximális hosszát és a játékos fedezetét.
*   **Épületek telepítése:**
    *   **Megállók:** Városok és ipari létesítmények vonzáskörzetébe helyezhetők (áru/utas felvétel).
    *   **Garázs:** Út mellé helyezhető. Itt történik a járművek vásárlása, eladása és javítása.
    *   **Közlekedési lámpák:** Csak 3-as vagy 4-es kereszteződésekbe helyezhetők. Manuálisan állítható az időzítésük, vagy automatikusan váltanak (alapértelmezett: 5 mp).

### 2.3. Járműkezelés
*   **Vásárlás:** A játékos a garázsra kattintva vásárolhat járműveket.
*   **Típusok:**
    *   3 db teherautó típus (speciálisan a fa-, fém- és élelmiszeriparhoz).
    *   1 db busz (utasok szállításához).
*   **Eladás:** A garázsban tartózkodó járművek eladhatók, pénzvisszatérítésért cserébe.

## 3. Rendszerfunkciók (Backend Logika)

### 3.1. Térképgenerálás
A játék indításakor a rendszer egy 100x100-as rácsot generál.
*   **Fix elemek:** Városok (3-9 lakossal), Ipartelepek (Farm, Bánya, Erdő, Tüzép, Vasüzem, Pékség). Ezek nem mozgathatók.
*   **Véletlenszerű elemek:** Tavak (4-6 összefüggő mező), Erdők (max 50 db fa).
*   **Szabály:** Épületek és tereptárgyak nem generálódhatnak egymásra.

### 3.2. Gazdasági Szimuláció
*   **Termelési láncok:**
    1.  Erdő (Fa) $\rightarrow$ Tüzép $\rightarrow$ Papír $\rightarrow$ Piac (Eladás).
    2.  Bánya (Vasérc) $\rightarrow$ Vasüzem $\rightarrow$ Sín $\rightarrow$ Piac (Eladás).
    3.  Farm (Búza) $\rightarrow$ Pékség $\rightarrow$ Kenyér $\rightarrow$ Piac (Eladás).
*   **Termelés dinamika:**
    *   A termelés 0.5 másodpercenként változik véletlenszerűen (+/- 2-5%).
    *   Minimum termelési szint: 50%.
*   **Pénzügyek:**
    *   **Bevétel:** Sikeres áruszállítás és utasszállítás után.
    *   **Kiadás:** Építéskor, járművásárláskor, valamint folyamatos fenntartási költségek (utak, épületek, járművek).
    *   **Csőd:** Ha az egyenleg negatív, elindul egy 5 másodperces türelmi idő. Ha nem sikerül pozitívra tornászni $\rightarrow$ Játék vége.

### 3.3. Környezeti Szimuláció (Erdők)
*   **Növekedés:** Minden 5. másodpercben a meglévő fás mezőkön +1 fa nő (max 4 db/mező).
*   **Terjedés:** Ha egy mező eléri a 4 fát, 40% eséllyel "átterjed" egy szomszédos üres fűmezőre.

### 3.4. Közlekedés és Útvonalkeresés
*   **Útvonaltervezés:** A rendszer **A* (A-Star)** algoritmust használ a legrövidebb út megtalálására a célállomásig.
*   **Forgalmi szabályok:**
    *   Egy mezőn egy irányban egyszerre csak egy jármű tartózkodhat.
    *   **Nincs előzés:** Ha egy gyorsabb jármű utolér egy lassabbat, felveszi annak sebességét.
    *   **Kereszteződések:** FIFO (érkezési sorrend) elv érvényesül, kivéve, ha közlekedési lámpa szabályozza.
    *   **Körforgalom:** A járművek útvonala egy végtelenített ciklus (Rakodás $\rightarrow$ Szállítás $\rightarrow$ Lerakás $\rightarrow$ Vissza).

### 3.5. Jármű Állapot és Karbantartás
*   **Condition (Állapot):** Minden jármű állapota 5-ös szintről indul.
*   **Romlás:** Használat közben az állapot folyamatosan csökken. Minél öregebb a jármű, annál gyorsabban romlik.
*   **Javítás:** Ha az állapot eléri az 1-et, a jármű automatikusan a legközelebbi garázsba hajt.
*   **Szerviz idő:** A garázsban 10 másodpercet tölt, majd 5-ös állapottal tér vissza a forgalomba.