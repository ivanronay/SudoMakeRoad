# Mini Transport Tycoon - Játékmechanika Specifikáció

## 1. Gazdaság és Termelés
*   **Árutípusok és Láncolatok:** Összesen 6 árutípus.
    *   *Faipar:* Erdő (Fa) $\rightarrow$ Tüzép $\rightarrow$ Papír (Eladás).
    *   *Fémipar:* Bánya (Vasérc) $\rightarrow$ Vasüzem $\rightarrow$ Sín (Eladás).
    *   *Élelmiszeripar:* Farm (Búza) $\rightarrow$ Pékség $\rightarrow$ Kenyér (Eladás).
*   **Termelés Dinamika:**
    *   Minden üzemnek előfeltételei vannak az indításhoz.
    *   **Ingadozás:** 0.5 másodpercenként véletlenszerűen változik (+/- 2-5%).
    *   Minimum szint: 50% (nincs felső korlát).
*   **Pénzügyek:**
    *   **Kezdőtőke:** Adott összeggel indul a játék.
    *   **Bevétel (+):** Leszállított utasok és eladott áruk után.
    *   **Kiadás (-):** Útfenntartás, épületek fenntartása, járművek működési költsége.
    *   **Csőd:** Ha a tőke negatív és 5 másodpercig úgy marad $\rightarrow$ **Game Over**.

## 2. Térkép és Környezet
*   **Generálás:**
    *   Fix városok és ipari létesítmények (csak fűre/üres helyre kerülhetnek).
    *   Városok lakossága: Véletlenszerűen 3-9 fő/város.
*   **Erdők:**
    *   Start: Max 50 db véletlenszerű fa fű mezőkön.
    *   **Növekedés:** 5 másodpercenként +1 fa a meglévő fás mezőkre (Max 4 fa/mező).
    *   **Terjedés:** Ha egy mező telített (4 fa), 40% eséllyel terjed a szomszédos üres fűre.
    *   **Irtás/Építés:** Út építésekor a fák kivágásra kerülnek, ami erőforrást ad, de az építés drágább.
        *   Költségek: Fű (10), 1 fa (20), 2 fa (30), 3 fa (40), 4 fa (50).
*   **Vizek:**
    *   Tavak/Folyók: 4-6 vízmező csoportosulása.

## 3. Infrastruktúra Építés
*   **Utak:**
    *   Költsége van, csak érvényes helyre tehető.
    *   Városok belső úthálózata fix, nem módosítható.
*   **Hidak:**
    *   3 típus (eltérő hossz, költség, sebesség).
    *   Validáció: Csak vízre, pénz ellenőrzés, megfelelő hossz.
*   **Megállók:**
    *   Városok és ipari épületek köré helyezhetők.
    *   Funkció: Áru/utas fel- és lerakása.
*   **Közlekedési Lámpák:**
    *   Csak 3-as vagy 4-es kereszteződésekbe.
    *   Működés: Automata (5 mp váltás) vagy Manuális állítás.
    *   Logika: Pirosnál áll, zöldnél megy.

## 4. Járművek és Garázs
*   **Járműtípusok (4 db):**
    *   3 teherautó (külön a fa, vas, élelmiszer iparhoz).
    *   1 busz (utasoknak).
*   **Garázs:**
    *   Út mellé építhető.
    *   Funkciók: Jármű vásárlás és eladás.
    *   **Karbantartás:** A járművek állapota (*Condition*) 5-ről indul és csökken. Ha eléri az 1-et, beáll a garázsba 10 másodpercre javítani (visszaáll 5-re).
*   **Utasok:**
    *   Reggel 8-kor spawnolnak a házakban.
    *   Cél: Munkahelyre eljutni busszal.

## 5. Forgalom Szimuláció
*   **Közlekedés Logika:**
    *   Egy mezőn, egy irányba csak 1 jármű tartózkodhat.
    *   **Előzés:** Nincs. Gyorsabb jármű felveszi az előtte haladó lassabb sebességét.
    *   **Kereszteződés:** FIFO (First In, First Out) elv, kivéve ha lámpa van.
*   **Útvonal:**
    *   Véget nem érő kör (Loop).

## 6. Felhasználói Felület (UI)
*   **Minimap:**
    *   Valós idejű frissítés.
    *   Navigáció a térképen kattintással.
*   **Irányítás:**
    *   Zoom (Egérgörgő).
    *   Mozgatás (Bal klikk + húzás vagy gombok).