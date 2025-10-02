
using System; // Importar el namespace System, que contiene clases como Console

namespace ordenarNumeros
{ // Nombre del namespace (opcional)

    class Program
    { // Nombre de la clase (opcional) podemos poner otro nombre 

        static void Main(string[] args)
        { // El método Main este es un metodo main muy importante para que funcione ele ejercicio

            // Código que se ejecutará al inicio del programa
            int[] arr = { 5,4,9,8,2,6,4,7,5,9 };

            SelectionSort(arr);

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i] + "");
            }

        
            // Se pueden agregar más instrucciones aquí

        }



        public static void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[min])
                    {
                        min = j;
                    }
                }
                // aqui ponemos comentarios para el ejemplo del git hub por favor no se rian xd jajaja...
                // intercambia si encontramos un minimo 
                if (min != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[min];
                    arr[min] = temp;
                }
                // aqui el cambio para la rama de prueba jejeje
            }
        }

    }
}