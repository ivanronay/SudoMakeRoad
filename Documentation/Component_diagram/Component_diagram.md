### Game component diagram

![Use Case Diagram](Component_diagram.svg)

<details>
  <summary>Plant UML kód</summary>  
    
    @startuml
        title Mini Transport Tycoon - Komponens Diagram
        skinparam componentStyle uml2

        package "Presentation Layer (View)" {
            component [MainWindow.xaml] as View
            component [App.xaml] as App

            interface "XAML DataBinding" as IBinding
        }

        package "Logic Layer (ViewModel)" {
            component [GameViewModel] as VM
            component [DelegateCommand] as Command
            component [MapTile / RoadTool] as VM_DTOs

            interface "INotifyPropertyChanged" as INPC
            interface "ICommand" as ICmd
        }

        package "Model Layer (Core Logic)" {
            component [GameModel] as Model
            component [PathFinder (A*)] as Algo
            component [Entity Classes] as Entities
            note right of Entities
                Vehicle, City, 
                Road, Building
            end note

            interface "Eventek (C#)" as IEvents
        }

        package "Persistence Layer" {
            component [FileManager] as FileMgr
            folder "Resources" {
                [Images (PNG)]
            }
        }

        ' --- Kapcsolatok ---

        ' View -> ViewModel
        App ..> View : "Indítás"
        View ..> IBinding : "Használ"
        IBinding )-- VM : "Kötés"
        View ..> ICmd : "Parancsok"

        ' ViewModel belső
        VM -up-|> INPC
        VM ..> Command : "Példányosít"
        VM ..> VM_DTOs : "Kezel (ObservableCollection)"
        Command -up-|> ICmd

        ' ViewModel -> Model
        VM --> Model : "Metódushívás\n(Build, Move)"
        Model -up- IEvents : "Értesítés"
        VM ..> IEvents : "Feliratkozás"

        ' Model belső
        Model ..> Algo : "Útvonal számítás"
        Model ..> Entities : "Tárol"
        Model --> FileMgr : "Mentés/Betöltés"

        ' Erőforrások
        View ..> [Images (PNG)] : "Megjelenítés\n(Image Source)"

        note bottom of Algo
            Statikus segédosztály
            a legrövidebb út
            kiszámítására.
        end note

        note top of VM
            Átalakítja a Model adatait
            megjeleníthető formátumra
            (pl. TileType -> BitmapImage).
        end note

    @enduml
</details>