using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    internal class Zamowienie
    {
    public DateTime Data;
    public string Klient;
    public string Produkt;
    public int Ilosc;
    public string Adres_dostawy;
    public string Status;

    public Zamowienie(DateTime data, string klient, string produkt, int ilosc, string adres_dostawy)
    {
        this.Data = data;
        this.Klient = klient;
        this.Produkt = produkt;
        this.Ilosc = ilosc;
        this.Adres_dostawy = adres_dostawy;
        this.Status = "Utworzone";
    }
    public void WypiszInformacje()
    {
        Console.WriteLine($"Data: {this.Data}\nKlient:{this.Klient}\nProdukt: {this.Produkt}\nIlosc: {this.Ilosc}\nAdres_dostawy: {this.Adres_dostawy}\nStatus: {this.Status}");
    }

    public void ZlozZamowienie(int liczba)
    {
    
        
            Ilosc -= liczba;
            Status = "Zlozone";
            Console.WriteLine("Zamowienie zostalo zlozone");
            Console.WriteLine($"Ilosc pozostałych pczaek: {this.Ilosc}\nStatus: {this.Status}");
        

    }
    public void AnulujZamowienie(int liczba)
    {
        Ilosc += liczba;
        Status = "Anulowane";
        Console.WriteLine("Zamowienie zostalo anulowane");
        Console.WriteLine($"Ilosc pozostałych paczek: {this.Ilosc}\nStatus: {this.Status}");
    }
    public void ZlozZamowienie2(int liczba)
    {


        Ilosc -= liczba;
        Status = "Zlozone";
        Console.WriteLine("Zamowienie zostalo zlozone");
        Console.WriteLine($"Ilosc pozostałych pczaek: {this.Ilosc}\nStatus: {this.Status}");


    }
    public void Dostarcz()
    {
        Status = "Dostarczone";
        Console.WriteLine($"Zamowienie zostalo  {this.Status}");
    }
    public void Zaplac()
    {
        Status = "Oplacone";
        Console.WriteLine($"Zamowienie zostalo  {this.Status} ");
    }
}

