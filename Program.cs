using System.Threading;

namespace PracticeList;

class Nodo
{
    public string Dato;
    public Nodo? Sig;
    public Nodo(string dato) => Dato = dato;
}

class NodoDoble
{
    public string Dato;
    public NodoDoble? Sig, Ant;
    public NodoDoble(string dato) => Dato = dato;
}

class ListaSimple
{
    Nodo? head;

    public void Agregar(string x)
    {
        if (string.IsNullOrWhiteSpace(x)) return;
        var n = new Nodo(x.Trim());
        if (head == null) head = n;
        else { var a = head; while (a.Sig != null) a = a.Sig; a.Sig = n; }
    }

    public void Eliminar(string x)
    {
        if (head == null) return;
        if (head.Dato.Equals(x, StringComparison.OrdinalIgnoreCase)) { head = head.Sig; return; }
        var a = head;
        while (a.Sig != null)
        {
            if (a.Sig.Dato.Equals(x, StringComparison.OrdinalIgnoreCase)) { a.Sig = a.Sig.Sig; return; }
            a = a.Sig;
        }
    }

    public void Mostrar()
    {
        if (head == null) { Console.WriteLine("Lista vacia"); return; }
        var a = head; int i = 1;
        while (a != null) { Console.WriteLine($"{i++}. {a.Dato}"); a = a.Sig; }
    }

    public void Reproducir()
    {
        if (head == null) { Console.WriteLine("Lista vacia"); return; }
        var a = head;
        while (a != null) { Console.WriteLine("Sonando: " + a.Dato); Thread.Sleep(600); a = a.Sig; }
    }
}

class ListaDoble
{
    NodoDoble? head;

    public void Agregar(string x)
    {
        if (string.IsNullOrWhiteSpace(x)) return;
        var n = new NodoDoble(x.Trim());
        if (head == null) head = n;
        else { var a = head; while (a.Sig != null) a = a.Sig; a.Sig = n; n.Ant = a; }
    }

    public void Eliminar(string x)
    {
        if (head == null) return;
        var a = head;
        while (a != null && !a.Dato.Equals(x, StringComparison.OrdinalIgnoreCase)) a = a.Sig;
        if (a == null) return;
        if (a.Ant != null) a.Ant.Sig = a.Sig; else head = a.Sig;
        if (a.Sig != null) a.Sig.Ant = a.Ant;
    }

    public void Mostrar()
    {
        if (head == null) { Console.WriteLine("Lista vacia"); return; }
        var a = head; int i = 1;
        while (a != null) { Console.WriteLine($"{i++}. {a.Dato}"); a = a.Sig; }
    }

    public void Reproducir()
    {
        if (head == null) { Console.WriteLine("Lista vacia"); return; }
        var a = head;
        Console.WriteLine("N = siguiente, P = anterior, Q = salir");
        while (true)
        {
            Console.WriteLine("Actual: " + a.Dato);
            var k = Console.ReadKey(true).Key;
            if (k == ConsoleKey.Q) break;
            if (k == ConsoleKey.N && a.Sig != null) a = a.Sig;
            if (k == ConsoleKey.P && a.Ant != null) a = a.Ant;
        }
    }
}

class ListaCircular
{
    Nodo? head;

    public void Agregar(string x)
    {
        if (string.IsNullOrWhiteSpace(x)) return;
        var n = new Nodo(x.Trim());
        if (head == null) { head = n; head.Sig = head; return; }
        var a = head; while (a.Sig != head) a = a.Sig!;
        a.Sig = n; n.Sig = head;
    }

    public void Eliminar(string x)
    {
        if (head == null) return;
        if (head.Dato.Equals(x, StringComparison.OrdinalIgnoreCase))
        {
            if (head.Sig == head) { head = null; return; }
            var u = head; while (u.Sig != head) u = u.Sig!;
            head = head.Sig; u.Sig = head; return;
        }
        var a = head;
        while (a.Sig != head)
        {
            if (a.Sig!.Dato.Equals(x, StringComparison.OrdinalIgnoreCase)) { a.Sig = a.Sig.Sig; return; }
            a = a.Sig;
        }
    }

    public void Mostrar()
    {
        if (head == null) { Console.WriteLine("Lista vacia"); return; }
        var a = head; int i = 1;
        do { Console.WriteLine($"{i++}. {a.Dato}"); a = a.Sig!; } while (a != head);
    }

    public void Reproducir()
    {
        if (head == null) { Console.WriteLine("Lista vacia"); return; }
        Console.WriteLine("Loop activo (tecla para parar)");
        var a = head;
        while (!Console.KeyAvailable)
        {
            Console.WriteLine("Sonando: " + a.Dato);
            Thread.Sleep(600);
            a = a.Sig!;
        }
        Console.ReadKey(true);
    }
}

class Program
{
    static ListaSimple ls = new();
    static ListaDoble ld = new();
    static ListaCircular lc = new();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("1) Lista simple");
            Console.WriteLine("2) Lista doble");
            Console.WriteLine("3) Lista circular");
            Console.WriteLine("4) Salir");
            var op = Console.ReadLine();
            if (op == "1") MenuSimple();
            else if (op == "2") MenuDoble();
            else if (op == "3") MenuCircular();
            else if (op == "4") break;
        }
    }

    static void MenuSimple()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- SIMPLE ---");
            Console.WriteLine("1 Agregar | 2 Eliminar | 3 Reproducir | 4 Mostrar | 5 Volver");
            var op = Console.ReadLine();
            if (op == "1") { Console.Write("Cancion: "); ls.Agregar(Console.ReadLine() ?? ""); }
            else if (op == "2") { Console.Write("Quitar: "); ls.Eliminar(Console.ReadLine() ?? ""); }
            else if (op == "3") ls.Reproducir();
            else if (op == "4") ls.Mostrar();
            else if (op == "5") break;
            Pausa();
        }
    }

    static void MenuDoble()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- DOBLE ---");
            Console.WriteLine("1 Agregar | 2 Eliminar | 3 Reproducir | 4 Mostrar | 5 Volver");
            var op = Console.ReadLine();
            if (op == "1") { Console.Write("Cancion: "); ld.Agregar(Console.ReadLine() ?? ""); }
            else if (op == "2") { Console.Write("Quitar: "); ld.Eliminar(Console.ReadLine() ?? ""); }
            else if (op == "3") ld.Reproducir();
            else if (op == "4") ld.Mostrar();
            else if (op == "5") break;
            Pausa();
        }
    }

    static void MenuCircular()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- CIRCULAR ---");
            Console.WriteLine("1 Agregar | 2 Eliminar | 3 Reproducir | 4 Mostrar | 5 Volver");
            var op = Console.ReadLine();
            if (op == "1") { Console.Write("Cancion: "); lc.Agregar(Console.ReadLine() ?? ""); }
            else if (op == "2") { Console.Write("Quitar: "); lc.Eliminar(Console.ReadLine() ?? ""); }
            else if (op == "3") lc.Reproducir();
            else if (op == "4") lc.Mostrar();
            else if (op == "5") break;
            Pausa();
        }
    }

    static void Pausa()
    {
        Console.WriteLine("\nEnter para continuar...");
        Console.ReadLine();
    }
}
