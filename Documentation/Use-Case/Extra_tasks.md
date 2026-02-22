### Roads and Map generation Use Case Diagram

![Use Case Diagram](Extra_tasks.svg)

<details>
  <summary>Plant UML kód</summary>  
    
    @startuml
        title Mini Transport Tycoon - Részletes Use Case Diagram
        left to right direction
        skinparam packageStyle rectangle

        ' --- Szereplők ---
        actor "Játékos" as Player
        actor "Játék Ciklus (Rendszer)" as System

        package "Játékmenet és Interakció" {
            usecase "Térkép és Minimap navigáció" as UC_Nav
            usecase "Játék indítása / Generálás" as UC_Gen
            note right of UC_Gen
                Fix városok, víz, erdők generálása.
                Ipar: Tüzép, Vasüzem, Farm, stb.
            end note
        }

        package "Építés és Infrastruktúra" {
            usecase "Út építése" as UC_BuildRoad
            usecase "Híd építése" as UC_BuildBridge
            usecase "Megálló építése" as UC_BuildStation
            usecase "Garázs építése" as UC_BuildGarage
            usecase "Lámpa telepítése/állítása" as UC_TrafficLight

            usecase "Költség és Szabály ellenőrzés" as UC_CheckRules
            note bottom of UC_CheckRules
                Van-e elég pénz?
                Megfelelő terep (pl. víz hídhoz)?
            end note
        }

        package "Jármű Menedzsment" {
            usecase "Jármű vásárlása (Garázsban)" as UC_BuyVehicle
            usecase "Jármű eladása" as UC_SellVehicle
            usecase "Jármű karbantartás" as UC_Maintenance
            note right of UC_Maintenance
                Condition csökken -> 
                Garázsba megy javítani
            end note
        }

        package "Gazdaság és Szimuláció" {
            usecase "Termelés szimulálása" as UC_SimulateProd
            note bottom of UC_SimulateProd
                Ingadozó termelés (+/- 2-5%)
                Láncok: Fa->Papír, Vas->Sín, Búza->Kenyér
                Utasok spawnolása (Reggel 8)
            end note

            usecase "Áru/Utas szállítása" as UC_Transport
            usecase "Pénzügyek kezelése" as UC_Finance
            usecase "Csőd figyelése" as UC_Bankruptcy
        }

        package "Környezet és Forgalom" {
            usecase "Erdő növekedése/terjedése" as UC_ForestGrow
            usecase "Forgalom irányítása" as UC_TrafficControl
            note bottom of UC_TrafficControl
                Ütközés elkerülése (Lassítás)
                Kereszteződés (FIFO vagy Lámpa)
            end note
        }

        ' --- Kapcsolatok ---

        ' Játékos interakciói
        Player --> UC_Nav
        Player --> UC_Gen
        Player --> UC_BuildRoad
        Player --> UC_BuildBridge
        Player --> UC_BuildStation
        Player --> UC_BuildGarage
        Player --> UC_TrafficLight
        Player --> UC_BuyVehicle
        Player --> UC_SellVehicle

        ' Építés logikája
        UC_BuildRoad ..> UC_CheckRules : <<include>>
        UC_BuildBridge ..> UC_CheckRules : <<include>>
        UC_BuildStation ..> UC_CheckRules : <<include>>
        UC_BuildGarage ..> UC_CheckRules : <<include>>

        ' Speciális eset: Erdőre építés
        usecase "Fa kivágása (Építéskor)" as UC_HarvestWood
        UC_BuildRoad ..> UC_HarvestWood : <<extend>>
        note on link
          Ha erdőre épít:
          Drágább, de nyersanyagot ad
        end note

        ' Rendszer (Időzítő) folyamatai
        System --> UC_SimulateProd
        System --> UC_ForestGrow
        System --> UC_TrafficControl
        System --> UC_Transport
        System --> UC_Finance
        System --> UC_Maintenance
        System --> UC_Bankruptcy

        ' Gazdasági összefüggések
        UC_Transport ..> UC_Finance : <<include>>
        note on link
          Bevétel szállításkor,
          Kiadás fenntartáskor
        end note

        UC_Bankruptcy ..> UC_Finance : <<extend>>
        note on link
          Ha tőke < 0 több mint 5 mp-ig
          -> Game Over
        end note

        ' Karbantartás
        UC_Maintenance ..> UC_TrafficControl : <<extend>>
        note on link
          Ha condition = 1,
          kiveszi a forgalomból
        end note

    @enduml
</details>