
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