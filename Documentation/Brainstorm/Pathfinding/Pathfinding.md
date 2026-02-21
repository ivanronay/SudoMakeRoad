
# Útkeresés
## Dijstra helyett A*

> #### Lényeg: Egy cellának 3 értéke van. 
>    1. Mennyi a jelenlegi jatmű pozícióhoz képest vett távolság (G)
>    2. Mennyi a cél távolsága (H)
>    3. A kettő szám összeg, ez adja meg egy cella prioritását. Minél kisebb, annál jobb az út. (F)



>#### Algoritmus működése:
><details>
>  <summary>1. Kiszámoljuk a G,H változókat.</summary>
>  
>  
>  ![Pathfinding Sketch](images/G_H_calculation.png)
>  ![Pathfinding Sketch](images/First_step_example.png)
></details>
><details>
>   <summary>2. Kiválasztjuk a legrövidebb cellát.</summary>
>    <span style="color:green">- Ha a legrövidebb azonos F számmal rendelkezik, akkor a H közül a legkisebb nyer.
>  
>   ![Pathfinding Sketch](images/Equal_lowest_F_1.png)
>   ![Pathfinding Sketch](images/Equal_lowest_F_2.png)
></details>
><details>
>  <summary>3. Vissza az eső lépésre</summary>
>  
>  ![Pathfinding Sketch](images/Suspicious.gif)
></details>

> [Hasznos videó (innen vannak a képek is)](https://www.youtube.com/watch?v=i0x5fj4PqP4) 

>#### Algoritmus működése falakkal:
><details>
>  <summary>Levezetés</summary>
>  
>  
>  ![Pathfinding Sketch](images/Fal_nulladik_lepes.jpg)
>  ![Pathfinding Sketch](images/Fal_elso_lepes.jpg)
>  ### Látható, hogyha 2 azonos F érték van, akkor a közelebbit kell választani.
>  ![Pathfinding Sketch](images/Fal_masodik_harmadk_lepes.jpg)
>  ### Itt nincs közelebbi. Ilyenkor randomot választunk.
>  ![Pathfinding Sketch](images/Fal_negyedik_lepes.jpg)
>  ![Pathfinding Sketch](images/Fal_otodik_lepes.jpg)
>  ### Itt van egy érdekesség.
>  ### Az itteni számjtás alapján az egyik node a másiktól 10 értékkel van távolabb, ha átlósan megyünk, akkor 14-el ((gyök 2)*10)
>  ### A nyíllal jelölt 68 értékű node G értéke 38, de ő 30-ra van az A-tól.
>  ### Ez azért lehetséges, mert a mellette lévő 54-et még nem fedeztük fel, így azon keresztül még nem érhetjuk el 68-at. (Látsd, egy képpel ez alatt.)
>  ![Pathfinding Sketch](images/Fal_erdekesseg.jpg)
>  ![Pathfinding Sketch](images/Fal_erdekesseg2.jpg)
></details>
