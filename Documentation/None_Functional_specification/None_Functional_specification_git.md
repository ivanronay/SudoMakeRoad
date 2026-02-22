# Nem Funkcionális Specifikáció
**Projekt:** Mini Transport Tycoon  
**Dátum:** 2026. február 22.

## 1. Technológiai Környezet és Követelmények

### 1.1. Hardver és Szoftver Követelmények
*   **Operációs Rendszer:** Windows 10 vagy újabb (WPF keretrendszer miatt).
*   **Futtatókörnyezet:** .NET 6.0 vagy újabb (.NET 8.0 ajánlott).
*   **Fejlesztői Környezet:** Visual Studio 2022.
*   **Verzióközelés:** Git (GitLab/GitHub).

### 1.2. Implementációs Eszközök
*   **Programozási nyelv:** C# (C-Sharp).
*   **Felhasználói felület:** Windows Presentation Foundation (WPF) XAML alapon.
*   **Grafika:** Rasztergrafikus megjelenítés (PNG formátumú Pixel Art), WPF `Image` kontrollokkal.

## 2. Architektúra és Kódminőség

### 2.1. Tervezési Minta
*   A rendszer szigorúan követi az **MVVM (Model-View-ViewModel)** tervezési mintát.
    *   **Model:** Tartalmazza a játék logikáját (útkeresés, gazdaság, szimuláció), adatbázis és UI függőségek nélkül.
    *   **ViewModel:** Összeköti a Modellt a Nézettel, kezeli a parancsokat (`ICommand`) és az adatkötést (`INotifyPropertyChanged`).
    *   **View:** Kizárólag a megjelenítésért felel (XAML), "Code-behind" logika minimalizálásával (kivéve speciális egéresemények kezelése).

### 2.2. Kódolási Szabványok
*   **Clean Code:** A kódnak olvashatónak, jól strukturáltnak és kommenteltnek kell lennie.
*   **SOLID elvek:** Az objektumorientált tervezési elvek betartása a karbantarthatóság érdekében.
*   **Eseményvezérlés:** A Modellen belüli változásokat (pl. időzítő, járműmozgás) C# `event`-ek jelzik a ViewModel felé.

## 3. Teljesítmény és Hatékonyság

### 3.1. Megjelenítés (Rendering)
*   **Célteljesítmény:** Stabil 30-60 FPS (képkocka/másodperc) biztosítása játék közben.
*   **Optimalizáció:**
    *   A 100x100-as (10.000 mező) pálya megjelenítésekor a rendszer nem használhat nehéz UI elemeket (pl. `Button` minden cellán). Helyette könnyűsúlyú `Image` vagy `Border` elemeket, illetve `UniformGrid` konténert alkalmaz.
    *   **Képfeldolgozás:** A textúrák (`BitmapImage`) egyszer kerülnek betöltésre és gyorsítótárazásra (`Freeze()`), a memóriahasználat minimalizálása érdekében.
    *   **Skálázás:** A Pixel Art stílus megőrzése érdekében a `RenderOptions.BitmapScalingMode="NearestNeighbor"` beállítást kell alkalmazni (elmosódásmentes nagyítás).

### 3.2. Számítási Kapacitás
*   **Útvonalkeresés:** Az A* algoritmusnak optimalizáltnak kell lennie, hogy több tucat jármű egyidejű útvonaltervezése ne akassza meg a főszálat (UI thread).
*   **Szimulációs Ciklus:** A gazdasági és környezeti számításoknak (fa növekedés, termelés) aszinkron módon vagy optimalizált szinkron ciklusban kell futniuk, maximum 100ms-os válaszidővel.

## 4. Megbízhatóság és Stabilitás

### 4.1. Hibatűrés
*   **Fájlkezelés:** A mentett játékállások betöltésekor a rendszernek ellenőriznie kell a fájl integritását. Sérült vagy inkompatibilis mentés esetén a program nem omolhat össze, hibaüzenetet kell megjelenítenie.
*   **Kivételkezelés:** A kritikus pontokon (pl. képek betöltése, hálózat generálás) `try-catch` blokkokkal kell megakadályozni a program leállását.

### 4.2. Validáció
*   A játékos nem végezhet érvénytelen műveleteket (pl. építés vízi mezőre híd nélkül, építés pénz nélkül). A rendszernek ezeket a próbálkozásokat le kell tiltania vagy figyelmeztetést kell adnia, a belső állapot sérülése nélkül.

## 5. Felhasználói Élmény (UX) és Ergonómia

### 5.1. Válaszidő
*   A játékos interakcióira (kattintás, építés) a rendszernek azonnal (< 50ms) reagálnia kell vizuálisan.

### 5.2. Kezelhetőség
*   **Egérhasználat:** A játék teljes egészében egérrel irányítható.
*   **Intuitív UI:** A funkciók (építés, menü, térkép) jól elkülöníthetők.
*   **Visszajelzés:** Építéskor a kurzor alatt látszódnia kell a tervezett elemnek (vagy a kijelölt területnek).