### Roads and Map generation Use Case Diagram

![Use Case Diagram](Roads_and_generation.svg)

<details>
  <summary>Plant UML kód</summary>  

    @startuml
        title Mini Transport Tycoon - Use Case Diagram
        left to right direction

        ' --- Szereplők ---
        actor "Játékos" as Player
        actor "Játék Ciklus (Időzítő)" as SystemTimer

        package "Mini Transport Tycoon Rendszer" {
        
            ' --- Játékvezérlés ---
            usecase "Új játék indítása" as UC_StartGame
            usecase "Térkép generálása\n(100x100, Városok, Fű)" as UC_GenMap
            usecase "Térkép navigáció\n(Zoom és Mozgatás)" as UC_Navigate

            ' --- Építés és Eszközök ---
            usecase "Eszköz kiválasztása eszköztárból" as UC_SelectTool
            note right of UC_SelectTool
                Típusok:
                - Egyenes utak (Vízszintes/Függőleges)
                - Kanyarok
                - Jármű (Autó)
            end note

            usecase "Út építése" as UC_BuildRoad
            usecase "Validáció: Csak fűre építhető" as UC_ValidateBuild

            ' --- Járművek és Logika ---
            usecase "Jármű lehelyezése" as UC_SpawnVehicle
            usecase "Útvonal keresése (A* Algoritmus)" as UC_Pathfinding
            usecase "Járművek mozgatása" as UC_MoveVehicle
            usecase "Vizuális frissítés (Layering)" as UC_UpdateView

        }

        ' --- Kapcsolatok definiálása ---

        ' Játékos műveletei
        Player --> UC_StartGame
        Player --> UC_Navigate
        Player --> UC_SelectTool
        Player --> UC_BuildRoad
        Player --> UC_SpawnVehicle

        ' Include kapcsolatok (mi mit tartalmaz kötelezően)
        UC_StartGame ..> UC_GenMap : <<include>>
        UC_BuildRoad ..> UC_ValidateBuild : <<include>>
        UC_BuildRoad ..> UC_SelectTool : <<include>>
        UC_SpawnVehicle ..> UC_SelectTool : <<include>>
        UC_SpawnVehicle ..> UC_Pathfinding : <<include>> 
        note on link
          Lerakáskor azonnal
          célt keres
        end note

        ' Rendszer (Időzítő) műveletei
        SystemTimer --> UC_MoveVehicle

        ' A mozgatás során történő események
        UC_MoveVehicle ..> UC_UpdateView : <<include>>
        UC_MoveVehicle ..> UC_Pathfinding : <<extend>>
        note on link
          Ha célba ér, új
          várost keres
        end note

    @enduml
></details>