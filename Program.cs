using System;
using System.IO;

class Program
{
    static void Main()
    {
        //Pedir al usuario la ruta de la carpeta con archivos 
        
        Console.WriteLine("Ingresa la ruta de la carpeta con tus archivos:");
        string origen = Console.ReadLine();

        //Validar que la carpeta de origen exista
        
        if (!Directory.Exists(origen))
        {
            Console.WriteLine("La carpeta de origen no existe. El programa se cerrará.");
            return;
        }

        //Crear carpeta destino en el Escritorio si no existe
        
        string escritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string destino = Path.Combine(escritorio, "SoloExcel");

        try
        {
            if (!Directory.Exists(destino))
            {
                Directory.CreateDirectory(destino);
                Console.WriteLine($"Carpeta destino creada: {destino}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo crear la carpeta destino: {ex.Message}");
            return;
        }

        //Filtrar archivos de Excel y moverlos a la carpeta creada
        string[] extensionesExcel = { ".xls", ".xlsx", ".xlsm" };
        string[] archivos = Directory.GetFiles(origen);

        foreach (string archivo in archivos)
        {
            string extension = Path.GetExtension(archivo).ToLower();
            if (Array.Exists(extensionesExcel, e => e == extension))
            {
                string nombreArchivo = Path.GetFileName(archivo);
                string rutaDestino = Path.Combine(destino, nombreArchivo);

                try
                {
                    File.Move(archivo, rutaDestino);
                    Console.WriteLine($"Movido: {nombreArchivo}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No se pudo mover {nombreArchivo}: {ex.Message}");
                }
            }
        }

        Console.WriteLine("Proceso completado. Todos los archivos Excel están en la carpeta 'SoloExcel' del Escritorio.");
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
