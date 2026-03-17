
class Program
{
    static void Main(string[] args)
    {
        Zamowienie zamowienie1 = new Zamowienie(new DateTime(2026, 3, 17), "Wiktor Kurzawski","Snusy",20,"Chopena2");

        zamowienie1.WypiszInformacje();
        zamowienie1.ZlozZamowienie(5);
        zamowienie1.AnulujZamowienie(5);
        zamowienie1.ZlozZamowienie2(5);
        zamowienie1.Dostarcz();
        zamowienie1.Zaplac();
    }
}