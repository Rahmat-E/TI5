using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Extension
{
    private static System.Random rng = new System.Random(); // membuat random generator dengan nama rng

    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count; // Menyimpan jumlah list yang belum di shuffle
        while (n > 1) // jika jumlah list masih lebih besar dari 1 (artinya masih bisa dishuffle)
        {
            n--; // mengurangi jumlah list setiap iterasi
            int k = rng.Next(n + 1); // membuat random index antara 0 dan jumlah list yang belum di shuffle

            // track the shuffle process
            Debug.Log($"Remaining items to shuffle: {n + 1}");
            Debug.Log($"Random index chosen: {k}");
            Debug.Log($"Swapping items: {list[k]} (at index {k}) with {list[n]} (at index {n})");

            // swap the element
            T value = list[k]; // Temporarily store the item at the randomIndex position
            list[k] = list[n]; // Swap the random value (at k) with the value at n (the current unswapped element)
            list[n] = value; // Place the value from k into position n

            // Log the list after each swap
            Debug.Log($"List after swap: {string.Join(", ", list)}");
        }
    }
}

